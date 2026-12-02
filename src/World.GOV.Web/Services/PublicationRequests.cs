namespace World.GOV.Web.Services;

internal sealed class PublicationRequests
{
    private const int CacheCapacity = 32;
    private readonly Dictionary<(string Path, Type Type), Entry> _entries = [];
    private long _access;

    public async Task<T> ReadAsync<T>(string path, Func<CancellationToken, Task<T>> fetch, CancellationToken cancellationToken)
        where T : class
    {
        cancellationToken.ThrowIfCancellationRequested();
        var key = (path, typeof(T));
        Entry entry;
        lock (_entries)
        {
            if (!_entries.TryGetValue(key, out entry!))
            {
                entry = new Entry();
                entry.Value = FetchAsync(fetch, entry.Cancellation.Token);
                _entries.Add(key, entry);
            }
            entry.Waiters++;
            entry.Access = ++_access;
        }

        try { return (T)await entry.Value.WaitAsync(cancellationToken); }
        finally
        {
            var removed = false;
            lock (_entries)
            {
                if (--entry.Waiters == 0)
                {
                    if (!entry.Value.IsCompletedSuccessfully)
                    {
                        _entries.Remove(key);
                        removed = true;
                    }
                    TrimCache();
                }
            }
            if (removed)
            {
                if (!entry.Value.IsCompleted) entry.Cancellation.Cancel();
                _ = entry.Value.ContinueWith(task => _ = task.Exception, TaskContinuationOptions.OnlyOnFaulted);
                entry.Cancellation.Dispose();
            }
        }
    }

    private void TrimCache()
    {
        if (_entries.Count <= CacheCapacity) return;
        foreach (var item in _entries.Where(item => item.Value.Waiters == 0).OrderBy(item => item.Value.Access)
                     .Take(_entries.Count - CacheCapacity).ToArray())
        {
            _entries.Remove(item.Key);
            item.Value.Cancellation.Dispose();
        }
    }

    private static async Task<object> FetchAsync<T>(Func<CancellationToken, Task<T>> fetch, CancellationToken token)
        where T : class => await fetch(token);

    private sealed class Entry
    {
        public CancellationTokenSource Cancellation { get; } = new();
        public Task<object> Value { get; set; } = null!;
        public int Waiters { get; set; }
        public long Access { get; set; }
    }
}
