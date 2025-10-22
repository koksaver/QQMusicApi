using System.Text;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using QQMusicApi.Models;

namespace QQMusicApi.Services;

public class QqMusicClient : IQqMusicClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<QqMusicClient> _logger;
    private readonly QqMusicOptions _options;

    public QqMusicClient(HttpClient httpClient, ILogger<QqMusicClient> logger, IOptions<QqMusicOptions> options)
    {
        _httpClient = httpClient;
        _logger = logger;
        _options = options.Value;
    }

    public async Task<JObject> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        var baseUrl = string.IsNullOrWhiteSpace(_options.BaseUrl)
            ? "https://u.y.qq.com"
            : _options.BaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/cgi-bin/musicu.fcg";

        var requestData = new
        {
            req_1 = new
            {
                method = "DoSearchForQQMusicDesktop",
                module = "music.search.SearchCgiService",
                param = new
                {
                    num_per_page = request.PageSize,
                    page_num = request.PageNo,
                    query = request.Key,
                    search_type = request.T
                }
            }
        };

        var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = content
        };
        httpRequest.Headers.Referrer = new Uri("https://y.qq.com");

        var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JObject.Parse(json);
    }

    public async Task<JObject> GetHotKeysAsync(CancellationToken cancellationToken = default)
    {
        var baseUrl = string.IsNullOrWhiteSpace(_options.LegacyBaseUrl)
            ? "https://c.y.qq.com"
            : _options.LegacyBaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/splcloud/fcgi-bin/gethotkey.fcg";

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JObject.Parse(json);
    }

    public async Task<JObject> GetQuickSearchAsync(string key, CancellationToken cancellationToken = default)
    {
        var baseUrl = string.IsNullOrWhiteSpace(_options.LegacyBaseUrl)
            ? "https://c.y.qq.com"
            : _options.LegacyBaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/splcloud/fcgi-bin/smartbox_new.fcg?key={Uri.EscapeDataString(key)}&g_tk=5381";

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JObject.Parse(json);
    }
}
