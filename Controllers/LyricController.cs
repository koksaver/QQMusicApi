using Microsoft.AspNetCore.Mvc;
using QQMusicApi.Models;
using QQMusicApi.Services;
using Newtonsoft.Json.Linq;
using System.Text;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("lyric")]
public class LyricController : ControllerBase
{
    private readonly RequestService _requestService;

    public LyricController(RequestService requestService)
    {
        _requestService = requestService;
    }

    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> GetLyric([FromQuery] string? songmid, [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(songmid))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "songmid 不能为空"
            });
        }

        var data = new
        {
            songmid,
            pcachetime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            g_tk = 5381,
            loginUin = 0,
            hostUin = 0,
            inCharset = "utf8",
            outCharset = "utf-8",
            notice = 0,
            platform = "yqq",
            needNewCode = 0
        };

        var result = await _requestService.SendRequestAsync<JObject>(
            HttpContext,
            "http://c.y.qq.com/lyric/fcgi-bin/fcg_query_lyric_new.fcg",
            HttpMethod.Get,
            data,
            new Dictionary<string, string> { { "Referer", "https://y.qq.com" } }
        );

        if (result != null)
        {
            // Decode Base64 lyrics
            if (result["lyric"] != null)
            {
                var lyricBase64 = result["lyric"]?.ToString() ?? "";
                result["lyric"] = DecodeBase64(lyricBase64);
            }

            if (result["trans"] != null)
            {
                var transBase64 = result["trans"]?.ToString() ?? "";
                result["trans"] = DecodeBase64(transBase64);
            }
        }

        if (raw == 1)
        {
            return Ok(result);
        }

        return Ok(new
        {
            result = 100,
            data = result
        });
    }

    private static string DecodeBase64(string base64String)
    {
        if (string.IsNullOrEmpty(base64String))
            return string.Empty;

        try
        {
            var bytes = Convert.FromBase64String(base64String);
            return Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return base64String;
        }
    }
}
