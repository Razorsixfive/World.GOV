using System.Text.Json;
using System.Diagnostics;
using Json.Schema;

namespace World.GOV.Tooling;

internal sealed class ContentSchema
{
    private readonly JsonSchema _schema;

    private readonly bool _measure;
    private TimeSpan _validationTime;
    public TimeSpan ValidationTime => _validationTime;

    public ContentSchema(string path, bool measure = false)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var registry = new SchemaRegistry();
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
        return ReadJson<T>(File.ReadAllText(path), options);
    }

    public T ReadJson<T>(string json, JsonSerializerOptions options)
    {
        using var document = JsonDocument.Parse(json);
        var start = _measure ? Stopwatch.GetTimestamp() : 0;
        var result = _schema.Evaluate(document.RootElement, new EvaluationOptions { OutputFormat = OutputFormat.Flag });
        if (_measure) _validationTime += Stopwatch.GetElapsedTime(start);
        if (!result.IsValid)
        {
            result = _schema.Evaluate(document.RootElement, new EvaluationOptions { OutputFormat = OutputFormat.List });
            using var report = JsonDocument.Parse(JsonSerializer.Serialize(result));
            var messages = report.RootElement.GetProperty("details").EnumerateArray()
                .Where(detail => detail.TryGetProperty("errors", out _))
                .SelectMany(detail => detail.GetProperty("errors").EnumerateObject().Select(error =>
                    $"{detail.GetProperty("instanceLocation").GetString()}: {error.Value.GetString()}"));
            throw new JsonException($"Schema validation failed: {string.Join("; ", messages)}");
        }
        return document.RootElement.Deserialize<T>(options) ?? throw new JsonException("Expected a JSON object.");
    }
}
