using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public bool HasResearch => Advertises(ResearchPack.Dataset) || Advertises(ResearchInventory.DatasetName);

    public async Task<ResearchPack?> ResearchAsync(CancellationToken token) =>
        (await StudiesAsync(token)).Select(s => s.Council).FirstOrDefault(c => c != null);

    public async Task<ResearchStudy[]> StudiesAsync(CancellationToken token)
    {
        if (!HasResearch) return [];
        var identity = Manifest?.Research;
        var collection = identity?.Discovery != null;
        var path = Versioned("data/" + (collection ? ResearchInventory.DatasetName : ResearchPack.Dataset));
        return await _requests.ReadAsync<ResearchStudy[]>(path, async cancellation =>
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.SetBrowserResponseStreamingEnabled(true);
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            deadline.CancelAfter(TimeSpan.FromSeconds(10));
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync(deadline.Token);
            var buffer = new byte[(collection ? ResearchInventory.Maximum : ResearchPack.Limit) + 1];
            var count = await stream.ReadAtLeastAsync(buffer, buffer.Length, false, deadline.Token);
            if (collection) return ResearchInventory.Read(buffer[..count], identity!);
            var council = ResearchPack.ReadPreview(buffer.AsSpan(0, count));
            return [new ResearchStudy(null, council, null)];
        }, token);
    }
}
