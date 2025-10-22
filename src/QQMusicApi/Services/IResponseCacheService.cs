namespace QQMusicApi.Services;

public interface IResponseCacheService
{
    Task<T> GetOrCreateAsync<T>(string cacheKey, Func<Task<T>> factory, TimeSpan? expiration = null);
}
