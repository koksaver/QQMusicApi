using Microsoft.AspNetCore.Mvc;
using QQMusicApi.Models;
using QQMusicApi.Services;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("song")]
public class SongController : ControllerBase
{
    private readonly RequestService _requestService;
    private readonly CacheService _cacheService;
    private readonly GlobalCookieService _globalCookieService;

    public SongController(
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
    public async Task<IActionResult> GetSongDetail([FromQuery] string? songmid, [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(songmid))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "songmid 不能为空"
            });
        }

        var url = "http://u.y.qq.com/cgi-bin/musicu.fcg";
        var data = new
        {
            data = JsonConvert.SerializeObject(new
            {
                songinfo = new
                {
                    method = "get_song_detail_yqq",
                    module = "music.pf_song_detail_svr",
                    param = new
                    {
                        song_mid = songmid
                    }
                }
            })
        };

        var result = await _requestService.SendRequestAsync<JObject>(HttpContext, url, HttpMethod.Get, data);

        if (raw == 1)
        {
            return Ok(result);
        }

        return Ok(new
        {
            result = 100,
            data = result?["songinfo"]?["data"]
        });
    }

    [HttpGet("url")]
    [HttpPost("url")]
    public async Task<IActionResult> GetSongUrl(
        [FromQuery] string? id,
        [FromQuery] string type = "128",
        [FromQuery] string? mediaId = null,
        [FromQuery] int isRedirect = 0)
    {
        mediaId ??= id;

        var typeMap = new Dictionary<string, (string s, string e)>
        {
            { "m4a", ("C400", ".m4a") },
            { "128", ("M500", ".mp3") },
            { "320", ("M800", ".mp3") },
            { "ape", ("A000", ".ape") },
            { "flac", ("F000", ".flac") }
        };

        if (!typeMap.ContainsKey(type))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "type 传错了，看看文档去"
            });
        }

        if (string.IsNullOrEmpty(id))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "id ?"
            });
        }

        var typeObj = typeMap[type];
        var file = $"{typeObj.s}{id}{mediaId}{typeObj.e}";
        var guid = new Random().Next(10000000).ToString();

        var cacheKey = $"song_url_{file}";
        var cacheData = _cacheService.Get<object>(cacheKey);
        if (cacheData != null)
        {
            return Ok(cacheData);
        }

        var userCookie = _globalCookieService.GetUserCookie();
        var uin = userCookie.ContainsKey("uin") ? userCookie["uin"] : "0";
        var qqmusicKey = userCookie.ContainsKey("qqmusic_key") ? userCookie["qqmusic_key"] : "";

        var ownCookie = HttpContext.Request.Query["ownCookie"].FirstOrDefault() == "1";
        if (ownCookie && HttpContext.Request.Cookies.ContainsKey("uin"))
        {
            uin = HttpContext.Request.Cookies["uin"] ?? uin;
        }

        string purl = "";
        string domain = "";
        int count = 0;

        while (string.IsNullOrEmpty(purl) && count < 10)
        {
            count++;

            var requestData = new
            {
                req_0 = new
                {
                    module = "vkey.GetVkeyServer",
                    method = "CgiGetVkey",
                    param = new
                    {
                        filename = new[] { file },
                        guid = guid,
                        songmid = new[] { id },
                        songtype = new[] { 0 },
                        uin = uin,
                        loginflag = 1,
                        platform = "20"
                    }
                },
                comm = new
                {
                    uin = uin,
                    format = "json",
                    ct = 19,
                    cv = 0,
                    authst = qqmusicKey
                }
            };

            var queryData = new
            {
                data = JsonConvert.SerializeObject(requestData),
                format = "json",
                inCharset = "utf8",
                outCharset = "utf-8",
                platform = "yqq.json",
                needNewCode = 0,
                g_tk = 5381,
                loginUin = uin,
                hostUin = 0
            };

            try
            {
                var result = await _requestService.SendRequestAsync<JObject>(
                    HttpContext,
                    "https://u.y.qq.com/cgi-bin/musicu.fcg",
                    HttpMethod.Get,
                    queryData
                );

                if (result?["req_0"]?["data"] == null)
                {
                    return Ok(new ApiResponse
                    {
                        Result = 400,
                        ErrMsg = "获取链接出错，建议检查是否携带 cookie "
                    });
                }

                if (result["req_0"]?["data"]?["midurlinfo"] != null)
                {
                    purl = result["req_0"]["data"]["midurlinfo"][0]?["purl"]?.ToString() ?? "";
                }

                if (string.IsNullOrEmpty(domain) && result["req_0"]?["data"]?["sip"] != null)
                {
                    var sips = result["req_0"]["data"]["sip"] as JArray;
                    domain = sips?.FirstOrDefault(s => !s.ToString().StartsWith("http://ws"))?.ToString() 
                             ?? sips?[0]?.ToString() ?? "";
                }
            }
            catch
            {
                continue;
            }
        }

        if (string.IsNullOrEmpty(purl))
        {
            return Ok(new ApiResponse
            {
                Result = 400,
                ErrMsg = "获取播放链接出错"
            });
        }

        if (isRedirect == 1)
        {
            return Redirect($"{domain}{purl}");
        }

        var responseData = new
        {
            data = $"{domain}{purl}",
            result = 100
        };

        _cacheService.Set(cacheKey, responseData);
        return Ok(responseData);
    }

    [HttpGet("similar")]
    [HttpPost("similar")]
    public async Task<IActionResult> GetSimilarSongs([FromQuery] string? id, [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(id))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "id ?"
            });
        }

        var requestData = new
        {
            comm = new
            {
                g_tk = 5381,
                format = "json",
                inCharset = "utf-8",
                outCharset = "utf-8",
                notice = 0,
                platform = "h5",
                needNewCode = 1
            },
            simsongs = new
            {
                module = "rcmusic.similarSongRadioServer",
                method = "get_simsongs",
                param = new
                {
                    songid = int.Parse(id)
                }
            }
        };

        var result = await _requestService.SendRequestAsync<JObject>(
            HttpContext,
            "http://u.y.qq.com/cgi-bin/musicu.fcg",
            HttpMethod.Post,
            requestData,
            new Dictionary<string, string> { { "Content-Type", "multipart/form-data" } },
            new RequestOptions { DataType = "raw" }
        );

        if (raw == 1)
        {
            return Ok(result);
        }

        return Ok(new
        {
            result = 100,
            data = result?["simsongs"]?["data"]?["songInfoList"]
        });
    }

    [HttpGet("playlist")]
    [HttpPost("playlist")]
    public async Task<IActionResult> GetRelatedPlaylist([FromQuery] string? id, [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(id))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "id ?"
            });
        }

        var requestData = new
        {
            comm = new
            {
                g_tk = 5381,
                format = "json",
                inCharset = "utf-8",
                outCharset = "utf-8",
                notice = 0,
                platform = "h5",
                needNewCode = 1
            },
            gedan = new
            {
                module = "music.mb_gedan_recommend_svr",
                method = "get_related_gedan",
                param = new
                {
                    sin = 0,
                    last_id = 0,
                    song_type = 1,
                    song_id = int.Parse(id)
                }
            }
        };

        var result = await _requestService.SendRequestAsync<JObject>(
            HttpContext,
            "http://u.y.qq.com/cgi-bin/musicu.fcg",
            HttpMethod.Post,
            requestData,
            new Dictionary<string, string> { { "Content-Type", "multipart/form-data" } },
            new RequestOptions { DataType = "raw" }
        );

        if (raw == 1)
        {
            return Ok(result);
        }

        return Ok(new
        {
            result = 100,
            data = result?["gedan"]?["data"]?["vec_gedan"]
        });
    }

    [HttpGet("mv")]
    [HttpPost("mv")]
    public async Task<IActionResult> GetRelatedMV([FromQuery] string? id, [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(id))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "id ?"
            });
        }

        var requestData = new
        {
            comm = new
            {
                g_tk = 5381,
                format = "json",
                inCharset = "utf-8",
                outCharset = "utf-8",
                notice = 0,
                platform = "h5",
                needNewCode = 1
            },
            video = new
            {
                module = "MvService.MvInfoProServer",
                method = "GetSongRelatedMv",
                param = new
                {
                    songid = id,
                    songtype = 1,
                    lastmvid = 0,
                    num = 10
                }
            }
        };

        var result = await _requestService.SendRequestAsync<JObject>(
            HttpContext,
            "http://u.y.qq.com/cgi-bin/musicu.fcg",
            HttpMethod.Post,
            requestData,
            new Dictionary<string, string> { { "Content-Type", "multipart/form-data" } },
            new RequestOptions { DataType = "raw" }
        );

        if (raw == 1)
        {
            return Ok(result);
        }

        return Ok(new
        {
            result = 100,
            data = result?["video"]?["data"]?["list"]
        });
    }
}
