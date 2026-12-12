using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using World.GOV.Core.Federation;

namespace World.GOV.Tooling;

internal sealed class FederationWire(string schemaDirectory)
{
    public const int Version = 1;
    public const int ManifestBytes = 2 * 1024;
    public const int EnvelopeBytes = 4 * 1024;
    public const string Provenance = "public-fictional";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) }
    };

    private readonly ContentSchema _manifest = new(Path.Combine(schemaDirectory, "federation-manifest-v1.schema.json"));
    private readonly ContentSchema _envelope = new(Path.Combine(schemaDirectory, "federation-envelope-v1.schema.json"));

    public (FederationManifest Manifest, string Digest) ReadManifest(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length > ManifestBytes) throw new JsonException("Federation manifest exceeds the byte limit.");
        var snapshot = bytes.ToArray();
        var manifest = Read<FederationManifest>(_manifest, snapshot);
        if (!IsPlainText(manifest.DisplayName)) throw new JsonException("Expected a plain-text federation display name.");
        return (manifest, Digest(snapshot));
    }

    public FederationEnvelope ReadEnvelope(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length > EnvelopeBytes) throw new JsonException("Federation envelope exceeds the byte limit.");
        var envelope = Read<FederationEnvelope>(_envelope, bytes);
        if (envelope.Payload.Text is { } text && !IsPlainText(text))
            throw new JsonException("Expected plain-text fictional prose.");
        return envelope;
    }

    public static byte[] Write<T>(T value) => JsonSerializer.SerializeToUtf8Bytes(value, Json);
    public static string Digest(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes));

    public static bool IsIdentifier(string id) => id is { Length: >= 2 and <= 64 } && char.IsAsciiLetterLower(id[0]) &&
        id.All(character => char.IsAsciiLetterLower(character) || char.IsAsciiDigit(character) || character == '-');

    private static T Read<T>(ContentSchema schema, ReadOnlyMemory<byte> bytes)
        => schema.ReadElement<T>(ReadObject(bytes), Json);

    internal static JsonElement ReadObject(ReadOnlyMemory<byte> bytes)
    {
        const int maxDepth = 4;
        var reader = new Utf8JsonReader(bytes.Span, new JsonReaderOptions { MaxDepth = maxDepth });
        while (reader.Read())
        {
            if (reader.TokenType is not (JsonTokenType.PropertyName or JsonTokenType.String)) continue;
            // JSON string decoding is lazy and throws InvalidOperationException on invalid Unicode.
            try { _ = reader.GetString(); }
            catch (InvalidOperationException error) { throw new JsonException("Invalid Unicode in federation JSON.", error); }
        }
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = maxDepth, AllowDuplicateProperties = false });
        if (document.RootElement.ValueKind != JsonValueKind.Object) throw new JsonException("Expected a JSON object.");
        return document.RootElement.Clone();
    }

    internal static bool IsPlainText(string value) =>
        !string.IsNullOrWhiteSpace(value) && !value.Contains('<') && !value.Contains('>') &&
        value.EnumerateRunes().All(rune => Rune.GetUnicodeCategory(rune) is not
            (UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator));
}
