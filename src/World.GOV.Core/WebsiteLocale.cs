namespace World.GOV.Core;

public sealed partial record WebsiteLocale
{
    public static bool ValidTag(string tag) => System.Text.RegularExpressions.Regex.IsMatch(tag,
        @"\A[a-z]{2,3}(?:-[A-Z][a-z]{3})?(?:-[A-Z]{2})?\z");

    public static bool SafeText(string value) =>
        !value.Any(c => c is '<' or '>' or >= '\u202A' and <= '\u202E' or >= '\u2066' and <= '\u2069' ||
            char.IsControl(c) && c is not ('\r' or '\n' or '\t'));

    public static bool Compatible(string source, string value)
    {
        if (!SafeText(value) || !SafeText(source)) return false;
        try
        {
            System.Text.CompositeFormat.Parse(source);
            System.Text.CompositeFormat.Parse(value);
            return Slots(source).SequenceEqual(Slots(value));
        }
        catch (FormatException) { return false; }
    }

    private static IEnumerable<string> Slots(string value) =>
        PlaceholderPattern().Matches(value).Select(m => m.Groups[1].Value).Order(StringComparer.Ordinal);

    [System.Text.RegularExpressions.GeneratedRegex(@"(?<!\{)(?:\{\{)*\{(\d+)")]
    private static partial System.Text.RegularExpressions.Regex PlaceholderPattern();

    public int SchemaVersion { get; init; } = 1;
    public required string Locale { get; init; }
    public required string NativeName { get; init; }
    public required string EnglishName { get; init; }
    public string Direction { get; init; } = "ltr";
    public IReadOnlyDictionary<string, string> Strings { get; init; } = new Dictionary<string, string>();
}
