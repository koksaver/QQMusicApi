using Microsoft.Extensions.Caching.Memory;

namespace QQMusicApi.Services;

public class ResponseCacheService : IResponseCacheService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<ResponseCacheService> _logger;

    public ResponseCacheService(IMemoryCache cache, ILogger<ResponseCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<T> GetOrCreateAsync<T>(string cacheKey, Func<Task<T>> factory, TimeSpan? expiration = null)
    {
        if (_cache.TryGetValue(cacheKey, out T cachedValue))
        {
            _logger.LogInformation("Cache hit for key: {CacheKey}", cacheKey);
            return cachedValue;
        }

        _logger.LogInformation("Cache miss for key: {CacheKey}", cacheKey);
        var value = await factory();

        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
        };

        _cache.Set(cacheKey, value, cacheEntryOptions);

        return value;
    }
}
