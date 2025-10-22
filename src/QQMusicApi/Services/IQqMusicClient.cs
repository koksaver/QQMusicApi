using Newtonsoft.Json.Linq;
using QQMusicApi.Models;

namespace QQMusicApi.Services;

public interface IQqMusicClient
{
    Task<JObject> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default);
    Task<JObject> GetHotKeysAsync(CancellationToken cancellationToken = default);
    Task<JObject> GetQuickSearchAsync(string key, CancellationToken cancellationToken = default);
}
