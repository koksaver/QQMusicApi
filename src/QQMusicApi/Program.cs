using System.Net.Http.Headers;
using QQMusicApi.Models;
using QQMusicApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddNewtonsoftJson();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.Configure<QqMusicOptions>(builder.Configuration.GetSection("QQMusicApi"));

builder.Services.AddHttpClient<IQqMusicClient, QqMusicClient>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("QQMusicApi/1.0 (+https://github.com/jsososo/QQMusicApi)");
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IResponseCacheService, ResponseCacheService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();
app.Run();
