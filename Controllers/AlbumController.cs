using Microsoft.AspNetCore.Mvc;
using QQMusicApi.Models;
using QQMusicApi.Services;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("album")]
public class AlbumController : ControllerBase
{
    private readonly RequestService _requestService;

    public AlbumController(RequestService requestService)
    {
        _requestService = requestService;
    }

    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> GetAlbumInfo([FromQuery] string? albummid)
    {
        if (string.IsNullOrEmpty(albummid))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "albummid 不能为空"
            });
        }

        try
        {
            var uin = HttpContext.Request.Cookies["uin"] ?? "0";
            
            var data = new
            {
                _ = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                cv = 4747474,
                ct = 24,
                format = "json",
                inCharset = "utf-8",
                outCharset = "utf-8",
                notice = 0,
                platform = "yqq.json",
                needNewCode = 1,
                uin,
                g_tk_new_20200303 = 1758016319,
                g_tk = 1758016319,
                cmd = "get_album_buy_page",
                albummid,
                albumid = 0
            };

            var result = await _requestService.SendRequestAsync<JObject>(
                HttpContext,
                "https://c6.y.qq.com/v8/fcg-bin/musicmall.fcg",
                HttpMethod.Get,
                data
            );

            var albumInfo = result?["data"] as JObject;
            if (albumInfo != null)
            {
                // Transform album info
                albumInfo["ar"] = albumInfo["singerinfo"];
                albumInfo["name"] = albumInfo["album_name"];
                albumInfo["mid"] = albumInfo["album_mid"];
                albumInfo["id"] = albumInfo["album_id"];
                albumInfo["publishTime"] = albumInfo["publictime"];

                albumInfo.Remove("singerinfo");
                albumInfo.Remove("album_name");
                albumInfo.Remove("album_mid");
                albumInfo.Remove("album_id");
                albumInfo.Remove("publictime");
                albumInfo.Remove("recomalbum");
                albumInfo.Remove("sale_info");
                albumInfo.Remove("songlist");

                // Transform artist info
                if (albumInfo["ar"] is JArray artists)
                {
                    foreach (var artist in artists.OfType<JObject>())
                    {
                        if (artist["singermid"] != null)
                        {
                            artist["mid"] = artist["singermid"];
                            artist.Remove("singermid");
                        }
                        if (artist["singername"] != null)
                        {
                            artist["name"] = artist["singername"];
                            artist.Remove("singername");
                        }
                        if (artist["singerid"] != null)
                        {
                            artist["id"] = artist["singerid"];
                            artist.Remove("singerid");
                        }
                    }
                }
            }

            return Ok(new
            {
                result = 100,
                data = albumInfo
            });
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

    [HttpGet("songs")]
    [HttpPost("songs")]
    public async Task<IActionResult> GetAlbumSongs([FromQuery] string? albummid, [FromQuery] int raw = 0)
    {
        if (string.IsNullOrEmpty(albummid))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "albummid 不能为空"
            });
        }

        var requestData = new
        {
            comm = new
            {
                ct = 24,
                cv = 10000
            },
            albumSonglist = new
            {
                method = "GetAlbumSongList",
                param = new
                {
                    albumMid = albummid,
                    albumID = 0,
                    begin = 0,
                    num = 999,
                    order = 2
                },
                module = "music.musichallAlbum.AlbumSongList"
            }
        };

        var queryData = new
        {
            data = JsonConvert.SerializeObject(requestData)
        };

        var result = await _requestService.SendRequestAsync<JObject>(
            HttpContext,
            "https://u.y.qq.com/cgi-bin/musicu.fcg?g_tk=5381&format=json&inCharset=utf8&outCharset=utf-8",
            HttpMethod.Get,
            queryData
        );

        if (raw == 1)
        {
            return Ok(result);
        }

        var songList = result?["albumSonglist"]?["data"]?["songList"]?
            .Select(item => item["songInfo"]).ToList();

        return Ok(new
        {
            result = 100,
            data = new
            {
                list = songList,
                total = result?["albumSonglist"]?["data"]?["totalNum"]?.Value<int>() ?? 0,
                albummid = result?["albumSonglist"]?["data"]?["albumMid"]?.ToString()
            }
        });
    }
}
