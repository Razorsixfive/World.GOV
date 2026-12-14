using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace World.GOV.Core;

// Public recognition has no account identifiers, journal references or posting history.
public sealed record CommunityProfile(string Alias, int Sources, int Incidents, int Developer, int Satire)
{
    [JsonIgnore] public int Count => Sources + Incidents + Developer + Satire;
    [JsonIgnore] public int Credits => Sources * 100 + Incidents * 500 + (Developer + Satire) * 200;
    [JsonIgnore] public IEnumerable<string> Medals
    {
        get
        {
            if (Sources > 0) yield return "Source scout";
            if (Incidents > 0) yield return "History keeper";
            if (Developer > 0) yield return "Code clerk";
            if (Satire > 0) yield return "Official satirist";
            if (Count >= 5) yield return "Distinguished public servant";
        }
    }
}

public sealed record CommunityBoard(int Format, string Publication, DateTimeOffset ReviewedUtc,
    CommunityProfile[] Profiles)
{
    public const int Limit = 65536;
    public const int PageSize = 10;
    public const int Minimum = 3;
    public const int Maximum = 512;

    public bool Current(DateTimeOffset now) => ReviewedUtc.Offset == TimeSpan.Zero &&
        ReviewedUtc != default && now >= ReviewedUtc && now - ReviewedUtc < TimeSpan.FromDays(1);

    public static bool ValidAlias(string alias) => alias is { Length: 14 } &&
        alias.StartsWith("Clerk-", StringComparison.Ordinal) && alias.Skip(6).All(char.IsAsciiHexDigitLower);

    public IEnumerable<(int Rank, CommunityProfile Profile)> Page(int page)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(page);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(page, (Profiles.Length + PageSize - 1) / PageSize);
        return Profiles.Skip(page * PageSize).Take(PageSize)
            .Select(p => (1 + Profiles.TakeWhile(other => other.Credits > p.Credits).Count(), p));
    }

    // The pin comes from the independently reviewed site build, never from downloaded data.
    public static CommunityBoard Read(ReadOnlySpan<byte> bytes, string pin, string publication, DateTimeOffset now)
    {
        if (bytes.Length is 0 or > Limit || Convert.ToHexStringLower(SHA256.HashData(bytes)) != pin ||
            publication is not { Length: 64 } || !publication.All(char.IsAsciiHexDigitLower))
            throw new InvalidDataException();
        var board = JsonSerializer.Deserialize<CommunityBoard>(bytes, new JsonSerializerOptions
        {
            AllowDuplicateProperties = false, MaxDepth = 4, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true
        });
        if (board is not { Format: 1 } || board.Publication != publication || !board.Current(now) ||
            board.Profiles is not { Length: >= Minimum and <= Maximum } ||
            board.Profiles.Any(p => p == null || !ValidAlias(p.Alias) ||
                p.Sources is < 0 or > Maximum || p.Incidents is < 0 or > Maximum ||
                p.Developer is < 0 or > Maximum || p.Satire is < 0 or > Maximum || p.Count == 0) ||
            board.Profiles.Sum(p => p.Count) > Maximum ||
            board.Profiles.DistinctBy(p => p.Alias).Count() != board.Profiles.Length ||
            !board.Profiles.SequenceEqual(board.Profiles.OrderByDescending(p => p.Credits).ThenBy(p => p.Alias, StringComparer.Ordinal)) ||
            !bytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(board)))
            throw new InvalidDataException();
        return board;
    }
}
