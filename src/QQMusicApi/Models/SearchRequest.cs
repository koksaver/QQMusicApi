using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace QQMusicApi.Models;

public class SearchRequest
{
    private const int MaxPageSize = 60;

    [JsonProperty("key")]
    public string Key { get; set; } = string.Empty;

    [Range(1, 100)]
    [JsonProperty("pageNo")]
    public int PageNo { get; set; } = 1;

    [Range(1, MaxPageSize)]
    [JsonProperty("pageSize")]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// 搜索类型: 0单曲 2歌单 7歌词 8专辑 9歌手 12MV
    /// </summary>
    [Range(0, 12)]
    [JsonProperty("t")]
    public int T { get; set; } = 0;

    [JsonProperty("raw")]
    public bool Raw { get; set; }
}
