using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using World.GOV.Core;

namespace World.GOV.Web.Services;

internal static class ResearchText
{
    internal static readonly Dictionary<string, string> Danish = JsonSerializer.Deserialize<Dictionary<string, string>>(
        typeof(ResearchText).Assembly.GetManifestResourceStream("research.da")!)!;
}

public sealed partial class PortalDataService
{
    public bool HasResearch => Advertises(ResearchPack.Dataset);

    public async Task<ResearchPack?> ResearchAsync(CancellationToken token)
    {
        if (!HasResearch) return null;
        var path = Versioned("data/" + ResearchPack.Dataset);
        return await _requests.ReadAsync<ResearchPack>(path, async cancellation =>
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.SetBrowserResponseStreamingEnabled(true);
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            deadline.CancelAfter(TimeSpan.FromSeconds(10));
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync(deadline.Token);
            var buffer = new byte[ResearchPack.Limit + 1];
            var count = await stream.ReadAtLeastAsync(buffer, buffer.Length, false, deadline.Token);
            return ResearchPack.ReadPreview(buffer.AsSpan(0, count));
        }, token);
    }
}
