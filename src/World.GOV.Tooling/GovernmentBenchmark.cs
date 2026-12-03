using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Independent archive workloads. Only a marked local fixture can produce benchmark artifacts.</summary>
public static class GovernmentBenchmark
{
    private const string EventType = "fixture.scale";
    private const string Operation = "documentation.request";
    private static readonly JsonSerializerOptions StableJson = new(GovernmentCatalog.JsonOptions) { NewLine = "\n" };
    private sealed record Workload(int Cases, int Reports, int Audit, int Pending, int Agencies, int Receipts);

    public static object Run(string repositoryRoot, string fixturePath, string profile)
    {
        var fixture = ContentFixture.Open(repositoryRoot, fixturePath);
        var info = ContentFixture.ReadInfo(fixture);
        if (info.Profile != "minimal")
            throw new ArgumentException("Use a minimal content fixture for independent government measurements.");
        var content = ContentCatalog.Load(fixture);
        var catalog = GovernmentCatalog.LoadForContent(content);
        ContentBenchmark.ValidateFixture(fixture, content, catalog);
        var schemaPath = Path.Combine(fixture, "schemas", "government-state-v1.schema.json");
        if (profile == "boundary") return CheckBoundaries(catalog, schemaPath, fixture, info.Seed);

        var dimensions = profile switch
        {
            "minimal" => new Workload(8, 8, 8, 1, 1, 4),
            "cases" => new Workload(1_600, 8, 8, 1, 1, 4),
            "reports" => new Workload(8, 3_200, 8, 1, 1, 4),
            "audit" => new Workload(8, 8, 4_800, 1, 1, 4),
            "pending" => new Workload(8, 8, 8, 64, 1, 4),
            "agencies" => new Workload(8, 8, 8, 1, 24, 4),
            "receipts" => new Workload(8, 512, 8, 1, 1, 512),
            "large" => new Workload(1_600, 3_200, 4_800, 48, 24, 512),
            _ => throw new ArgumentException("Choose minimal, cases, reports, audit, pending, agencies, receipts, large or boundary.")
        };
        var (state, generateMs) = Measure(() => CreateState(catalog, dimensions, info.Seed));
        var runs = new[] { "first", "warm" }.Select(pass => RunPass(pass, content, catalog, schemaPath, state)).ToArray();
        return new { profile, info.Seed, dimensions, generateMs, epoch = ContentFixture.Epoch, passes = runs };
    }

    public static object RunConstitutions(string repositoryRoot)
    {
        var catalog = GovernmentCatalog.Load(repositoryRoot);
        catalog.ThrowIfInvalid();
        var scenarios = catalog.ConstitutionalScenarios.OrderBy(s => s.Id, StringComparer.Ordinal).ToArray();
        if (scenarios.Length == 0) throw new InvalidOperationException("Reviewed constitutional scenarios are required.");
        var agency = catalog.Agencies.First(x => x.Id == ConstitutionalRuntime.Agency);
        var engine = new GovernmentEngine(catalog);
        return new[] { 0, 400, 1_600 }.Select(count =>
        {
            var input = new GovernmentState
            {
                Cases = Enumerable.Range(0, count).Select(i => CreateCase(i, agency.Id, 4202)).ToList()
            };
            var samples = new[] { "first", "warm" }.Select(pass =>
            {
                var (run, executeMs) = Measure(() =>
                {
                    var state = input;
                    var operations = 0;
                    foreach (var scenario in scenarios)
                    {
                        var result = engine.Run(state, scenario.Id, ContentFixture.Epoch, demonstration: true);
                        state = result.State;
                        operations += result.Operations;
                    }
                    return (state, operations);
                });
                var (_, verifyMs) = Measure(() => { GovernmentStateStore.Validate(run.state, catalog); return true; });
                var receipts = run.state.Audit.Where(x => x.ConstitutionalTransition is not null).ToArray();
                if (receipts.Length != scenarios.Sum(s => s.Commands.Count) || receipts.Length != run.operations)
                    throw new InvalidDataException("A reviewed constitutional transition was skipped.");
                return new { pass, executeMs, verifyMs, receipts = receipts.Length, receiptHash = Hash(receipts) };
            }).ToArray();
            return new { backgroundCases = count, scenarios = scenarios.Length, samples };
        }).ToArray();
    }

    private static GovernmentState CreateState(GovernmentCatalog catalog, Workload workload, int seed)
    {
        string[] agencies = Enumerable.Range(0, workload.Agencies).Select(i => FormattableString.Invariant($"SCALE-{i:D2}")).ToArray();
        catalog.Agencies.AddRange(agencies.Select(id => new AgencyManifest
        {
            Id = id, Name = $"Synthetic office {id}", Motto = "Synthetic only.", Mandate = "Review synthetic records.",
            Subscriptions = [new(EventType, Operation)], Schedules = [new("daily", EventType)]
        }));
        var state = new GovernmentEngine(catalog).Run(new(), "constitution-fixture", ContentFixture.Epoch.AddDays(-90),
            demonstration: true).State;
        var cases = Enumerable.Range(0, workload.Cases).Select(i => CreateCase(i, agencies[i % agencies.Length], seed)).ToArray();
        state.Cases.AddRange(cases);
        for (var i = 0; i < workload.Audit; i++)
        {
            var item = cases[i % cases.Length];
            var message = Event(item, i, item.CreatedAt.AddMinutes(1));
            state.Audit.Add(new(message.Id, message, Operation, "Synthetic review recorded.", item.Status, item.Status, []));
            state.ProcessedEvents.Add(message.Id);
        }
        for (var i = 0; i < workload.Reports; i++)
        {
            var item = cases[i % cases.Length];
            var id = GovernmentEngine.StableId(item.Id, "report", i.ToString(System.Globalization.CultureInfo.InvariantCulture));
            var report = new GovernmentReport(id, item.Id, item.AssignedAgency, item.CreatedAt.AddMinutes(1), item.Title,
                $"Synthetic report {id}. Retained administrative context.", item.Classification, item.Origin, true);
            state.Reports.Add(report);
            if (i < workload.Receipts)
                state.Outbox.Add(new(GovernmentEngine.StableId(id, "receipt"), id, report.Title, report.Body, "Published",
                    FormattableString.Invariant($"https://github.com/{catalog.Configuration.Repository}/issues/{i + 1}")));
        }
        for (var i = 0; i < workload.Pending; i++)
        {
            // Hold work for an active case so the older cases can exercise archive retention.
            var item = cases[1 + 2 * (i % (cases.Length / 2))];
            state.Pending.Add(Event(item, workload.Audit + i, ContentFixture.Epoch.AddDays(2)) with { ScheduledForLater = true });
        }
        return GovernmentCaseReferences.Assign(state with { Revision = 1, LastRunAt = ContentFixture.Epoch });

        static AdministrativeEvent Event(AdministrativeCase item, int index, DateTimeOffset at) =>
            new(GovernmentEngine.StableId(item.Id, "scale-event", index.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                EventType, "EXECUTIVE", item.AssignedAgency, at, item.Id, item.Id, null, 0);
    }

    private static AdministrativeCase CreateCase(int index, string agency, int seed)
    {
        var id = FormattableString.Invariant($"SCALE-{unchecked((uint)seed):X8}-{index:D6}");
        var at = ContentFixture.Epoch.AddDays(index % 2 == 0 ? -90 : -1).AddSeconds(index);
        return new()
        {
            Id = id, Title = $"Synthetic case {id}", OriginalProblem = "Synthetic archive scale check.",
            AssignedAgency = agency, ParticipatingAgencies = [agency], CreatedAt = at, ApprovedForPublicRelease = true,
            OriginalDeadline = at.AddYears(1), CurrentDeadline = at.AddYears(1)
        };
    }

    private static object RunPass(string pass, ContentCatalog content, GovernmentCatalog catalog, string schemaPath, GovernmentState state)
    {
        var (encoded, serializeMs) = Measure(() => JsonSerializer.Serialize(state, StableJson));
        var schema = new ContentSchema(schemaPath, measure: true);
        var (_, schemaReadMs) = Measure(() => schema.ReadJson<GovernmentState>(encoded, StableJson));
        var (_, validateMs) = Measure(() => { GovernmentStateStore.Validate(state, catalog); return true; });
        var (package, packMs) = Measure(() => GovernmentArchive.Pack(state, catalog));
        var (index, indexMs) = Measure(() => GovernmentArchive.ReadIndex(package.Index, catalog));
        var (_, hashMs) = Measure(() => index.Parts.All(part => GovernmentArchive.Hash(package.Files[part.Path]) == part.Sha256));
        var (restored, unpackMs) = Measure(() => GovernmentArchive.Unpack(package.Index, path => package.Files[path], catalog, schemaPath));
        var restoredPackage = GovernmentArchive.Pack(restored, catalog);
        if (package.Index != restoredPackage.Index || package.Files.Any(file => restoredPackage.Files[file.Key] != file.Value))
            throw new InvalidDataException("Archive round trip changed its canonical package.");
        var (scheduled, schedulerMs) = Measure(() => GovernmentScheduler.Run(catalog, restored, ContentFixture.Epoch, preview: true));
        var retry = GovernmentScheduler.Run(catalog, scheduled.State, ContentFixture.Epoch.ToOffset(TimeSpan.FromHours(5)), preview: true);
        var capacity = Math.Min(catalog.Configuration.Limits.CasesPerRun, catalog.Configuration.Limits.PendingMessages - state.Pending.Count);
        if (scheduled.State.Cases.Count - restored.Cases.Count > capacity ||
            scheduled.Operations > Math.Min(catalog.Configuration.Limits.OperationsPerRun, catalog.Configuration.Limits.ReportsPerRun) ||
            retry.State.Cases.Select(c => c.Id).Distinct().Count() != retry.State.Cases.Count ||
            (capacity <= 1 && retry.Operations != 0))
            throw new InvalidDataException("The scheduler exceeded a budget or repeated a UTC key.");
        var (projection, projectionMs) = Measure(() => GovernmentProjection.Create(catalog, restored, ContentFixture.Epoch));
        var (output, exportMs) = Measure(() => StaticSiteExporter.ExportFixture(content, catalog, restored, "succeeded"));
        var (_, verifyPublicationMs) = Measure(() =>
        {
            GovernmentPublicationVerifier.Verify(output, catalog, restored, requireCanonical: false);
            return true;
        });
        var (pageRows, pageReadMs) = Measure(() => ReadPages(output));
        var parts = index.Parts.Select(p => new { p.Path, encodedBytes = p.Bytes, expandedBytes = ExpandedBytes(package.Files[p.Path]) }).ToArray();
        using var process = Process.GetCurrentProcess();
        return new
        {
            pass, serializeMs, schemaReadMs, schemaMs = schema.ValidationTime.TotalMilliseconds, validateMs, packMs, indexMs,
            hashMs, unpackMs, schedulerMs, scheduled.Operations, retryOperations = retry.Operations, projectionMs, exportMs,
            verifyPublicationMs, pageReadMs, pageRows, output, stateBytes = Encoding.UTF8.GetByteCount(encoded),
            restoredHash = Hash(restored), archiveIndexHash = GovernmentArchive.Hash(package.Index), indexBytes = Encoding.UTF8.GetByteCount(package.Index),
            parts, active = index.Cases.Count(c => !c.Archived), archived = index.Cases.Count(c => c.Archived),
            audit = restored.Audit.Count, reports = restored.Reports.Count, constitutionalReceipts = restored.Audit.Count(x => x.ConstitutionalTransition is not null),
            projectionHash = Hash(projection), publicationBytes = Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories)
                .Sum(path => new FileInfo(path).Length), peakWorkingSetBytes = process.PeakWorkingSet64
        };
    }

    private static int ReadPages(string output)
    {
        var root = Path.Combine(output, "government");
        var rows = 0;
        foreach (var family in new[] { "cases", "reports", "documents" })
        {
            var index = JsonSerializer.Deserialize<PublicIndex>(File.ReadAllText(Path.Combine(root, family, "index.json")), StableJson)!;
            var count = 0;
            foreach (var page in index.Pages)
            {
                using var document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, page.Path)));
                var length = document.RootElement.GetArrayLength();
                if (length != page.Count || length > index.PageSize) throw new InvalidDataException("Invalid registry page.");
                count += length;
            }
            if (count != index.Count) throw new InvalidDataException("Incomplete public registry.");
            rows += count;
        }
        return rows;
    }

    private static long ExpandedBytes(string content)
    {
        using var input = new MemoryStream(Convert.FromBase64String(content));
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        gzip.CopyTo(output);
        return output.Length;
    }

    private static object CheckBoundaries(GovernmentCatalog catalog, string schemaPath, string fixture, int seed)
    {
        var state = CreateState(catalog, new(8, 8, 8, 1, 1, 4), seed);
        var path = Path.Combine(fixture, $"archive-boundary-{Guid.NewGuid():N}");
        GovernmentArchiveStore.Write(path, state, catalog, schemaPath);
        var previous = GovernmentArchive.Pack(state, catalog);
        var over = state with { Revision = 2, Reports = state.Reports.ToList() };
        over.Reports[0] = over.Reports[0] with { Body = new string('x', GovernmentArchive.MaximumExpandedPartBytes) };
        new ContentSchema(schemaPath).ReadJson<GovernmentState>(JsonSerializer.Serialize(over, StableJson), StableJson);
        var expanded = Rejected(() => GovernmentArchiveStore.Write(path, over, catalog, schemaPath), "expanded size budget");
        var bytes = new byte[GovernmentArchive.MaximumFileBytes];
        new Random(seed).NextBytes(bytes);
        over.Reports[0] = over.Reports[0] with { Body = Convert.ToBase64String(bytes) };
        var encoded = Rejected(() => GovernmentArchiveStore.Write(path, over, catalog, schemaPath), "compressed size budget");
        var index = Rejected(() => GovernmentArchive.ReadIndex(new string(' ', GovernmentArchive.MaximumFileBytes + 1), catalog),
            "Archive index is too large");
        var nineParts = new GovernmentArchiveIndex(2, catalog.Configuration.Repository, state.Revision,
            catalog.Configuration.ActiveRetentionDays, new() { Revision = state.Revision }, [],
            Enumerable.Range(0, GovernmentArchive.MaximumParts + 1).Select(i =>
            {
                var hash = GovernmentArchive.Hash(i.ToString(System.Globalization.CultureInfo.InvariantCulture));
                return new ArchivePart($"objects/{hash}.gz.b64", hash, 1);
            }).ToArray());
        var count = Rejected(() => GovernmentArchive.ReadIndex(JsonSerializer.Serialize(nineParts, StableJson), catalog), "Invalid archive");
        if (File.ReadAllText(Path.Combine(path, "state.json")) != previous.Index ||
            previous.Files.Any(file => File.ReadAllText(Path.Combine(path, file.Key)) != file.Value) ||
            Directory.EnumerateFiles(Path.Combine(path, "objects")).Count() != previous.Files.Count ||
            GovernmentArchiveStore.Read(path, catalog, schemaPath).Revision != state.Revision)
            throw new InvalidDataException("An over-limit backup modified the previous snapshot.");
        return new { path, expanded, encoded, index, count, previousRevision = state.Revision };
    }

    private static string Rejected(Action operation, string expected)
    {
        try { operation(); }
        catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException && ex.Message.Contains(expected, StringComparison.Ordinal))
        { return ex.Message; }
        throw new InvalidDataException($"Archive guard did not reject {expected}.");
    }

    private static string Hash<T>(T value) => GovernmentArchive.Hash(JsonSerializer.Serialize(value, StableJson));

    private static (T Value, double Milliseconds) Measure<T>(Func<T> run)
    {
        var start = Stopwatch.GetTimestamp();
        var value = run();
        return (value, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }
}
