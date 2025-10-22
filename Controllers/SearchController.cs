using Microsoft.AspNetCore.Mvc;
using QQMusicApi.Models;
using QQMusicApi.Services;
using Newtonsoft.Json.Linq;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("search")]
public class SearchController : ControllerBase
{
    private readonly RequestService _requestService;
    private readonly CacheService _cacheService;
    private readonly GlobalCookieService _globalCookieService;

    public SearchController(
        RequestService requestService,
        CacheService cacheService,
        GlobalCookieService globalCookieService)
    {
        _requestService = requestService;
        _cacheService = cacheService;
        _globalCookieService = globalCookieService;
    }

    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Search(
        [FromQuery] string? key,
        [FromQuery] int pageNo = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] int t = 0,
        [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(key))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "关键词不能为空"
            });
        }

        // Check cache
        var cacheKey = $"search_{key}_{pageNo}_{pageSize}_{t}";
        var cachedData = _cacheService.Get<object>(cacheKey);
        if (cachedData != null)
        {
            return Ok(cachedData);
        }

        var url = "https://u.y.qq.com/cgi-bin/musicu.fcg";

        var typeMap = new Dictionary<int, string>
        {
            { 0, "song" },
            { 2, "album" },
            { 1, "singer" },
            { 3, "songlist" },
            { 4, "mv" },
            { 7, "lyric" }
        };

        if (!typeMap.ContainsKey(t))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "搜索类型错误，检查一下参数 t"
            });
        }

        var requestData = new
        {
            req_1 = new
            {
                method = "DoSearchForQQMusicDesktop",
                module = "music.search.SearchCgiService",
                param = new
                {
                    num_per_page = pageSize,
                    page_num = pageNo,
                    query = key,
                    search_type = t
                }
            }
        };

        try
        {
            var result = await _requestService.SendRequestAsync<JObject>(
                HttpContext,
                url,
                HttpMethod.Post,
                requestData,
                new Dictionary<string, string> { { "Referer", "https://y.qq.com" } }
            );

            if (raw == 1)
            {
                return Ok(result);
            }

            object listData = t == 0 
                ? FormatSongList(result?["req_1"]?["data"]?["body"]?[typeMap[t]]?["list"])
                : result?["req_1"]?["data"]?["body"]?[t == 7 ? typeMap[0] : typeMap[t]]?["list"];

            var response = new
            {
                result = 100,
                data = new
                {
                    list = listData,
                    pageNo,
                    pageSize,
                    total = result?["req_1"]?["data"]?["meta"]?["sum"]?.Value<int>() ?? 0,
                    key = result?["req_1"]?["data"]?["meta"]?["query"]?.ToString() ?? key,
                    t,
                    type = typeMap[t]
                }
            };

            _cacheService.Set(cacheKey, response);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return Ok(new ApiResponse
            {
                Result = 400,
                ErrMsg = ex.Message
            });
        }
    }

    [HttpGet("hot")]
    [HttpPost("hot")]
    public async Task<IActionResult> GetHotSearch([FromQuery] int raw = 0)
    {
        var result = await _requestService.SendRequestAsync<JObject>(
            HttpContext,
            "https://c.y.qq.com/splcloud/fcgi-bin/gethotkey.fcg"
        );

        if (raw == 1)
        {
            return Ok(result);
        }

        return Ok(new
        {
            result = 100,
            data = result?["data"]?["hotkey"]
        });
    }

    [HttpGet("quick")]
    [HttpPost("quick")]
    public async Task<IActionResult> QuickSearch([FromQuery] string? key, [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(key))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "key ?"
            });
        }

        var result = await _requestService.SendRequestAsync<JObject>(
            HttpContext,
            $"https://c.y.qq.com/splcloud/fcgi-bin/smartbox_new.fcg?key={key}&g_tk=5381"
        );

        if (raw == 1)
        {
            return Ok(result);
        }

        return Ok(new
        {
            result = 100,
            data = result?["data"]
        });
    }

    private static List<object>? FormatSongList(JToken? list)
    {
        if (list == null || list.Type != JTokenType.Array)
        {
            return new List<object>();
        }

        return list.Select(item => new
        {
            singer = item["singer"],
            name = item["title"]?.ToString(),
            songid = item["id"]?.Value<int>(),
            songmid = item["mid"]?.ToString(),
            songname = item["title"]?.ToString(),
            albumid = item["album"]?["id"]?.Value<int>(),
            albummid = item["album"]?["mid"]?.ToString(),
            albumname = item["album"]?["name"]?.ToString(),
            interval = item["interval"]?.Value<int>(),
            strMediaMid = item["file"]?["media_mid"]?.ToString(),
            size128 = item["file"]?["size_128mp3"]?.Value<long>(),
            size320 = item["file"]?["size_320mp3"]?.Value<long>(),
            sizeape = item["file"]?["size_ape"]?.Value<long>(),
            sizeflac = item["file"]?["size_flac"]?.Value<long>(),
            pay = item["pay"] ?? new JObject()
        }).ToList<object>();
    }
}
