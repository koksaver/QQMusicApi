using Microsoft.AspNetCore.Mvc;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Index()
    {
        return Ok(new
        {
            message = "QQ Music API - ASP.NET Core Web API",
            version = "2.0.0",
            documentation = "https://jsososo.github.io/QQMusicApi/#/",
            endpoints = new[]
            {
                "/search",
                "/search/hot",
                "/search/quick",
                "/song",
                "/song/url",
                "/song/similar",
                "/song/playlist",
                "/song/mv",
                "/album",
                "/album/songs",
                "/lyric",
                "/user/cookie",
                "/user/getCookie",
                "/user/setCookie"
            }
        });
    }
}
