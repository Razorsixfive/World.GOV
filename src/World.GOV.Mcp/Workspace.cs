using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using World.GOV.Core.Government;
using World.GOV.Tooling;

namespace World.GOV.Mcp;

internal sealed partial class Workspace
{
    internal const int MaxResultBytes = 24 * 1024;
    private const int MaxPageSize = 25;
    private const int MaxOffset = 65_536;
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(45);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private readonly string _root;
    private readonly DraftStorage? _draftStorage;
    private readonly SemaphoreSlim _workspaceAccess = new(1, 1);
    private readonly Dictionary<string, ToolDefinition> _tools;
    private ContentCatalog? _catalog;
    private IReadOnlyList<AdministrativePattern>? _patterns;
    private List<ValidationIssue>? _patternIssues;
    private IReadOnlyList<ValidationIssue>? _validation;

    internal (int Default, int Draft) ReferenceCounts() => (_tools.Count, DescribeDraftTools().Count());

    public Workspace(string root, string? draftStaging, IEnumerable<string> protectedRoots, ContentProfiles.Selection? selection)
    {
        var scope = new CatalogReadScope(root);
        _root = scope.Root;
        if (!scope.DirectoryExists(Path.Combine(_root, "countries")))
            throw new DirectoryNotFoundException();
        if (selection is not null)
        {
            using var timeout = new CancellationTokenSource(RequestTimeout);
            _draftCatalog = new DraftCatalog(_root, timeout.Token, selection);
            _catalog = _draftCatalog.Profile!.Catalog;
            timeout.Token.ThrowIfCancellationRequested();
        }
        _draftStorage = draftStaging is null ? null : new DraftStorage(_root, draftStaging, protectedRoots, selection is not null);
        var tools = DescribeTools();
        if (selection is not null) tools = tools.Append(ProfileTool());
        if (_draftStorage is not null) tools = tools.Concat(DescribeDraftTools());
        _tools = tools.ToDictionary(tool => tool.Tool.Name, StringComparer.Ordinal);
        Handlers = new McpServerHandlers
        {
            ListToolsHandler = (_, _) => ValueTask.FromResult(new ListToolsResult
            {
                Tools = _tools.Values.Select(tool => tool.Tool).ToArray()
            }),
            CallToolHandler = (request, token) => CallAsync(request.Params, token),
            ListResourcesHandler = async (_, token) => new ListResourcesResult
            {
                Resources = await AccessResourceAsync(WorkspaceResources.List, token)
            },
            ReadResourceHandler = (request, token) =>
                AccessResourceAsync(scope => WorkspaceResources.Read(scope, request.Params?.Uri), token)
        };
    }

    public McpServerHandlers Handlers { get; }

    private ContentCatalog Catalog(CancellationToken token)
    {
        if (_catalog is not null) return _catalog;
        var catalog = ContentCatalog.Load(new CatalogReadScope(_root, token));
        token.ThrowIfCancellationRequested();
        return _catalog = catalog;
    }

    private IReadOnlyList<AdministrativePattern> Patterns(CancellationToken token)
    {
        if (_patterns is not null) return _patterns;
        var issues = new List<ValidationIssue>();
        var patterns = GovernmentCatalog.LoadPatterns(new CatalogReadScope(_root, token), issues);
        token.ThrowIfCancellationRequested();
        _patternIssues = issues;
        return _patterns = patterns;
    }

    private async ValueTask<CallToolResult> CallAsync(CallToolRequestParams? request, CancellationToken token)
    {
        if (string.IsNullOrEmpty(request?.Name) || !_tools.TryGetValue(request.Name, out var tool))
            throw new McpProtocolException("Unknown tool. Use tools/list to find enabled operations.", McpErrorCode.InvalidParams);
        try
        {
            var args = new ToolArguments(request.Arguments, tool.Parameters);
            return await RunAsync(cancellation =>
            {
                var data = tool.Run(args, cancellation);
                cancellation.ThrowIfCancellationRequested();
                return Result(data);
            }, token);
        }
        catch (ToolInputException error)
        {
            return Result(new { error.Code, error.Message }, isError: true);
        }
        catch (CatalogReadException error)
        {
            return Result(new { code = "workspace_unavailable", error.Message }, isError: true);
        }
        catch (Exception error) when (error is JsonException or IOException or UnauthorizedAccessException)
        {
            return Result(new { code = "workspace_unavailable", message = "Check the authored workspace files and restart the MCP process." }, isError: true);
        }
    }

    private async ValueTask<T> AccessResourceAsync<T>(Func<CatalogReadScope, T> read, CancellationToken token)
    {
        try { return await RunAsync(cancellation => read(new CatalogReadScope(_root, cancellation)), token); }
        catch (Exception error) when (error is ToolInputException or CatalogReadException or IOException or UnauthorizedAccessException)
        {
            throw new McpProtocolException(error is ToolInputException or CatalogReadException
                ? error.Message : "The resource could not be read.", McpErrorCode.InvalidParams);
        }
    }

    private async ValueTask<T> RunAsync<T>(Func<CancellationToken, T> run, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!_workspaceAccess.Wait(0, token))
            throw new ToolInputException("workspace_busy", "One workspace operation is already running. Retry after it completes.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(RequestTimeout);
        try
        {
            return await Task.Run(() => run(timeout.Token), timeout.Token);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            throw new ToolInputException("work_limit", "The operation exceeded its work deadline.");
        }
        finally
        {
            _workspaceAccess.Release();
        }
    }

    private static CallToolResult Result(object result, bool isError = false)
    {
        using var buffer = new ResultBuffer();
        JsonSerializer.Serialize(buffer, result, JsonOptions);
        var json = buffer.GetBuffer().AsSpan(0, (int)buffer.Length);
        return new CallToolResult
        {
            StructuredContent = JsonSerializer.Deserialize<JsonElement>(json),
            Content = [new TextContentBlock { Text = Encoding.UTF8.GetString(json) }],
            IsError = isError
        };
    }

    private sealed class ResultBuffer : MemoryStream
    {
        public override void Write(byte[] buffer, int offset, int count)
        {
            if (Length + count > MaxResultBytes)
                throw new ToolInputException("response_limit", "The response exceeds 24 KiB. Try a smaller page or request metadata.");
            base.Write(buffer, offset, count);
        }
    }

    private static object Page<T, TResult>(IEnumerable<T> rows, ToolArguments args, Func<T, TResult> select)
    {
        var page = rows.Skip(args.Offset).Take(args.Limit + 1).ToArray();
        return new
        {
            items = page.Take(args.Limit).Select(select).ToArray(),
            offset = args.Offset,
            limit = args.Limit,
            nextOffset = page.Length > args.Limit && args.Offset + args.Limit <= MaxOffset
                ? (int?)(args.Offset + args.Limit) : null
        };
    }

    private sealed record ToolDefinition(Tool Tool, ToolParameter[] Parameters, Func<ToolArguments, CancellationToken, object> Run);

    private static ToolDefinition Define(string name, string description, Func<ToolArguments, CancellationToken, object> run,
        ToolParameter[]? parameters = null, bool paged = false, bool writes = false, bool destructive = false)
    {
        parameters ??= [];
        if (paged)
            parameters = [.. parameters,
                new("offset", "Zero-based row offset. Continue with nextOffset.", Minimum: 0, Maximum: MaxOffset),
                new("limit", "Rows per page. Defaults to 10.", Minimum: 1, Maximum: MaxPageSize)];
        var schema = JsonSerializer.SerializeToElement(new
        {
            type = "object",
            properties = parameters.ToDictionary(parameter => parameter.Name, parameter => parameter.Schema(), StringComparer.Ordinal),
            required = parameters.Where(parameter => parameter.Required).Select(parameter => parameter.Name).ToArray(),
            additionalProperties = false
        });
        return new(new Tool
        {
            Name = name,
            Description = description,
            InputSchema = schema,
            Annotations = new ToolAnnotations { ReadOnlyHint = !writes, DestructiveHint = destructive, IdempotentHint = !writes, OpenWorldHint = false }
        }, parameters, run);
    }
}
