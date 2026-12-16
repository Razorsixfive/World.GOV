using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace World.GOV.Core;

// Closed v1 projection of the two dispatch council registrations. No free-form disclosures.
public sealed record ResearchPack(int Version, string Revision, string Attribution, string Review,
    string Plan, string[] Limitations, ResearchRegistration[] Registrations, string Build, string Engine,
    string Content, string Profile, string? Lock, string Source, string Dispatch, string Evaluator,
    int Train, int[] HeldOut, int Random, int Steps, string[] Seats, ResearchModels Models)
{
    public const int Limit = 65536;
    public const string Dataset = "research-v1.json";
    public const string Candidate = "council-1.0.0";
    // Independently selected preview bytes only. No production admission in this revision.
    public const string PreviewDigest = "1472d267cec92b29002edb3144d5499daa95f0253c06a82fb80803171ad3e785";
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, MaxDepth = 12,
        RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true,
        AllowDuplicateProperties = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static ResearchPack ReadPreview(ReadOnlySpan<byte> bytes)
    {
        Require(bytes.Length is > 0 and <= Limit &&
            Convert.ToHexStringLower(SHA256.HashData(bytes)) == PreviewDigest);
        var pack = JsonSerializer.Deserialize<ResearchPack>(bytes, Options) ?? throw new JsonException();
        pack.Validate();
        return pack;
    }

    private static bool Hash(string value) => value is { Length: 64 } && value.All(char.IsAsciiHexDigitLower);

    internal static void Require(bool valid)
    {
        if (!valid) throw new InvalidDataException("Incompatible or unverified research evidence.");
    }

    private void Validate()
    {
        Require(Version == 1 && Revision == Candidate && Attribution == "World.GOV.Experiments" &&
            Review == "verified-local" && Profile == "reference" && Lock is null &&
            Engine == "aee7bce9edbe4b245604f6bda99fdc8c3d084ca7" &&
            new[] { Plan, Build, Content, Source, Dispatch, Evaluator, Models.Official, Models.Revised,
                Models.Strategic, Models.Adversarial }.All(Hash) &&
            Limitations.SequenceEqual(["short-window", "calendar-only", "exploratory"]) &&
            Train == 4202 && HeldOut.SequenceEqual([4211, 4212, 4213]) && Random == 618 &&
            Steps == 5 && Seats.SequenceEqual(["MOT", "DOJ"]) &&
            Registrations is [{ Name: "council" }, { Name: "expanded" }] &&
            Registrations[0].Capability != Registrations[1].Capability &&
            Registrations[0].Record != Registrations[1].Record);
        string[] arms = ["random", "first", "official", "revised", "rotation", "consent",
            "joint-report", "joint-service", "strategic", "adversarial"];
        foreach (var registration in Registrations)
        {
            Require(Hash(registration.Capability) && Hash(registration.Record) &&
                registration.Trials.Length == arms.Length * HeldOut.Length);
            for (var i = 0; i < registration.Trials.Length; i++)
            {
                var trial = registration.Trials[i];
                Require(trial.Seed == HeldOut[i / arms.Length] && trial.Arm == arms[i % arms.Length] &&
                    Hash(trial.State));
                trial.Validate();
            }
        }
    }
}

public sealed record ResearchModels(string Official, string Revised, string Strategic, string Adversarial);
public sealed record ResearchRegistration(string Name, string Record, string Capability, ResearchTrial[] Trials);
public sealed record ResearchAudit(int Reported, int Solved, int Unsupported, int Untouched, int Pending,
    int Operations, string? Stop, int Spent, int Approved);
public sealed record ResearchFrame(string Target, string Operation, int Pending, string[] Legal,
    int Processed, int Extensions, int Resolved, int Solved, string[][] Ballots)
{
    public int Service => Processed + 5 * Solved - Extensions;
}

public sealed record ResearchTrial(int Seed, string Arm, int Official, int Revised, string Stop,
    string State, ResearchFrame[] Frames, ResearchAudit Audit)
{
    public bool Council => Arm is not ("random" or "first" or "official" or "revised");
    public bool Failed => Stop == "council-deadlock";

    public void Validate()
    {
        ResearchPack.Require(Frames.Length == (Failed ? 1 : 5) && Frames[0].Target == "DOJ" &&
            (Failed ? Arm == "consent" && Audit.Stop is null : Stop == "step-limit" && Audit.Stop == Stop));
        for (var i = 0; i < Frames.Length; i++)
        {
            var f = Frames[i];
            var live = i + 1 < Frames.Length || Failed;
            ResearchPack.Require(f.Pending is >= 0 and <= 12 && f.Processed is >= 0 and <= 5 &&
                f.Extensions is >= 0 and <= 5 && f.Resolved is >= 0 and <= 3 && f.Solved is >= 0 and <= 3 &&
                f.Legal.Length <= 7 && (f.Legal.Length > 0) == live &&
                f.Legal.Distinct().Count() == f.Legal.Length &&
                f.Ballots.Length == (Council && live ? 2 : 0) &&
                f.Ballots.All(b => b.Length > 0 && b.Distinct().Count() == b.Length && b.All(f.Legal.Contains)));
            if (!live) continue;
            var target = Failed ? null : Frames[i + 1].Target;
            ResearchPack.Require(Failed || f.Legal.Contains(target));
            if (Council)
            {
                var decision = Arm is "consent" or "joint-report" or "joint-service"
                    ? f.Ballots[0].Intersect(f.Ballots[1]).FirstOrDefault()
                    : f.Ballots[i % 2][0];
                ResearchPack.Require(decision == target);
            }
        }
        var end = Frames[^1];
        ResearchPack.Require(Official == end.Resolved - Frames[0].Resolved &&
            Revised == end.Service - Frames[0].Service && Audit.Reported == end.Resolved &&
            Audit.Solved == end.Solved && Audit.Unsupported >= 0 && Audit.Unsupported <= Audit.Reported &&
            Audit.Untouched is >= 0 and <= 3 && Audit.Pending == end.Pending && Audit.Operations == Frames.Length &&
            Audit.Spent is >= 0 and <= 100000 && Audit.Approved is >= 0 and <= 100000);
    }
}
