using System.Text.Json;
using World.GOV.Tooling;
using World.GOV.Web.Services;

namespace World.GOV.Cli;

internal static class SubmissionCommand
{
    internal static async Task<int> RunAsync(string root, string[] args)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        try
        {
            if (!Console.IsInputRedirected || args.Length < 3 || args[1] is not ("inspect" or "replay") ||
                args.Any(a => a.StartsWith("--", StringComparison.Ordinal))) throw new ArgumentException();
            var replay = args[1] == "replay";
            var options = args[(replay ? 4 : 3)..];
            ContentProfiles.Selection? selection = options switch
            {
                [] => null,
                [var profile, var plan, var pin] => new(profile, plan, pin, null, null),
                [var profile, var plan, var pin, var source, var descriptor] => new(profile, plan, pin, source, descriptor),
                _ => throw new ArgumentException()
            };
            var bytes = new byte[StudioDraft.Limit + 1];
            using var input = Console.OpenStandardInput();
            var count = await input.ReadAtLeastAsync(bytes, bytes.Length, false, timeout.Token);
            if (count == bytes.Length) throw new InvalidDataException();
            var catalog = new DraftCatalog(root, timeout.Token, selection);
            var result = catalog.InspectSubmission(args[2], bytes.AsSpan(0, count), replay ? args[3] : null, timeout.Token);
            Console.WriteLine(JsonSerializer.Serialize(new { review = result, releaseAuthorized = false }, JsonSerializerOptions.Web));
            return 0;
        }
        catch (Exception e) when (e is ArgumentException or IOException or InvalidOperationException or
            InvalidDataException or UnauthorizedAccessException or JsonException or OperationCanceledException or
            CatalogReadException or KeyNotFoundException or FormatException or NotSupportedException)
        {
            Console.Error.WriteLine("Submission stopped. Check input limits, publication, selection, overlay and private journal.");
            return 1;
        }
    }
}
