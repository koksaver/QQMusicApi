using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace QQMusicApi.Models;

public class SearchResponse
{
    [JsonProperty("list")]
    public JToken? List { get; set; }

    [JsonProperty("pageNo")]
    public int PageNo { get; set; }

    [JsonProperty("pageSize")]
    public int PageSize { get; set; }

    [JsonProperty("total")]
    public int Total { get; set; }

    [JsonProperty("key")]
    public string Key { get; set; } = string.Empty;

    [JsonProperty("t")]
    public int T { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;
}
