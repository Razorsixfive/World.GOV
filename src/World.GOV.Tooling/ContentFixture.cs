using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using World.GOV.Core;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Deterministic local inputs for the existing loaders. Nothing is written under countries or government in the checkout.</summary>
public static class ContentFixture
{
    internal const string MarkerFile = ".worldgov-fixture.json";
    internal const string SlugPrefix = "synthetic-fixture-";
    internal const string Tag = "worldgov-synthetic-fixture";
    internal static readonly DateTimeOffset Epoch = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    internal const string Scenario = "fixture-intelligence";
    private const string Standard = "GOV-FIXTURE-001";
    private const string Pattern = "ADP-901";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true, NewLine = "\n", DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { type =>
            {
                if (type.Type != typeof(HistoricalDate)) return;
                foreach (var property in type.Properties) property.ShouldSerialize = (_, _) => true;
            } }
        }
    };
    private static readonly string[] Regions = ["Europe", "Africa", "Asia", "North America", "South America", "Oceania", "Antarctica"];

    public static string Generate(string repositoryRoot, string profile, int seed)
    {
        var (countries, incidents) = profile switch
        {
            "minimal" => (2, 10), "small" => (10, 100), "medium" => (50, 1_000),
            "large" => (200, 10_000), "extreme" => (200, 50_000),
            _ => throw new ArgumentException("Choose minimal, small, medium, large or extreme.")
        };
        var lab = LabRoot(repositoryRoot);
        var destination = Path.Combine(lab, FormattableString.Invariant($"{profile}-{seed}"));
        RequirePlainDirectories(destination);
        if (Directory.Exists(destination) || File.Exists(destination))
            throw new IOException($"Fixture destination already exists: {destination}. Choose another seed or move the old fixture.");
        var root = Path.Combine(lab, $".pending-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(Path.Combine(root, "schemas"));
        foreach (var schema in new[] { "country-v1", "incident-v1", "incident-v2", "source-registry-v1", "website-locale-v1",
            "government-v1", "agency-v1", "administrative-pattern-v1", "government-scenario-v1",
            "government-state-v1", "government-archive-v2", "constitutional-runtime-v1", "historical-periods-v1",
            "territorial-registry-v1", "historical-relationships-v1", "historical-postmortems-v1", "civilizational-library-v1" })
        {
            var file = schema + ".schema.json";
            var schemaText = File.ReadAllText(Path.Combine(repositoryRoot, "schemas", file));
            WriteText(root, "schemas/" + file, schemaText.ReplaceLineEndings("\n"));
        }

        var perCountry = incidents / countries;
        var ids = Enumerable.Range(0, countries).Select(n => $"Q{(char)('A' + n / 26)}{(char)('A' + n % 26)}").ToArray();
        int Year(int row) => (row % perCountry) switch
        {
            0 => -600,
            1 => 900,
            2 => 1400,
            _ => 1800 + (int)(Mix(seed, row) % 224)
        };
        string IncidentId(int row) => FormattableString.Invariant($"{ids[row / perCountry]}-{Math.Abs(Year(row)):D4}-{(row % perCountry) + 1:D3}");
        for (var country = 0; country < countries; country++)
        {
            var id = ids[country];
            var peer = ids[(country + 1) % countries];
            var slug = SlugPrefix + id.ToLowerInvariant();
            var relative = "countries/" + slug;
            var files = new List<string>(perCountry);
            var sources = new List<SourceReference>(perCountry);
            for (var index = 0; index < perCountry; index++)
            {
                var row = country * perCountry + index;
                var incidentId = IncidentId(row);
                var label = FormattableString.Invariant($"Synthetic fixture {id} #{index + 1}");
                var source = FormattableString.Invariant($"SRC-{id}-FIXTURE-{index + 1:D3}");
                var date = MakeDate(index, Year(row));
                var shared = index % 5 == 0;
                var relation = shared ? ((country + 1) % countries) * perCountry : row - 1;
                var path = $"incidents/{incidentId}.json";
                files.Add(path);
                sources.Add(new()
                {
                    Id = source, Title = label, Url = $"https://worldgov-fixture.invalid/sources/{source}", Language = "en-US",
                    Publisher = "Synthetic fixture publisher", PublishedDate = "2026-01-01", AccessedDate = "2026-01-01",
                    Notes = "Reserved test URL. No historical source is asserted."
                });
                Write(root, $"{relative}/{path}", new GovernmentIncident
                {
                    Id = incidentId, CountryIds = shared ? [id, peer] : [id],
                    Regions = [Regions[(int)(Mix(seed, row) % (uint)Regions.Length)]], Date = date,
                    Category = index % 2 == 0 ? "Political" : "PublicAdministration", Title = label,
                    Historical = new()
                    {
                        Summary = "Synthetic development data. This record describes an invented institution and event.",
                        Sources = [source], EvidenceStatus = date.Circa ? "Uncertain" : "Documented",
                        Uncertainty = date.Circa ? "The approximate date is part of the fixture." : null
                    },
                    Satire = new()
                    {
                        CommitMessage = "test(fixture): rehearse a fictional transition",
                        DiagnosticId = "GOV901", DiagnosticMessage = "Synthetic fixture diagnostic.",
                        Standards = [Standard], AdministrativePatterns = row == 0 ? [Pattern] : []
                    },
                    Tags = [Tag],
                    Relations = [new() { IncidentId = IncidentId(relation), Type = "Context", Label = "Related synthetic event" }],
                    Translations = index % 3 == 0
                        ? new Dictionary<string, IncidentTranslation> { ["da-DK"] = new() { Title = $"Syntetisk testdata {id} {incidentId}" } }
                        : new Dictionary<string, IncidentTranslation>()
                });
            }

            var standardPath = $"standards/{Standard}.md";
            WriteText(root, $"{relative}/{standardPath}", $"# {Standard}: Synthetic fixture standard\n\nFor local development only.\n");
            Write(root, $"{relative}/country.json", new CountryDefinition
            {
                Id = id, Slug = slug, DisplayName = $"Synthetic fixture country {id}", NativeName = $"Synthetic fixture country {id}",
                DefaultLocale = "en-US", SupportedLocales = ["en-US", "da-DK"],
                IncidentFiles = files, StandardFiles = [standardPath], HistoricalCoverage = new() { StartYear = -600, EndYear = 2026 },
                ExtensionAssembly = country == 0 ? "World.GOV.Tests" : null
            });
            Write(root, $"{relative}/sources.json", new SourceRegistryFile { Sources = sources });
        }

        Write(root, "locales/en-US.json", new WebsiteLocale
        { Locale = "en-US", NativeName = "English", EnglishName = "English", Strings = new Dictionary<string, string> { ["Synthetic fixture"] = "Synthetic fixture" } });
        Write(root, "locales/da-DK.json", new WebsiteLocale
        { Locale = "da-DK", NativeName = "Dansk", EnglishName = "Danish", Strings = new Dictionary<string, string> { ["Synthetic fixture"] = "Syntetiske testdata" } });
        var periods = ids.Select((id, i) => new FixturePeriod(id, 900, 1400,
            IncidentId(i * perCountry + 1), IncidentId(i * perCountry + 2))).ToArray();
        Write(root, "fixture-periods.json", periods);
        WriteGeography(root, IncidentId(0));
        WriteGovernment(root, IncidentId(0));
        if (profile == "minimal") WriteConstitution(root, periods[0]);
        for (var index = 0; index < periods.Length; index++)
        {
            // Exercise both evidence-backed and uncovered countries at each scale.
            if (profile == "minimal" || index % 4 != 3)
                WriteHistoricalFixture(root, periods[index]);
        }
        WriteGraphFixture(root, periods[0], ids[1], profile is "large" or "extreme");
        for (var country = 0; country < countries; country++)
        {
            var row = country * perCountry;
            WritePostmortemFixture(root, ids[country], IncidentId(row), MakeDate(0, Year(row)), ids[1], country == 0);
        }
        Write(root, MarkerFile, new FixtureInfo(profile, seed, countries, incidents));
        // A single rename publishes the completed fixture and fails if another process won the same name.
        Directory.Move(root, destination);
        return destination;
    }

    public static string Open(string repositoryRoot, string path)
    {
        var root = Path.GetFullPath(path, Path.GetFullPath(repositoryRoot));
        var relative = Path.GetRelativePath(LabRoot(repositoryRoot), root);
        if (relative.StartsWith(".", StringComparison.Ordinal) || Path.IsPathRooted(relative) || relative.Contains(Path.DirectorySeparatorChar) ||
            !File.Exists(Path.Combine(root, MarkerFile)))
            throw new ArgumentException("Select a generated fixture directory directly under .artifacts/content-lab.");
        RequirePlainDirectories(root);
        return root;
    }

    internal static void RequirePlainDirectories(string path)
    {
        for (var item = new DirectoryInfo(path); item is not null; item = item.Parent)
            if (item.Exists && (item.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException($"Fixture paths cannot use linked directories: {item.FullName}");
    }

    internal static FixtureInfo ReadInfo(string root) =>
        JsonSerializer.Deserialize<FixtureInfo>(File.ReadAllText(Path.Combine(root, MarkerFile)), Json)
        ?? throw new InvalidDataException("Missing fixture metadata.");

    internal static FixturePeriod[] ReadPeriods(string root) =>
        JsonSerializer.Deserialize<FixturePeriod[]>(File.ReadAllText(Path.Combine(root, "fixture-periods.json")), Json)
        ?? throw new InvalidDataException("Missing fixture periods.");

    private static string LabRoot(string root) => Path.GetFullPath(Path.Combine(root, ".artifacts", "content-lab"));

    private static void WriteGraphFixture(string root, FixturePeriod period, string peer, bool dense)
    {
        var owner = period.Country;
        var source = $"SRC-{owner}-FIXTURE-001";
        var peerSource = $"SRC-{peer}-FIXTURE-001";
        var institution = new HistoricalNodeRef("Institution", $"{owner}-ENTITY-FIXTURE-OFFICE");
        var incident = new HistoricalNodeRef("Incident", period.OpeningIncident);
        var peerCountry = new HistoricalNodeRef("Country", peer);
        var date = new HistoricalDate { Precision = "year", StartYear = 900, Calendar = "gregorian", DisplayText = "900 (synthetic)" };
        var unknown = new HistoricalDate { Precision = "unknown", Calendar = "gregorian", DisplayText = "Unknown" };
        var documented = new HistoricalContext
        {
            EvidenceStatus = "Documented", Summary = "An invented institutional relationship for local verification.",
            Sources = [source]
        };
        var edges = new List<HistoricalRelationship>
        {
            Edge("ENABLED", institution, incident, "Enabled", "DocumentedRelationship", date, documented),
            Edge("DISPUTED", incident, institution, "Disputed", "ScholarlyInterpretation", unknown, documented with
            {
                EvidenceStatus = "Disputed", Sources = [source, peerSource],
                Uncertainty = "Two invented accounts disagree about whether the incident affected the office."
            }),
            Edge("CROSS", institution, peerCountry, "Influenced", "ScholarlyInterpretation", unknown, documented with
            {
                EvidenceStatus = "Uncertain", Sources = [peerSource],
                Uncertainty = "The invented accounts leave the period and scope of influence open."
            })
        };
        var entities = new List<HistoricalEntity> { new(institution, "Synthetic fixture office", documented) };
        if (dense)
        {
            // 946 forward edges plus a return edge create high-degree pages and a directed cycle.
            var nodes = Enumerable.Range(0, 44).Select(index => new HistoricalNodeRef("Institution",
                FormattableString.Invariant($"{owner}-ENTITY-DENSE-{index:D2}"))).ToArray();
            entities.AddRange(nodes.Select(node => new HistoricalEntity(node, node.Id, documented)));
            for (var from = 0; from < nodes.Length; from++)
                for (var to = from + 1; to < nodes.Length; to++)
                    edges.Add(Edge(FormattableString.Invariant($"DENSE-{from:D2}-{to:D2}"), nodes[from], nodes[to],
                        "SharedContext", "ChronologicalAssociation", date, documented));
            edges.Add(Edge("DENSE-RETURN", nodes[1], nodes[0], "SharedContext", "ChronologicalAssociation", date, documented));
        }
        Write(root, $"countries/{SlugPrefix}{owner.ToLowerInvariant()}/relationships.json",
            new HistoricalRelationshipDataset(1, owner, entities, edges));

        HistoricalRelationship Edge(string id, HistoricalNodeRef from, HistoricalNodeRef to, string type, string basis,
            HistoricalDate periodDate, HistoricalContext evidence) => new($"{owner}-REL-FIXTURE-{id}", from, to, type, basis,
                periodDate, evidence, "Synthetic fixture accounts", "docs/development.md#profiles");
    }

    private static void WritePostmortemFixture(string root, string country, string incident, HistoricalDate date, string peer, bool failure)
    {
        var source = $"SRC-{country}-FIXTURE-001";
        var peerSource = $"SRC-{peer}-FIXTURE-001";
        var claim = new PostmortemClaim("Synthetic clerk", new()
        {
            EvidenceStatus = "Documented", Summary = "An invented institutional change for local verification.", Sources = [source]
        });
        var sections = HistoricalPostmortem.SectionKeys.ToDictionary(key => key, _ =>
            new PostmortemSection([], "This item is outside the invented evidence coverage."), StringComparer.Ordinal);
        sections["outcomes"] = new([claim]);
        if (failure)
        {
            var explanation = new PostmortemClaim("Synthetic first account", new()
            {
                EvidenceStatus = "Disputed", Summary = "The first invented account attributes the delay to a filing rule.",
                Uncertainty = "The second invented account gives a different explanation.", Sources = [source, peerSource]
            });
            sections["factors"] = new([explanation, explanation with
            {
                Attribution = "Synthetic records office",
                Evidence = explanation.Evidence with { Summary = "A second possible factor was delayed communication." }
            }]);
            sections["interpretations"] = new([explanation, new("Synthetic second account", new()
            {
                EvidenceStatus = "Interpretive", Summary = "The second invented account emphasizes a change in office responsibilities.",
                Uncertainty = "Relative importance is unresolved.", Sources = [peerSource]
            })], "The two invented accounts assign different causes.");
            sections["impact"] = new([], "The invented accounts supply no usable impact measurement.");
        }
        var report = new HistoricalPostmortem($"{country}-PM-FIXTURE", $"Synthetic postmortem for {country}",
            failure ? "Failure" : "Successful change", incident, $"Synthetic setting {country}", date.DisplayText,
            "docs/development.md#profiles", claim, claim, [new(date, claim, incident)], sections,
            failure ? [new("Institution", $"{country}-ENTITY-FIXTURE-OFFICE")] : [],
            failure ? [$"{country}-REL-FIXTURE-DISPUTED"] : [],
            failure ? new("This invented office moved the filing cabinet to a different committee.", [Pattern]) : null);
        Write(root, $"countries/{SlugPrefix}{country.ToLowerInvariant()}/postmortems.json",
            new HistoricalPostmortemDataset(1, country, [report]));
    }

    private static uint Mix(int seed, int row)
    {
        // Fixed unsigned arithmetic keeps the generated catalog reproducible across runtimes and cultures.
        var value = unchecked((uint)seed + (uint)row * 0x9E3779B9);
        value = unchecked((value ^ (value >> 16)) * 0x85EBCA6B);
        return value ^ (value >> 13);
    }

    private static HistoricalDate MakeDate(int index, int year)
    {
        var precision = index switch { 1 => "range", 2 => "approximate", 3 => "day", _ => "year" };
        return new()
        {
            StartYear = year, EndYear = index == 1 ? 1400 : null, Calendar = "gregorian",
            Precision = precision, Circa = index == 2, Month = index == 3 ? 5 : null, Day = index == 3 ? 12 : null,
            DisplayText = year < 0 ? "600 BCE (synthetic)" : year.ToString(CultureInfo.InvariantCulture) + " (synthetic)"
        };
    }

    private static void WriteGeography(string root, string sourceIncident)
    {
        static object Feature(string id, string name, int west, bool disputed = false) => new
        {
            Type = "Feature", Id = id,
            Properties = new { Name = name, Region = "Europe", Disputed = disputed },
            Geometry = new
            {
                Type = "Polygon",
                Coordinates = new[] { new[] { new[] { west, 40 }, [west + 8, 40], [west + 8, 48], [west, 48], [west, 40] } }
            }
        };
        Write(root, "geography/modern-reference.geojson", new
        {
            Type = "FeatureCollection",
            Features = new[] { Feature("XAA", "Synthetic registered area", 0), Feature("XAC", "Synthetic proposal", 10),
                Feature("XAD", "Synthetic unsupported area", 20, disputed: true) }
        });
        Write(root, "geography/registry.json", new
        {
            SchemaVersion = 1, Source = "synthetic",
            Mappings = new[] { new { FeatureId = "XAA", CountryId = "QAA", ProposalId = (string?)null },
                new { FeatureId = "XAC", CountryId = "QAC", ProposalId = (string?)"country-fixture" } },
            Places = new[] { new { IncidentId = sourceIncident, FeatureId = "XAA", Name = "Synthetic place", Longitude = 4,
                Latitude = 44, SourceId = "SRC-QAA-FIXTURE-001", GeographyId = "SYN-1" } }
        });
        Write(root, "geography/fixture-proposals.json", new
        {
            SchemaVersion = 1, Repository = "worldgov-fixture/synthetic",
            Issues = new[] { new { Id = "country-fixture", Title = "Synthetic country proposal", Labels = new[] { "country-module" } } }
        });
    }

    private static void WriteGovernment(string root, string sourceIncident)
    {
        Write(root, "government/government.json", new GovernmentConfiguration
        {
            Repository = "worldgov-fixture/synthetic",
            Executive = new("Synthetic fixture", ["Fixture examiner"], Enumerable.Range(1, 10)
                .Select(number => FormattableString.Invariant($"Synthetic fixture article {number}.")).ToArray())
        });
        Write(root, "government/agencies/assessment/agency.json", new AgencyManifest
        {
            Id = "FIX-ASSESS", Name = "Synthetic assessment office", Mandate = "Produce a fixture assessment.", Motto = "Synthetic only.",
            IntelligenceDesks = [new("SIM-FIX-ASSESS", "assessment", 1, "QAA")],
            Subscriptions = [new("fixture.detect", "signal.detect", "FIX-REVIEW", "fixture.review"), new("fixture.verify", "signal.verify")]
        });
        Write(root, "government/agencies/review/agency.json", new AgencyManifest
        {
            Id = "FIX-REVIEW", Name = "Synthetic review office", Mandate = "Verify a fixture assessment.", Motto = "Synthetic only.",
            IntelligenceDesks = [new("SIM-FIX-REVIEW", "verification", 2, "QAB")],
            Subscriptions = [new("fixture.review", "signal.review", "FIX-ASSESS", "fixture.verify")]
        });
        Write(root, $"government/patterns/{Pattern}.json", new AdministrativePattern
        {
            Id = Pattern, Name = "Synthetic Evidence Review", Intent = "Verify fixture evidence.",
            Motivation = "Exercise provenance links.", Applicability = "Local synthetic catalogs.",
            Behavior = "Route the fixture assessment for a second opinion.", Example = "review.Verify(assessment);",
            FictionalOutcome = "Verification reported.", ActualConsequence = "Both findings remain on record.",
            FailureMode = "Two offices can disagree.", Verification = "Inspect the signed fixture findings.",
            Agencies = ["FIX-ASSESS", "FIX-REVIEW"], Policies = [$"QAA:{Standard}"],
            HistoricalIncidents = [sourceIncident], Scenarios = [Scenario]
        });
        Write(root, $"government/scenarios/{Scenario}.json", new GovernmentScenario(1, Scenario, "Synthetic fixture scenario",
            [new("FIX-INT-001", "Synthetic evidence review", "Verify the fixture report.", "FIX-ASSESS", "fixture.detect")
            { Patterns = [Pattern], HistoricalIncidents = [sourceIncident] }]));
    }

    private static void WriteHistoricalFixture(string root, FixturePeriod fixture)
    {
        var opening = FixtureBoundary(fixture.StartYear, 1, 1);
        var transition = FixtureBoundary(fixture.EndYear, 5, 1);
        var firstId = $"{fixture.Country}-HIST-FIRST";
        var secondId = $"{fixture.Country}-HIST-SECOND";
        HistoricalContext Evidence(string source) => new()
        {
            Summary = "Synthetic fixture evidence for local development.", EvidenceStatus = "Documented",
            Sources = [$"SRC-{fixture.Country}-FIXTURE-{source}"]
        };
        Write(root, $"countries/{SlugPrefix}{fixture.Country.ToLowerInvariant()}/history.json", new HistoricalDataset
        {
            CountryId = fixture.Country,
            Periods =
            [
                new(firstId, "Synthetic opening period", "First fixture arrangement", opening, transition, Evidence("002"))
                { IncidentIds = [fixture.OpeningIncident] },
                new(secondId, "Synthetic later period", "Second fixture arrangement", transition, null, Evidence("003"))
                { IncidentIds = [fixture.TransitionIncident] }
            ],
            Transitions =
            [
                new($"{fixture.Country}-HIST-TRANSITION", "Synthetic transition", transition, Evidence("003"))
                { FromPeriodId = firstId, ToPeriodId = secondId, IncidentIds = [fixture.TransitionIncident] }
            ]
        });
    }

    private static HistoricalDate FixtureBoundary(int year, int month, int day) => new()
    {
        StartYear = year, Month = month, Day = day, Calendar = "gregorian", Precision = "day",
        DisplayText = FormattableString.Invariant($"{year:D4}-{month:D2}-{day:D2} (synthetic)")
    };

    private static void WriteConstitution(string root, FixturePeriod period)
    {
        Write(root, "government/agencies/constitution/agency.json", new AgencyManifest
        {
            Id = ConstitutionalRuntime.Agency, Name = "Synthetic constitutional office",
            Mandate = "Record fixture transitions.", Motto = "Synthetic only.",
            Subscriptions = [new(ConstitutionalRuntime.Operation, ConstitutionalRuntime.Operation)]
        });
        var opening = new ConstitutionalArrangement("fixture-charter", [GovernmentSystem.Dictatorship],
            ["records-office"], ["records-act"], [], [
                new("chief", ConstitutionalRole.HeadOfGovernment, "records-office",
                    [new(ConstitutionalPower.Executive, "central"), new(ConstitutionalPower.Amend, "central")])
            ]);
        var successor = new ConstitutionalArrangement("fixture-replacement", [GovernmentSystem.Anarchy],
            ["local-records"], [], [], [new("desk", ConstitutionalRole.Peer, "local-records", [])]);
        var start = new DateOnly(period.StartYear, 1, 1);
        var end = new DateOnly(period.EndYear, 1, 1);
        Write(root, "government/constitution/simulations/constitution-fixture.json",
            new ConstitutionalScenario(1, "constitution-fixture", "Synthetic constitutional transition", start,
                opening, [new("chief", "sim-chief")], [period.OpeningIncident, period.TransitionIncident], [],
                [new("fixture-transition", end, ConstitutionalAction.Revolution, "sim-chief") { Arrangement = successor }]));
    }

    private static void Write<T>(string root, string path, T value) => WriteText(root, path, JsonSerializer.Serialize(value, Json) + "\n");

    private static void WriteText(string root, string path, string value)
    {
        var file = Path.Combine(root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, value);
    }
}

internal sealed record FixtureInfo(string Profile, int Seed, int Countries, int Incidents);
internal sealed record FixturePeriod(string Country, int StartYear, int EndYear, string OpeningIncident, string TransitionIncident);
