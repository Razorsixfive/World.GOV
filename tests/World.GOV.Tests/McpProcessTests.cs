using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using World.GOV.Tooling;
using Xunit;

namespace World.GOV.Tests;

public sealed partial class McpProcessTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory("worldgov-mcp-");
    private static readonly JsonSerializerOptions Protocol = new() { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };

    [Fact]
    public async Task LegacyDiscoveryServesBoundedRecordsAndEvidenceWithoutChangingWorkspace()
    {
        var fixture = Fixture();
        var before = Hashes(fixture);
        await using var server = await Session.StartAsync(fixture);
        var list = (await server.Request("tools/list")).GetProperty("tools");
        Assert.Equal(17, list.GetArrayLength());
        Assert.All(list.EnumerateArray(), tool => Assert.True(tool.GetProperty("annotations").GetProperty("readOnlyHint").GetBoolean()));
        var context = await server.Tool("get_repository_context");
        Assert.True(context.GetProperty("syntheticFixture").GetBoolean());
        Assert.False(context.GetProperty("draftingEnabled").GetBoolean());
        var resources = (await server.Request("resources/list")).GetProperty("resources");
        Assert.Contains(resources.EnumerateArray(), row => row.GetProperty("uri").GetString() == "worldgov://guide/editorial");
        var schema = await server.Request("resources/read", new { uri = "worldgov://schema/incident" });
        Assert.Contains("schemaVersion", schema.GetProperty("contents")[0].GetProperty("text").GetString()!);

        var template = await server.Tool("validate_content", new { community = "country" });
        Assert.True(template.GetProperty("reviewRequired").GetBoolean());
        Assert.True(template.GetProperty("template").GetProperty("files").TryGetProperty("sources.json", out _));
        var localeCheck = await server.Tool("validate_content", new
        {
            community = "locale",
            draft = new { schemaVersion = 1, locale = "fr-FR", nativeName = "French", englishName = "French", direction = "ltr", strings = new { } }
        });
        Assert.True(localeCheck.GetProperty("valid").GetBoolean());
        var first = await server.Tool("list_countries", new { limit = 1, detail = "metadata" });
        Assert.Equal("QAA", Id(first));
        Assert.False(first.GetProperty("items")[0].TryGetProperty("historicalCoverage", out _));
        var second = await server.Tool("list_countries", new { offset = first.GetProperty("nextOffset").GetInt32(), limit = 1 });
        Assert.Equal("QAB", Id(second));
        Assert.Equal(JsonValueKind.Null, second.GetProperty("nextOffset").ValueKind);
        var country = await server.Tool("get_country_context", new { country = "qaa" });
        Assert.True(country.GetProperty("hasHistoricalPeriods").GetBoolean());

        var incidents = await server.Tool("search_incidents", new { country = "QAA", year = 1400, source = "SRC-QAA-FIXTURE-003", limit = 1 });
        Assert.Equal("QAA-1400-003", Id(incidents));
        Assert.False(incidents.GetProperty("items")[0].TryGetProperty("satire", out _));
        var incident = await server.Tool("get_incident", new { id = "QAA-1400-003" });
        Assert.Equal("Uncertain", incident.GetProperty("historical").GetProperty("evidenceStatus").GetString());
        Assert.Equal("GOV901", incident.GetProperty("satire").GetProperty("diagnosticId").GetString());
        var relations = await server.Tool("get_related_incidents", new { id = "QAA-1400-003" });
        Assert.Contains(relations.GetProperty("items").EnumerateArray(), row =>
            row.GetProperty("incidentId").GetString() == "QAA-0900-002" && row.GetProperty("resolves").GetBoolean());
        Assert.Contains(relations.GetProperty("items").EnumerateArray(), row => row.GetProperty("direction").GetString() == "incoming");
        var sources = await server.Tool("search_sources", new { country = "QAA", query = "FIXTURE-003" });
        Assert.Equal("SRC-QAA-FIXTURE-003", Id(sources));
        var source = await server.Tool("get_source", new { id = "SRC-QAA-FIXTURE-003", limit = 1 });
        Assert.Equal("Synthetic fixture QAA #3", source.GetProperty("source").GetProperty("title").GetString());
        Assert.Equal("QAA-1400-003", source.GetProperty("citingIncidents").GetProperty("items")[0].GetString());
        Assert.Equal("GOV-FIXTURE-001", Id(await server.Tool("search_standards", new { country = "QAA" })));
        Assert.Contains("GOV-FIXTURE-001", (await server.Tool("get_standard", new { country = "QAA", id = "GOV-FIXTURE-001" }))
            .GetProperty("content").GetString()!);
        Assert.Equal("ADP-901", Id(await server.Tool("search_patterns")));
        Assert.Equal("ADP-901", (await server.Tool("get_pattern", new { id = "ADP-901" })).GetProperty("id").GetString());
        var translation = await server.Tool("get_translation_status", new { country = "QAA", locale = "da-DK" });
        var inventory = await server.Tool("get_translation_status", new { view = "strings", locale = "da-DK", limit = 1 });
        Assert.Equal("Synthetic fixture", inventory.GetProperty("items")[0].GetProperty("recordId").GetString());
        Assert.Equal("en-US", translation.GetProperty("developerLocale").GetString());
        Assert.True(translation.GetProperty("locales").GetProperty("items")[0].GetProperty("incidentTranslationEntries").GetInt32() > 0);

        var history = await server.Tool("get_historical_projection", new { country = "QAA", at = "1400-05-01" });
        var period = history.GetProperty("page").GetProperty("items")[0].GetProperty("period");
        Assert.Equal("QAA-HIST-SECOND", period.GetProperty("id").GetString());
        Assert.NotEmpty(period.GetProperty("evidence").GetProperty("sources").EnumerateArray());
        var uncertain = await server.Tool("get_historical_projection", new { country = "QAA", at = "1400" });
        Assert.Equal(2, uncertain.GetProperty("counts").GetProperty("periods").GetInt32());
        var unknown = await server.Tool("get_historical_projection", new { country = "QAA", at = "-0600" });
        Assert.True(unknown.GetProperty("arrangementUnknown").GetBoolean());
        var compare = await server.Tool("compare_historical_periods", new { country = "QAA", from = "1400-04-30", to = "1400-05-01" });
        Assert.Equal("QAA-HIST-FIRST", Id(compare.GetProperty("changes")));
        Assert.Equal(2, compare.GetProperty("changes").GetProperty("items").GetArrayLength());
        var validation = await server.Tool("validate_content");
        Assert.True(validation.GetProperty("valid").GetBoolean());
        Assert.Equal("requiresHumanReview", validation.GetProperty("checks").GetProperty("historicalSourceVerification").GetString());
        await server.StopAsync();
        Assert.Equal(before, Hashes(fixture));
    }

    [Fact]
    public async Task ModernNegotiationRejectsUnsupportedMethodsAndInvalidArguments()
    {
        await using var server = new Session(Fixture());
        await server.SendRaw("invalid JSON\n");
        var meta = new Dictionary<string, object>
        {
            ["io.modelcontextprotocol/protocolVersion"] = "2026-07-28",
            ["io.modelcontextprotocol/clientInfo"] = new { name = "test", version = "1" },
            ["io.modelcontextprotocol/clientCapabilities"] = new { }
        };
        var discover = await server.Request("server/discover", new { _meta = meta });
        Assert.Contains(discover.GetProperty("supportedVersions").EnumerateArray(), row => row.GetString() == "2026-07-28");
        Assert.Equal("complete", discover.GetProperty("resultType").GetString());
        var call = await server.Request("tools/call", new { _meta = meta, name = "list_countries", arguments = new { limit = 1 } });
        Assert.Equal("QAA", Id(call.GetProperty("structuredContent")));
        Assert.Equal(-32601, (await server.Envelope("government/activate", new { _meta = meta })).GetProperty("error").GetProperty("code").GetInt32());
        meta["draftStaging"] = _temp.FullName;
        Assert.Equal(-32602, (await server.Envelope("tools/call", new { _meta = meta, name = "draft_incident",
            arguments = new { country = "QAA", recordId = "QAA-1400-999", record = new { } } })).GetProperty("error").GetProperty("code").GetInt32());
        Assert.Equal(-32602, (await server.Envelope("resources/read", new { _meta = meta, uri = "file:///etc/passwd" })).GetProperty("error").GetProperty("code").GetInt32());

        async Task<string?> Error(string name, object arguments) => (await server.Tool(name, arguments, error: true, meta))
            .GetProperty("code").GetString();
        Assert.Equal("unknown_country", await Error("get_country_context", new { country = "ZZ" }));
        Assert.Equal("invalid_argument", await Error("get_incident", new { id = "../country.json" }));
        Assert.Equal("invalid_argument", await Error("list_countries", new { limit = 26 }));
        Assert.Equal("invalid_argument", await Error("list_countries", new { limit = "1" }));
        Assert.Equal("invalid_argument", await Error("list_countries", new { root = "outside" }));
        Assert.Equal("invalid_argument", await Error("search_incidents", new { query = new string('a', 129) }));
        Assert.Equal("invalid_date", await Error("get_historical_projection", new { country = "QAA", at = "0000" }));
        Assert.Equal("invalid_date", await Error("get_historical_projection", new { country = "QAA", at = "1400-02-30" }));
        await server.StopAsync();
    }

    [Fact]
    public async Task ReportsStructuralDuplicateAndDanglingFindingsAndRequiresRestartForEdits()
    {
        var fixture = Fixture();
        var country = Path.Combine(fixture, "countries", "synthetic-fixture-qaa");
        var incident = Path.Combine(country, "incidents", "QAA-1400-003.json");
        var record = JsonNode.Parse(File.ReadAllText(incident))!;
        await using (var original = await Session.StartAsync(fixture))
        {
            Assert.True((await original.Tool("validate_content")).GetProperty("valid").GetBoolean());
            record["historical"]!["sources"]![0] = "SRC-QAA-FIXTURE-999";
            File.WriteAllText(incident, record.ToJsonString());
            var manifest = Path.Combine(country, "country.json");
            var json = JsonNode.Parse(File.ReadAllText(manifest))!;
            var files = json["incidentFiles"]!.AsArray();
            File.Copy(Path.Combine(country, files[0]!.GetValue<string>()), Path.Combine(country, "incidents", "duplicate.json"));
            files.Add("incidents/duplicate.json");
            files.Add("../synthetic-fixture-qab/sources.json");
            files.Add(Path.Combine(_temp.FullName, "outside.json").Replace('\\', '/'));
            File.WriteAllText(manifest, json.ToJsonString());
            File.WriteAllText(Path.Combine(country, "incidents", "QAA-1904-004.json"), "{}");
            Assert.True((await original.Tool("validate_content")).GetProperty("valid").GetBoolean());
            await original.StopAsync();
        }

        await using var revised = await Session.StartAsync(fixture);
        var validation = await revised.Tool("validate_content", new { limit = 1 });
        Assert.False(validation.GetProperty("valid").GetBoolean());
        Assert.Equal(1, validation.GetProperty("findings").GetProperty("nextOffset").GetInt32());
        var checks = validation.GetProperty("checks");
        Assert.Equal("failed", checks.GetProperty("structure").GetString());
        Assert.Equal("failed", checks.GetProperty("duplicate").GetString());
        Assert.Equal("failed", checks.GetProperty("reference").GetString());
        var duplicates = (await revised.Tool("validate_content", new { check = "duplicate" })).GetProperty("findings").GetProperty("items");
        Assert.Contains(duplicates.EnumerateArray(), row => row.GetProperty("code").GetString() == "GOVDATA005" &&
            row.GetProperty("recordId").GetString() == "QAA-0600-001");
        var references = (await revised.Tool("validate_content", new { check = "reference" })).GetProperty("findings").GetProperty("items");
        Assert.Contains(references.EnumerateArray(), row => row.GetProperty("code").GetString() == "GOVDATA037" &&
            row.GetProperty("recordId").GetString() == "QAA-1400-003" && row.GetProperty("path").GetString()!.EndsWith("QAA-1400-003.json"));
        Assert.Equal(2, references.EnumerateArray().Count(row => row.GetProperty("field").GetString() == "incidentFiles"));
        await revised.StopAsync();
    }

    [Fact]
    public async Task RejectsLinkedAuthoredPathsAndResourcePaths()
    {
        var fixture = Fixture();
        var external = Directory.CreateDirectory(Path.Combine(_temp.FullName, "outside"));
        var sentinel = Path.Combine(external.FullName, "editorial-policy.md");
        File.WriteAllText(sentinel, "Outside content");
        var linkedCountry = Path.Combine(fixture, "countries", "linked-country");
        var resource = Path.Combine(fixture, "docs");
        File.Delete(Path.Combine(resource, "editorial-policy.md"));
        Directory.Delete(resource);
        await CreateDirectoryLink(linkedCountry, external.FullName);
        await CreateDirectoryLink(resource, external.FullName);
        try
        {
            await using var server = await Session.StartAsync(fixture);
            Assert.Equal("workspace_unavailable", (await server.Tool("list_countries", error: true)).GetProperty("code").GetString());
            Assert.Equal(-32602, (await server.Envelope("resources/read", new { uri = "worldgov://guide/editorial" }))
                .GetProperty("error").GetProperty("code").GetInt32());
            Assert.Equal(-32602, (await server.Envelope("resources/read", new { uri = "worldgov://schema/%2e%2e/editorial" }))
                .GetProperty("error").GetProperty("code").GetInt32());
            await server.StopAsync();
            Assert.Equal("Outside content", File.ReadAllText(sentinel));
        }
        finally
        {
            Directory.Delete(linkedCountry);
            Directory.Delete(resource);
        }
    }

    [Fact]
    public async Task CancelsColdReadAndBoundsConcurrentWorkspaceWork()
    {
        await using var server = await Session.StartAsync(Fixture("medium"));
        var prototype = new { name = "list_countries", arguments = new { limit = 1 } };
        await server.SendRaw(Session.Frame("tools/call", prototype, 101) + Session.Frame("tools/call", prototype, 102));
        var busy = await server.ReadAsync();
        var busyId = busy.GetProperty("id").GetInt32();
        Assert.Contains(busyId, new[] { 101, 102 });
        var responseData = busy.GetProperty("result").GetProperty("structuredContent");
        Assert.True(responseData.TryGetProperty("code", out var code), busy.GetRawText());
        Assert.Equal("workspace_busy", code.GetString());
        var activeId = busyId == 101 ? 102 : 101;
        await server.SendRaw(Session.Frame("notifications/cancelled", new { requestId = activeId, reason = "Test cancellation" }));

        for (var attempt = 0; attempt < 30; attempt++)
        {
            var response = await server.Request("tools/call", prototype);
            var data = response.GetProperty("structuredContent");
            if (data.TryGetProperty("items", out _))
            {
                Assert.Single(data.GetProperty("items").EnumerateArray());
                await server.StopAsync();
                return;
            }
            Assert.Equal("workspace_busy", data.GetProperty("code").GetString());
            await Task.Delay(20);
        }
        Assert.Fail("Cancelled work retained the workspace slot.");
    }

    [Fact]
    public async Task RejectsOversizedFrameAndMissingWorkspaceWithStderrOnly()
    {
        await using var missing = new Session(Path.Combine(_temp.FullName, "missing"));
        Assert.NotEqual(0, await missing.ExitCodeAsync());
        Assert.Null(await missing.Process.StandardOutput.ReadLineAsync());
        Assert.Contains("configured workspace", await missing.Diagnostics);

        var fixture = Fixture();
        await using var server = await Session.StartAsync(fixture);
        await server.SendRaw(new string(' ', 64 * 1024 + 1));
        await server.ExitCodeAsync();
        Assert.Null(await server.Process.StandardOutput.ReadLineAsync());
        Assert.Contains("64 KiB", await server.Diagnostics);

        await using var connection = await Session.StartAsync(fixture);
        await connection.SendRaw(new string('\n', 8193));
        await connection.ExitCodeAsync();
        Assert.Null(await connection.Process.StandardOutput.ReadLineAsync());
        Assert.Contains("8192 frames", await connection.Diagnostics);
    }

    [Fact]
    public async Task OversizedFullRecordOffersMetadataAndKeepsConnectionUsable()
    {
        var fixture = Fixture();
        var standard = Path.Combine(fixture, "countries", "synthetic-fixture-qaa", "standards", "GOV-FIXTURE-001.md");
        File.AppendAllText(standard, new string('a', 30 * 1024));
        await using var server = await Session.StartAsync(fixture);
        var result = await server.Tool("get_standard", new { country = "QAA", id = "GOV-FIXTURE-001" }, error: true);
        Assert.Equal("response_limit", result.GetProperty("code").GetString());
        var metadata = await server.Tool("get_standard", new { country = "QAA", id = "GOV-FIXTURE-001", detail = "metadata" });
        Assert.Equal("GOV-FIXTURE-001", metadata.GetProperty("id").GetString());
        Assert.False(metadata.TryGetProperty("content", out _));
        await server.StopAsync();
    }

    private string Fixture(string profile = "minimal")
    {
        var source = ContentCatalog.FindRepositoryRoot();
        var schemas = Directory.CreateDirectory(Path.Combine(_temp.FullName, "schemas"));
        foreach (var file in Directory.EnumerateFiles(Path.Combine(source, "schemas"), "*.json"))
            File.Copy(file, Path.Combine(schemas.FullName, Path.GetFileName(file)));
        var fixture = ContentFixture.Generate(_temp.FullName, profile, 4202);
        Directory.CreateDirectory(Path.Combine(fixture, "docs"));
        File.Copy(Path.Combine(source, "docs", "editorial-policy.md"), Path.Combine(fixture, "docs", "editorial-policy.md"));
        return fixture;
    }

    private static string? Id(JsonElement page) => page.GetProperty("items")[0].GetProperty("id").GetString();

    private static string[] Hashes(string root) => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
        .Order(StringComparer.Ordinal).Select(path => Path.GetRelativePath(root, path) + " " +
            Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))).ToArray();

    internal static async Task CreateDirectoryLink(string path, string target)
    {
        if (!OperatingSystem.IsWindows())
        {
            Directory.CreateSymbolicLink(path, target);
            return;
        }
        // Junctions exercise the Windows reparse-point boundary without a symlink privilege.
        using var process = Process.Start(new ProcessStartInfo("cmd.exe", $"/d /c mklink /J \"{path}\" \"{target}\"")
            { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true })!;
        await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));
        if (process.ExitCode == 0) return;

        // Some Windows test environments permit symbolic links but deny junctions.
        // Both must exercise the real reparse-point check in the MCP process.
        var junctionError = await process.StandardError.ReadToEndAsync();
        try
        {
            Directory.CreateSymbolicLink(path, target);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new IOException($"Could not create a directory link. Junction failed: {junctionError.Trim()}. Symbolic link failed: {error.Message}", error);
        }
        Assert.True(File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint));
        Assert.Equal(Path.GetFullPath(target), Directory.ResolveLinkTarget(path, returnFinalTarget: true)?.FullName,
            ignoreCase: true);
    }

    public void Dispose() => _temp.Delete(recursive: true);

    internal sealed class Session : IAsyncDisposable
    {
        private int _id;
        private static readonly TimeSpan Wait = TimeSpan.FromSeconds(15);
        public Process Process { get; }
        public Task<string> Diagnostics { get; }

        public Session(string root, string? staging = null, string? protectedRoot = null, string[]? profile = null)
        {
            var launch = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
            {
                UseShellExecute = false,
                RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8
            };
            foreach (var argument in new[] { Path.Combine(AppContext.BaseDirectory, "World.GOV.Mcp.dll"), "--root", root })
                launch.ArgumentList.Add(argument);
            foreach (var argument in profile ?? []) launch.ArgumentList.Add(argument);
            if (staging is not null)
            {
                launch.ArgumentList.Add("--draft-staging");
                launch.ArgumentList.Add(staging);
            }
            if (protectedRoot is not null)
            {
                launch.ArgumentList.Add("--protected-root");
                launch.ArgumentList.Add(protectedRoot);
            }
            Process = Process.Start(launch)!;
            Diagnostics = Process.StandardError.ReadToEndAsync();
        }

        public static async Task<Session> StartAsync(string root, string? staging = null, string[]? profile = null)
        {
            var session = new Session(root, staging, profile: profile);
            try
            {
                var result = await session.Request("initialize", new { protocolVersion = "2025-11-25",
                    capabilities = new { }, clientInfo = new { name = "test", version = "1" } });
                Assert.Equal("2025-11-25", result.GetProperty("protocolVersion").GetString());
                Assert.True(result.GetProperty("capabilities").TryGetProperty("resources", out _));
                await session.SendRaw(Frame("notifications/initialized"));
                return session;
            }
            catch
            {
                await session.DisposeAsync();
                throw;
            }
        }

        public static string Frame(string method, object? parameters = null, int? id = null) =>
            JsonSerializer.Serialize(new { jsonrpc = "2.0", method, id, @params = parameters }, Protocol) + "\n";

        public async Task SendRaw(string value)
        {
            await Process.StandardInput.WriteAsync(value).WaitAsync(Wait);
            await Process.StandardInput.FlushAsync().WaitAsync(Wait);
        }

        public async Task<JsonElement> ReadAsync()
        {
            var line = await Process.StandardOutput.ReadLineAsync().WaitAsync(Wait);
            Assert.True(line is not null, Process.HasExited ? await Diagnostics : "stdout closed");
            using var json = JsonDocument.Parse(line!);
            Assert.Equal("2.0", json.RootElement.GetProperty("jsonrpc").GetString());
            return json.RootElement.Clone();
        }

        public async Task<JsonElement> Envelope(string method, object? parameters = null)
        {
            var id = ++_id;
            await SendRaw(Frame(method, parameters, id));
            var response = await ReadAsync();
            Assert.Equal(id, response.GetProperty("id").GetInt32());
            return response;
        }

        public async Task<JsonElement> Request(string method, object? parameters = null)
        {
            var envelope = await Envelope(method, parameters);
            Assert.True(envelope.TryGetProperty("result", out var result), envelope.GetRawText());
            return result;
        }

        public async Task<JsonElement> Tool(string name, object? args = null, bool error = false, object? meta = null)
        {
            var result = await Request("tools/call", new { name, arguments = args ?? new { }, _meta = meta });
            Assert.Equal(error, result.TryGetProperty("isError", out var flag) && flag.GetBoolean());
            var data = result.GetProperty("structuredContent");
            using var text = JsonDocument.Parse(result.GetProperty("content")[0].GetProperty("text").GetString()!);
            Assert.True(JsonElement.DeepEquals(data, text.RootElement));
            return data;
        }

        public async Task<int> ExitCodeAsync()
        {
            await Process.WaitForExitAsync().WaitAsync(Wait);
            return Process.ExitCode;
        }

        public async Task StopAsync()
        {
            Process.StandardInput.Close();
            Assert.Equal(0, await ExitCodeAsync());
            Assert.Equal("", await Diagnostics);
            Assert.Null(await Process.StandardOutput.ReadLineAsync());
        }

        public async ValueTask DisposeAsync()
        {
            if (!Process.HasExited) Process.Kill(entireProcessTree: true);
            await Process.WaitForExitAsync().WaitAsync(Wait);
            Process.Dispose();
        }
    }
}
