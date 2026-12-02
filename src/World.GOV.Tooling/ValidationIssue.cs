namespace World.GOV.Tooling;

public sealed record ValidationIssue(
    string Severity,
    string Code,
    string Message,
    string? FilePath = null)
{
    public string? RecordId { get; init; }
    public string? Field { get; init; }
    public string? Check { get; init; }
}

public sealed record StandardDocument(
    string Country,
    string Id,
    string Title,
    string FilePath,
    string Content);

