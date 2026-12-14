using System.Text.Json;
using System.Diagnostics;
using Json.Schema;

namespace World.GOV.Tooling;

internal sealed class ContentSchema
{
    private readonly JsonSchema _schema;

    private readonly bool _measure;
    private readonly CatalogReadScope? _scope;
    private TimeSpan _validationTime;
    public TimeSpan ValidationTime => _validationTime;
    public TimeSpan FileReadTime { get; private set; }
    public TimeSpan ParseTime { get; private set; }
    public TimeSpan DeserializeTime { get; private set; }

    public ContentSchema(string path, bool measure = false, CatalogReadScope? scope = null, string? arrayProperty = null)
    {
        _scope = scope;
        using var document = JsonDocument.Parse(ReadText(path));
        var registry = new SchemaRegistry();
        if (scope is not null) registry.Fetch = (_, _) => null;
        var options = new BuildOptions { Dialect = Dialect.Draft202012, SchemaRegistry = registry };
        if (Path.GetFileName(path) is "government-state-v1.schema.json" or "government-archive-v2.schema.json")
        {
            var runtimePath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, "constitutional-runtime-v1.schema.json");
            if (File.Exists(runtimePath))
            {
                using var runtime = JsonDocument.Parse(File.ReadAllText(runtimePath));
                registry.Register(JsonSchema.Build(runtime.RootElement.Clone(), options));
            }
        }
        var root = document.RootElement.Clone();
        if (arrayProperty is not null)
        {
            // Validate one staged item before merging it. Retain local references to shared definitions.
            var item = root.GetProperty("properties").GetProperty(arrayProperty).GetProperty("items")
                .EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
            if (root.TryGetProperty("$defs", out var definitions)) item["$defs"] = definitions;
            root = JsonSerializer.SerializeToElement(item);
        }
        _schema = JsonSchema.Build(root, options);
        _measure = measure;
    }

    public T Read<T>(string path, JsonSerializerOptions options)
    {
        var start = _measure ? Stopwatch.GetTimestamp() : 0;
        var text = ReadText(path);
        if (_measure) FileReadTime += Stopwatch.GetElapsedTime(start);
        return ReadJson<T>(text, options);
    }

    public T? ReadOptional<T>(string path, JsonSerializerOptions options, Func<JsonElement, ContentSchema>? select = null) where T : class
    {
        if (_scope is null && !File.Exists(path)) return null;
        var start = _measure ? Stopwatch.GetTimestamp() : 0;
        var text = _scope is null ? ReadText(path) : _scope.ReadTextIfFile(path);
        if (_measure) FileReadTime += Stopwatch.GetElapsedTime(start);
        return text is null ? null : ReadJson<T>(text, options, select);
    }

    private string ReadText(string path) => _scope?.ReadText(path) ?? File.ReadAllText(path);

    public T ReadJson<T>(string json, JsonSerializerOptions options, Func<JsonElement, ContentSchema>? select = null)
    {
        var start = _measure ? Stopwatch.GetTimestamp() : 0;
        using var document = JsonDocument.Parse(json, new JsonDocumentOptions { AllowDuplicateProperties = false });
        if (_measure)
        {
            ParseTime += Stopwatch.GetElapsedTime(start);
            start = Stopwatch.GetTimestamp();
        }
        return (select?.Invoke(document.RootElement) ?? this).ReadElement<T>(document.RootElement, options, start);
    }

    public T ReadElement<T>(JsonElement element, JsonSerializerOptions options) =>
        ReadElement<T>(element, options, _measure ? Stopwatch.GetTimestamp() : 0);

    private T ReadElement<T>(JsonElement element, JsonSerializerOptions options, long start)
    {
        var result = _schema.Evaluate(element, new EvaluationOptions { OutputFormat = OutputFormat.Flag });
        if (_measure) _validationTime += Stopwatch.GetElapsedTime(start);
        if (!result.IsValid)
        {
            result = _schema.Evaluate(element, new EvaluationOptions { OutputFormat = OutputFormat.List });
            using var report = JsonDocument.Parse(JsonSerializer.Serialize(result));
            var details = report.RootElement.GetProperty("details").EnumerateArray()
                .Where(detail => detail.TryGetProperty("errors", out _)).ToArray();
            var messages = details.SelectMany(detail => detail.GetProperty("errors").EnumerateObject().Select(error =>
                    $"{detail.GetProperty("instanceLocation").GetString()}: {error.Value.GetString()}"));
            var field = details.Length == 1 ? details[0].GetProperty("instanceLocation").GetString() : null;
            throw new JsonException($"Schema validation failed: {string.Join("; ", messages)}", field, null, null);
        }
        start = _measure ? Stopwatch.GetTimestamp() : 0;
        var value = element.Deserialize<T>(options) ?? throw new JsonException("Expected a JSON object.");
        if (_measure) DeserializeTime += Stopwatch.GetElapsedTime(start);
        return value;
    }
}
