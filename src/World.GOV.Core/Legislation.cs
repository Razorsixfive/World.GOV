using System.Text.Json.Serialization;

namespace World.GOV.Core.Government;

[JsonConverter(typeof(JsonStringEnumConverter<LawChange>))]
public enum LawChange { Enact, Amend, Replace, Renew }

[JsonConverter(typeof(JsonStringEnumConverter<LegalAction>))]
public enum LegalAction { Repeal, Exempt, ReviewExemption, Uphold, Invalidate, Interpret, Jurisdiction, Appeal, Remand }

/// <summary>One reviewed sitting. The assembly records an aggregate fictional ballot.</summary>
public sealed record Bill(string Id, DateOnly Sitting, string Sponsor, string Reviewer, int Yes, int No,
    string Signer, string Scope, string Law, string Subject, bool Require, DateOnly Effective)
{
    public string District { get; init; } = "capital";
    public LawChange Change { get; init; }
    public string? Previous { get; init; }
    public DateOnly? Sunset { get; init; }
    public DateOnly? TransitionUntil { get; init; }
    public bool Emergency { get; init; }
    public IReadOnlyList<string> Dependencies { get; init; } = [];
}

/// <summary>Version and Related name earlier docket entries. A party is always synthetic.</summary>
public sealed record LegalMotion(string Id, DateOnly Date, string Actor, string Scope, LegalAction Action,
    string Version, string? Related = null, string? Party = null, bool? Finding = null);

public sealed record LegislativeDocket(int SchemaVersion, DateOnly Through, IReadOnlyList<Bill> Bills,
    IReadOnlyList<LegalMotion> Motions);

public sealed record LegalReceipt(DateOnly Date, string Entry, string Outcome, string Version,
    string? Actor = null, ConstitutionalGrant? Required = null, string? Related = null);

public sealed record FictionalLegislation(string Scenario, string Checkpoint, ConstitutionalSnapshot Charter,
    LegislativeDocket Facts, IReadOnlyList<LegalReceipt> Audit, IReadOnlyList<string> ActiveVersions,
    IReadOnlyList<string> ControllingVersions, IReadOnlyList<string> Exemptions);
