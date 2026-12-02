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

    public ContentSchema(string path, bool measure = false, CatalogReadScope? scope = null)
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
        _schema = JsonSchema.Build(document.RootElement.Clone(), options);
        _measure = measure;
    }

    public T Read<T>(string path, JsonSerializerOptions options)
    {
        var start = _measure ? Stopwatch.GetTimestamp() : 0;
        var text = ReadText(path);
        if (_measure) FileReadTime += Stopwatch.GetElapsedTime(start);
        return ReadJson<T>(text, options);
    }

    private string ReadText(string path) => _scope?.ReadText(path) ?? File.ReadAllText(path);

    public T ReadJson<T>(string json, JsonSerializerOptions options)
    {
        var start = _measure ? Stopwatch.GetTimestamp() : 0;
        using var document = JsonDocument.Parse(json);
        if (_measure)
        {
            ParseTime += Stopwatch.GetElapsedTime(start);
            start = Stopwatch.GetTimestamp();
        }
        var result = _schema.Evaluate(document.RootElement, new EvaluationOptions { OutputFormat = OutputFormat.Flag });
        if (_measure) _validationTime += Stopwatch.GetElapsedTime(start);
        if (!result.IsValid)
        {
            result = _schema.Evaluate(document.RootElement, new EvaluationOptions { OutputFormat = OutputFormat.List });
            using var report = JsonDocument.Parse(JsonSerializer.Serialize(result));
            var details = report.RootElement.GetProperty("details").EnumerateArray()
                .Where(detail => detail.TryGetProperty("errors", out _)).ToArray();
            var messages = details.SelectMany(detail => detail.GetProperty("errors").EnumerateObject().Select(error =>
                    $"{detail.GetProperty("instanceLocation").GetString()}: {error.Value.GetString()}"));
            var field = details.Length == 1 ? details[0].GetProperty("instanceLocation").GetString() : null;
            throw new JsonException($"Schema validation failed: {string.Join("; ", messages)}", field, null, null);
        }
        start = _measure ? Stopwatch.GetTimestamp() : 0;
        var value = document.RootElement.Deserialize<T>(options) ?? throw new JsonException("Expected a JSON object.");
        if (_measure) DeserializeTime += Stopwatch.GetElapsedTime(start);
        return value;
    }
}
