using Microsoft.AspNetCore.Mvc;
using QQMusicApi.Models;
using QQMusicApi.Services;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("user")]
public class UserController : ControllerBase
{
    private readonly GlobalCookieService _globalCookieService;

    public UserController(GlobalCookieService globalCookieService)
    {
        _globalCookieService = globalCookieService;
    }

    [HttpGet("cookie")]
    [HttpPost("cookie")]
    public IActionResult GetCookie()
    {
        var cookies = HttpContext.Request.Cookies.ToDictionary(c => c.Key, c => c.Value);
        return Ok(new
        {
            result = 100,
            data = cookies
        });
    }

    [HttpGet("getCookie")]
    [HttpPost("getCookie")]
    public IActionResult GetCookieById([FromQuery] string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "id ?"
            });
        }

        var cookieObj = _globalCookieService.GetCookieById(id) ?? new Dictionary<string, string>();

        foreach (var kvp in cookieObj.Where(kvp => kvp.Value.Length < 255))
        {
            HttpContext.Response.Cookies.Append(kvp.Key, kvp.Value, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(1)
            });
        }

        return Ok(new
        {
            result = 100,
            data = cookieObj,
            message = "设置 cookie 成功"
        });
    }

    [HttpPost("setCookie")]
    public IActionResult SetCookie([FromBody] SetCookieRequest request)
    {
        if (string.IsNullOrEmpty(request.Data))
        {
            return Ok(new ApiResponse
            {
                Result = 500,
                ErrMsg = "data ?"
            });
        }

        var userCookie = new Dictionary<string, string>();
        var cookiePairs = request.Data.Split("; ");

        foreach (var pair in cookiePairs)
        {
            var parts = pair.Split('=', 2);
            if (parts.Length == 2)
            {
                userCookie[parts[0]] = parts[1];
            }
        }

        // Handle login type
        if (userCookie.ContainsKey("login_type") && userCookie["login_type"] == "2")
        {
            if (userCookie.ContainsKey("wxuin"))
            {
                userCookie["uin"] = userCookie["wxuin"];
            }
        }

        if (userCookie.ContainsKey("uin"))
        {
            userCookie["uin"] = new string(userCookie["uin"].Where(char.IsDigit).ToArray());
        }

        // Store in global cookie service
        if (userCookie.ContainsKey("uin"))
        {
            var filteredCookie = new Dictionary<string, string>
            {
                ["uin"] = userCookie["uin"]
            };

            if (userCookie.ContainsKey("qm_keyst"))
            {
                filteredCookie["qm_keyst"] = userCookie["qm_keyst"];
            }

            if (userCookie.ContainsKey("qqmusic_key"))
            {
                filteredCookie["qqmusic_key"] = userCookie["qqmusic_key"];
            }

            _globalCookieService.SetCookieById(userCookie["uin"], filteredCookie);
        }

        // Set response cookies
        foreach (var kvp in userCookie)
        {
            HttpContext.Response.Cookies.Append(kvp.Key, kvp.Value, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(1)
            });
        }

        return Ok(new
        {
            result = 100,
            data = userCookie
        });
    }
}

public class SetCookieRequest
{
    public string Data { get; set; } = string.Empty;
}
