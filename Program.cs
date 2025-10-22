using QQMusicApi.Models;
using QQMusicApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure port from config or environment
var config = builder.Configuration.GetSection("QQMusicApi").Get<QQMusicApiConfig>() ?? new QQMusicApiConfig();
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port) && int.TryParse(port, out var portNumber))
{
    config.Port = portNumber;
}

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(config.Port);
});

// Add services to the container
builder.Services.AddControllers()
    .AddNewtonsoftJson();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "QQ Music API",
        Version = "v2.0.0",
        Description = "QQ音乐API - ASP.NET Core版本"
    });
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Register custom services as singletons
builder.Services.AddSingleton<GlobalCookieService>();
builder.Services.AddSingleton<CacheService>();
builder.Services.AddScoped<RequestService>();

// Add HttpClient
builder.Services.AddHttpClient();

// Configure QQMusicApi settings
builder.Services.Configure<QQMusicApiConfig>(builder.Configuration.GetSection("QQMusicApi"));

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "QQ Music API v2.0.0");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors();

app.UseRouting();

app.MapControllers();

Console.WriteLine($"QQ Music API (ASP.NET Core) is listening on:");
Console.WriteLine($"  http://localhost:{config.Port}");
Console.WriteLine($"  http://127.0.0.1:{config.Port}");
Console.WriteLine($"配置QQ号/wxuin 为：{config.QQ}");
Console.WriteLine($"Swagger UI: http://localhost:{config.Port}/swagger");

app.Run();
