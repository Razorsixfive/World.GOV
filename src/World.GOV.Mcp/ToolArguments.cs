using System.Text.Json;
using System.Text.RegularExpressions;

namespace World.GOV.Mcp;

internal sealed record ToolParameter(string Name, string Description, bool Required = false, string? Pattern = null,
    string[]? Choices = null, int? Minimum = null, int? Maximum = null,
    JsonValueKind Shape = JsonValueKind.String, int MaxLength = 128)
{
    public bool IsInteger => Minimum is not null;

    public Dictionary<string, object> Schema()
    {
        var properties = new Dictionary<string, object>
        {
            ["type"] = IsInteger ? "integer" : Shape.ToString().ToLowerInvariant(),
            ["description"] = Description
        };
        if (IsInteger)
        {
            properties["minimum"] = Minimum!.Value;
            properties["maximum"] = Maximum!.Value;
        }
        else if (Shape == JsonValueKind.String)
        {
            properties["minLength"] = 1;
            properties["maxLength"] = MaxLength;
            if (Pattern is not null) properties["pattern"] = Pattern;
            if (Choices is not null) properties["enum"] = Choices;
        }
        else if (Shape == JsonValueKind.Array)
        {
            properties["minItems"] = 1;
            properties["maxItems"] = DraftStorage.MaxBatchRecords;
            properties["items"] = new
            {
                type = "object",
                properties = new
                {
                    draftId = new { type = "string", pattern = DraftStorage.IdPattern },
                    version = new { type = "integer", minimum = 1, maximum = int.MaxValue }
                },
                required = new[] { "draftId", "version" },
                additionalProperties = false
            };
        }
        return properties;
    }

    public void Validate(JsonElement value)
    {
        if (IsInteger)
        {
            if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var number) ||
                number < Minimum || number > Maximum)
                throw new ToolInputException("invalid_argument", $"{Name} must be an integer from {Minimum} to {Maximum}.");
            return;
        }
        if (value.ValueKind == Shape && Shape is JsonValueKind.Object or JsonValueKind.Array) return;
        if (value.ValueKind != JsonValueKind.String || Shape != JsonValueKind.String ||
            value.GetString() is not { Length: > 0 } text || text.Length > MaxLength ||
            string.IsNullOrWhiteSpace(text) || text.Any(char.IsControl) ||
            Pattern is not null && !Regex.IsMatch(text, Pattern, RegexOptions.CultureInvariant) ||
            Choices is not null && !Choices.Contains(text, StringComparer.Ordinal))
            throw new ToolInputException("invalid_argument", $"{Name} does not match the advertised tool schema.");
    }
}

internal sealed class ToolArguments
{
    private readonly Dictionary<string, JsonElement> _values;

    public ToolArguments(IEnumerable<KeyValuePair<string, JsonElement>>? values, ToolParameter[] parameters)
    {
        _values = values?.ToDictionary(StringComparer.Ordinal) ?? [];
        if (_values.Keys.Any(name => !parameters.Any(parameter => parameter.Name == name)))
            throw new ToolInputException("invalid_argument", "Pass only parameters defined in the tool schema.");
        foreach (var parameter in parameters)
        {
            if (_values.TryGetValue(parameter.Name, out var value)) parameter.Validate(value);
            else if (parameter.Required)
                throw new ToolInputException("invalid_argument", $"{parameter.Name} is required.");
        }
    }

    public string? Text(string name) => _values.TryGetValue(name, out var value) ? value.GetString() : null;
    public bool Has(string name) => _values.ContainsKey(name);
    public JsonElement Value(string name) => _values[name];
    public int Number(string name, int fallback) => _values.TryGetValue(name, out var value) ? value.GetInt32() : fallback;
    public bool Metadata => Text("detail") == "metadata";
    public int Offset => Number("offset", 0);
    public int Limit => Number("limit", 10);
}

internal sealed class ToolInputException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
