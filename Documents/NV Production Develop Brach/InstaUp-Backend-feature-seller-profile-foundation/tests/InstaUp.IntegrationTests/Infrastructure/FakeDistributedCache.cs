using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;

namespace InstaUp.IntegrationTests.Infrastructure;

public sealed class FakeDistributedCache : IDistributedCache
{
    private sealed record CacheEntry(byte[] Value, DateTimeOffset? AbsoluteExpirationUtc);

    private readonly ConcurrentDictionary<string, CacheEntry> _store = new();
    private readonly TestTimeProvider _timeProvider;

    public FakeDistributedCache(TestTimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public bool TryGetAbsoluteExpirationUtc(string key, out DateTimeOffset? absoluteExpirationUtc)
    {
        if (!_store.TryGetValue(key, out var entry))
        {
            absoluteExpirationUtc = null;
            return false;
        }

        if (IsExpired(entry))
        {
            _store.TryRemove(key, out _);
            absoluteExpirationUtc = null;
            return false;
        }

        absoluteExpirationUtc = entry.AbsoluteExpirationUtc;
        return true;
    }

    public byte[]? Get(string key)
    {
        if (!_store.TryGetValue(key, out var entry)) return null;
        if (IsExpired(entry))
        {
            _store.TryRemove(key, out _);
            return null;
        }
        return entry.Value;
    }

    public Task<byte[]?> GetAsync(string key, CancellationToken token = default) => Task.FromResult(Get(key));

    public void Refresh(string key) { }

    public Task RefreshAsync(string key, CancellationToken token = default) => Task.CompletedTask;

    public void Remove(string key) => _store.TryRemove(key, out _);

    public Task RemoveAsync(string key, CancellationToken token = default)
    {
        Remove(key);
        return Task.CompletedTask;
    }

    public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
    {
        DateTimeOffset? abs = null;
        if (options.AbsoluteExpirationRelativeToNow.HasValue)
            abs = _timeProvider.GetUtcNow().Add(options.AbsoluteExpirationRelativeToNow.Value);
        else if (options.AbsoluteExpiration.HasValue)
            abs = options.AbsoluteExpiration.Value;

        _store[key] = new CacheEntry(value, abs);
    }

    public Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default)
    {
        Set(key, value, options);
        return Task.CompletedTask;
    }

    private bool IsExpired(CacheEntry entry)
        => entry.AbsoluteExpirationUtc.HasValue && entry.AbsoluteExpirationUtc.Value <= _timeProvider.GetUtcNow();
}

public static class DistributedCacheExtensionsForTests
{
    public static Task SetStringAsync(this IDistributedCache cache, string key, string value, DistributedCacheEntryOptions options)
        => cache.SetAsync(key, Encoding.UTF8.GetBytes(value), options);

    public static async Task<string?> GetStringAsync(this IDistributedCache cache, string key)
    {
        var bytes = await cache.GetAsync(key);
        return bytes == null ? null : Encoding.UTF8.GetString(bytes);
    }
}
