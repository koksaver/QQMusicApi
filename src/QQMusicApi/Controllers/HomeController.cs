using Microsoft.AspNetCore.Mvc;

namespace QQMusicApi.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Index()
    {
        return Ok(new
        {
            message = "QQ Music API (ASP.NET Core) is running",
            version = "1.0.0",
            framework = "ASP.NET Core 8.0",
            documentation = "https://jsososo.github.io/QQMusicApi/#/",
            swagger = $"{Request.Scheme}://{Request.Host}/swagger"
        });
    }
}
