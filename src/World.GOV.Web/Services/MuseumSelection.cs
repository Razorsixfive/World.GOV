namespace World.GOV.Web.Services;

public sealed record MuseumSelection(string Country, string At, string? Compare = null, string? With = null,
    string? Event = null)
{
    public string Location(string path = "museum") =>
        $"{path}?country={Uri.EscapeDataString(Country)}&at={Uri.EscapeDataString(At)}" +
        (Compare is null ? "" : $"&compare={Uri.EscapeDataString(Compare)}") +
        (With is null ? "" : $"&with={Uri.EscapeDataString(With)}") +
        (Event is null ? "" : $"&event={Uri.EscapeDataString(Event)}");

    public string CompilerLocation() => (this with { Event = null }).Location("history/compiler");
}
