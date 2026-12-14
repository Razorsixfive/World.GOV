using System.Reflection;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using World.GOV.Core;

namespace World.GOV.Web.Services;

public sealed partial class PortalDataService
{
    public async Task<CommunityBoard?> CommunityAsync(CancellationToken token)
    {
        var pin = typeof(PortalDataService).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .SingleOrDefault(a => a.Key == "CommunityDigest")?.Value;
        if (pin is not { Length: 64 } || !pin.All(char.IsAsciiHexDigitLower) ||
            Manifest?.PublicationId is not string publication) return null;

        using var request = new HttpRequestMessage(HttpMethod.Get, "community-v1.json");
        request.SetBrowserRequestCache(BrowserRequestCache.NoStore);
        request.SetBrowserResponseStreamingEnabled(true);
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromSeconds(10));
        using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(deadline.Token);
        var bytes = new byte[CommunityBoard.Limit + 1];
        var length = await stream.ReadAtLeastAsync(bytes, bytes.Length, false, deadline.Token);
        return CommunityBoard.Read(bytes.AsSpan(0, length), pin, publication, DateTimeOffset.UtcNow);
    }
}
