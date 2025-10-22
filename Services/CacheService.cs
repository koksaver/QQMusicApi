using System.Collections.Concurrent;

namespace QQMusicApi.Services;

public class CacheService
{
    private readonly ConcurrentDictionary<string, CacheItem> _cache = new();
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(10);

    public T? Get<T>(string key)
    {
        if (_cache.TryGetValue(key, out var item))
        {
            if (item.ExpiresAt > DateTime.UtcNow)
            {
                return (T?)item.Value;
            }
            else
            {
                _cache.TryRemove(key, out _);
            }
        }
        return default;
    }

    public void Set<T>(string key, T value, TimeSpan? expiration = null)
    {
        expiration ??= _defaultExpiration;
        var item = new CacheItem
        {
            Value = value,
            ExpiresAt = DateTime.UtcNow.Add(expiration.Value)
        };
        _cache[key] = item;
    }

    public void Remove(string key)
    {
        _cache.TryRemove(key, out _);
    }

    public void Clear()
    {
        _cache.Clear();
    }

    private class CacheItem
    {
        public object? Value { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
