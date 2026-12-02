using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using World.GOV.Core;
using World.GOV.Web.Services;
using Xunit;

namespace World.GOV.Tests;

public sealed class PortalRequestTests
{
    private const string LandingPath = "/World.GOV/data/catalog/landing.json";

    [Fact]
    public async Task LandingCoalescesConcurrentReadsAndCachesSuccessAcrossNavigation()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var respond = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new PublicationHandler(async (_, token) =>
        {
            started.SetResult();
            return await respond.Task.WaitAsync(token);
        });
        using var http = Client(handler);
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        Assert.All(handler.Requests, uri => Assert.EndsWith("/manifest.json", uri.AbsolutePath));

        using var firstNavigation = new CancellationTokenSource();
        var first = portal.GetLandingAsync(firstNavigation.Token);
        await started.Task;
        var second = portal.GetLandingAsync(default);
        firstNavigation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => first);
        respond.SetResult(Landing(5));
        var summary = await second;

        await portal.PrepareNavigationAsync(default);
        Assert.Same(summary, await portal.GetLandingAsync(default));
        Assert.Single(handler.Requests, uri => uri.AbsolutePath == LandingPath);
    }

    [Fact]
    public async Task AbandonedNavigationCancelsRequestAndAllowsRetry()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var stopped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var attempts = 0;
        using var handler = new PublicationHandler(async (_, token) =>
        {
            if (Interlocked.Increment(ref attempts) > 1) return Landing(5);
            started.SetResult();
            try { await Task.Delay(Timeout.Infinite, token); }
            finally { stopped.SetResult(); }
            return Landing(0);
        });
        using var http = Client(handler);
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        using var navigation = new CancellationTokenSource();
        var read = portal.GetLandingAsync(navigation.Token);
        await started.Task;
        navigation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => read);
        await stopped.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(5, (await portal.GetLandingAsync(default)).IncidentCount);
        Assert.Equal(2, attempts);
    }

    [Fact]
    public async Task FailedAndMalformedAdvertisedDataAreRetriedWithoutLegacyFanOut()
    {
        var attempts = 0;
        using var handler = new PublicationHandler((_, _) => Task.FromResult(++attempts switch
        {
            1 => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            2 => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"recentIncidents\":[null]}") },
            _ => Landing(4)
        }));
        using var http = Client(handler);
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);

        await Assert.ThrowsAsync<HttpRequestException>(() => portal.GetLandingAsync(default));
        await Assert.ThrowsAsync<JsonException>(() => portal.GetLandingAsync(default));
        Assert.Equal(4, (await portal.GetLandingAsync(default)).IncidentCount);
        Assert.Equal(3, handler.Requests.Count(uri => uri.AbsolutePath == LandingPath));
        Assert.All(handler.Requests, uri => Assert.DoesNotContain("/incidents/", uri.AbsolutePath));
    }

    [Fact]
    public async Task NewContentIdentityInvalidatesCacheWithSameTimestamp()
    {
        using var handler = new PublicationHandler((uri, _) =>
            Task.FromResult(Landing(uri.Query == "?v=" + new string('a', 64) ? 4 : 7)));
        using var http = Client(handler);
        var portal = new PortalDataService(http);
        await portal.PrepareNavigationAsync(default);
        Assert.Equal(4, (await portal.GetLandingAsync(default)).IncidentCount);
        var previousLifetime = portal.PublicationLifetime;

        handler.PublicationId = new string('b', 64);
        await portal.PrepareNavigationAsync(default);
        Assert.True(previousLifetime.IsCancellationRequested);
        Assert.Equal(7, (await portal.GetLandingAsync(default)).IncidentCount);
        Assert.NotEqual(handler.Requests.First(uri => uri.AbsolutePath == LandingPath).Query,
            handler.Requests.Last(uri => uri.AbsolutePath == LandingPath).Query);
    }

    private static HttpClient Client(HttpMessageHandler handler) =>
        new(handler, disposeHandler: false) { BaseAddress = new Uri("https://worldgov.test/World.GOV/") };

    private static HttpResponseMessage Landing(int count) => new(HttpStatusCode.OK)
    { Content = JsonContent.Create(new PublishedLanding("Succeeded", count, 1, count, count, [])) };

    private sealed class PublicationHandler(Func<Uri, CancellationToken, Task<HttpResponseMessage>> readLanding) : HttpMessageHandler
    {
        public readonly ConcurrentQueue<Uri> Requests = new();
        public string PublicationId { get; set; } = new('a', 64);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri!;
            Requests.Enqueue(uri);
            if (uri.AbsolutePath == LandingPath) return readLanding(uri, cancellationToken);
            Assert.EndsWith("/manifest.json", uri.AbsolutePath);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new PublishManifest(1, DateTimeOffset.UnixEpoch, ["DK"], ["catalog/landing.json"])
                { PublicationId = PublicationId, IncidentLocales = ["da-DK"] })
            });
        }
    }
}
