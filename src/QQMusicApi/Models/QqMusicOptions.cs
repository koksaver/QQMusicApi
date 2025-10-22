namespace QQMusicApi.Models;

public class QqMusicOptions
{
    public string BaseUrl { get; set; } = "https://u.y.qq.com";
    public string LegacyBaseUrl { get; set; } = "https://c.y.qq.com";
    public int CacheExpirationMinutes { get; set; } = 10;
}
