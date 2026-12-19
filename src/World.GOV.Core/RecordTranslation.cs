namespace World.GOV.Core;

// A proposed title or display name. Historical schemas and technical text remain unchanged.
public sealed record RecordTranslation(int Format, string PublicationId, string Kind, string Country,
    string Id, string Source, string Locale, string Value)
{
    public bool Valid() => Format == 1 && PublicationId is { Length: 64 } && PublicationId.All(char.IsAsciiHexDigit) &&
        Kind is "country" or "incident" or "standard" or "postmortem" &&
        Country is { Length: 2 or 3 } && Country.All(char.IsAsciiLetterUpper) &&
        Id is { Length: > 0 and <= 128 } && !string.IsNullOrWhiteSpace(Source) &&
        Locale != null && Locale != "en-US" && WebsiteLocale.ValidTag(Locale) &&
        Value is { Length: > 0 and <= 512 } && !string.IsNullOrWhiteSpace(Value) && WebsiteLocale.Compatible(Source, Value);
}
