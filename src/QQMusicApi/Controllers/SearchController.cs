using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using QQMusicApi.Models;
using QQMusicApi.Services;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("[controller]")]
public class SearchController : ControllerBase
{
    private readonly IQqMusicClient _qqMusicClient;
    private readonly IResponseCacheService _cacheService;
    private readonly ILogger<SearchController> _logger;
    private readonly QqMusicOptions _options;

    public SearchController(
        IQqMusicClient qqMusicClient,
        IResponseCacheService cacheService,
        ILogger<SearchController> logger,
        IOptions<QqMusicOptions> options)
    {
        _qqMusicClient = qqMusicClient;
        _cacheService = cacheService;
        _logger = logger;
        _options = options.Value;
    }

    [HttpGet]
    public Task<IActionResult> Search([FromQuery] SearchRequest request, CancellationToken cancellationToken)
    {
        return ExecuteSearchAsync(request, cancellationToken);
    }

    [HttpPost]
    public Task<IActionResult> SearchPost([FromBody] SearchRequest request, CancellationToken cancellationToken)
    {
        return ExecuteSearchAsync(request, cancellationToken);
    }

    private async Task<IActionResult> ExecuteSearchAsync(SearchRequest request, CancellationToken cancellationToken)
    {
        if (Request.Query.TryGetValue("raw", out var rawValues))
        {
            var rawValue = rawValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(rawValue))
            {
                if (int.TryParse(rawValue, out var rawInt))
                {
                    request.Raw = rawInt != 0;
                }
                else if (bool.TryParse(rawValue, out var rawBool))
                {
                    request.Raw = rawBool;
                }
            }
        }

        if (Request.HasFormContentType)
        {
            var form = await Request.ReadFormAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(request.Key) && form.TryGetValue("key", out var formKey))
            {
                request.Key = formKey.FirstOrDefault() ?? string.Empty;
            }

            if (form.TryGetValue("pageNo", out var formPageNo) && int.TryParse(formPageNo.FirstOrDefault(), out var pageNo))
            {
                request.PageNo = pageNo;
            }

            if (form.TryGetValue("pageSize", out var formPageSize) && int.TryParse(formPageSize.FirstOrDefault(), out var pageSize))
            {
                request.PageSize = pageSize;
            }

            if (form.TryGetValue("t", out var formT) && int.TryParse(formT.FirstOrDefault(), out var t))
            {
                request.T = t;
            }

            if (form.TryGetValue("raw", out var formRaw))
            {
                var rawValue = formRaw.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(rawValue))
                {
                    if (int.TryParse(rawValue, out var rawInt))
                    {
                        request.Raw = rawInt != 0;
                    }
                    else if (bool.TryParse(rawValue, out var rawBool))
                    {
                        request.Raw = rawBool;
                    }
                }
            }
        }

        if (string.IsNullOrWhiteSpace(request.Key))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "关键词不能为空"
            });
        }

        var cacheKey = $"search_{request.Key}_{request.PageNo}_{request.PageSize}_{request.T}";
        var cacheDuration = TimeSpan.FromMinutes(_options.CacheExpirationMinutes > 0
            ? _options.CacheExpirationMinutes
            : 10);

        try
        {
            var result = await _cacheService.GetOrCreateAsync(
                cacheKey,
                async () => await _qqMusicClient.SearchAsync(request, cancellationToken),
                cacheDuration);

            if (request.Raw)
            {
                return Ok(result);
            }

            var typeMap = new Dictionary<int, string>
            {
                { 0, "song" },
                { 2, "album" },
                { 1, "singer" },
                { 3, "songlist" },
                { 4, "mv" },
                { 7, "lyric" }
            };

            if (!typeMap.ContainsKey(request.T))
            {
                return Ok(new ApiResponse
                {
                    Result = 500,
                    ErrMsg = "搜索类型错误，检查一下参数 t"
                });
            }

            var responseData = new SearchResponse
            {
                List = FormatSearchList(result, request.T, typeMap[request.T]),
                PageNo = request.PageNo,
                PageSize = request.PageSize,
                Total = result["req_1"]?["data"]?["meta"]?["sum"]?.Value<int>() ?? 0,
                Key = result["req_1"]?["data"]?["meta"]?["query"]?.ToString() ?? request.Key,
                T = request.T,
                Type = typeMap[request.T]
            };

            return Ok(new ApiResponse<SearchResponse>
            {
                Result = 100,
                Data = responseData
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching for {Key}", request.Key);
            return Ok(new ApiResponse
            {
                Result = 400,
                ErrMsg = ex.Message
            });
        }
    }

    [HttpGet("hot")]
    public async Task<IActionResult> GetHotKeys([FromQuery] bool raw, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _qqMusicClient.GetHotKeysAsync(cancellationToken);

            if (raw)
            {
                return Ok(result);
            }

            return Ok(new ApiResponse<JToken>
            {
                Result = 100,
                Data = result["data"]?["hotkey"]
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting hot keys");
            return Ok(new ApiResponse
            {
                Result = 400,
                ErrMsg = ex.Message
            });
        }
    }

    [HttpGet("quick")]
    public async Task<IActionResult> QuickSearch([FromQuery] string key, [FromQuery] bool raw, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "key ?"
            });
        }

        try
        {
            var result = await _qqMusicClient.GetQuickSearchAsync(key, cancellationToken);

            if (raw)
            {
                return Ok(result);
            }

            return Ok(new ApiResponse<JToken>
            {
                Result = 100,
                Data = result["data"]
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in quick search for {Key}", key);
            return Ok(new ApiResponse
            {
                Result = 400,
                ErrMsg = ex.Message
            });
        }
    }

    private JToken? FormatSearchList(JObject result, int searchType, string typeKey)
    {
        if (searchType != 0)
        {
            var key = searchType == 7 ? "song" : typeKey;
            return result["req_1"]?["data"]?["body"]?[key]?["list"];
        }

        var songList = result["req_1"]?["data"]?["body"]?["song"]?["list"] as JArray;
        if (songList == null || !songList.Any())
        {
            return new JArray();
        }

        var formattedList = new JArray();
        foreach (var item in songList)
        {
            var formattedItem = new JObject
            {
                ["singer"] = item["singer"],
                ["name"] = item["title"],
                ["songid"] = item["id"],
                ["songmid"] = item["mid"],
                ["songname"] = item["title"],
                ["albumid"] = item["album"]?["id"],
                ["albummid"] = item["album"]?["mid"],
                ["albumname"] = item["album"]?["name"],
                ["interval"] = item["interval"],
                ["strMediaMid"] = item["file"]?["media_mid"],
                ["size128"] = item["file"]?["size_128mp3"],
                ["size320"] = item["file"]?["size_320mp3"],
                ["sizeape"] = item["file"]?["size_ape"],
                ["sizeflac"] = item["file"]?["size_flac"],
                ["pay"] = item["pay"] ?? new JObject()
            };
            formattedList.Add(formattedItem);
        }

        return formattedList;
    }
}
