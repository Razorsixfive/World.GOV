using Microsoft.AspNetCore.Components;

namespace World.GOV.Web.Services;

public abstract class PublicationPage : ComponentBase, IDisposable
{
    [Inject] protected PortalDataService Data { get; set; } = null!;
    protected bool Loading { get; private set; }
    protected bool Failed { get; private set; }
    protected virtual string? RequestKey => null;
    private CancellationTokenSource? _request;
    private (string? Version, string? Key)? _loaded;
    private (string? Version, string? Key)? _loading;

    protected sealed override Task OnParametersSetAsync() => ReadAsync();
    protected Task RetryAsync() => ReadAsync();
    protected abstract Task LoadAsync(CancellationToken token);

    private async Task ReadAsync()
    {
        var target = (Data.PublicationVersion, RequestKey);
        if (Data.Manifest is null || _loaded == target || _loading == target) return;
        _request?.Cancel();
        using var request = CancellationTokenSource.CreateLinkedTokenSource(Data.PublicationLifetime);
        _request = request;
        _loading = target;
        _loaded = null;
        Loading = true;
        Failed = false;
        try
        {
            await LoadAsync(request.Token);
            if (!request.IsCancellationRequested) _loaded = target;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception exception) when (PortalDataService.IsReadFailure(exception))
        {
            if (!request.IsCancellationRequested) Failed = true;
        }
        finally
        {
            if (ReferenceEquals(_request, request))
            {
                _request = null;
                _loading = null;
                Loading = false;
            }
        }
    }

    public void Dispose() => _request?.Cancel();
}
