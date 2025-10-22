# Node.js to ASP.NET Core Migration Guide

This document describes the migration process from the original Node.js/Express implementation to ASP.NET Core Web API.

## Overview

The QQMusicApi project has been converted from a Node.js Express application to an ASP.NET Core Web API application. This migration maintains the same API endpoints and functionality while leveraging the performance, type safety, and ecosystem of .NET.

## Key Changes

### 1. Technology Stack

| Component           | Node.js Version        | ASP.NET Core Version      |
|---------------------|------------------------|---------------------------|
| Runtime             | Node.js                | .NET 8.0                  |
| Framework           | Express 4.x            | ASP.NET Core 8.0          |
| Language            | JavaScript             | C# 12                     |
| HTTP Client         | axios                  | HttpClient                |
| JSON Serialization  | Native JSON            | Newtonsoft.Json           |
| Caching             | Custom Cache Class     | IMemoryCache              |
| Logging             | morgan/console         | ILogger                   |
| Configuration       | Environment Variables  | appsettings.json          |

### 2. Project Structure

#### Node.js Structure
```
/
├── app.js                 # Application setup
├── bin/www               # Server startup
├── routes/               # Route handlers
├── util/                 # Utility functions
├── views/                # Jade templates
└── package.json          # Dependencies
```

#### ASP.NET Core Structure
```
/
├── src/QQMusicApi/
│   ├── Controllers/      # API Controllers
│   ├── Services/         # Business logic
│   ├── Models/           # Data models
│   ├── Program.cs        # Application entry point
│   ├── appsettings.json  # Configuration
│   └── QQMusicApi.csproj # Project file
└── QQMusicApi.sln        # Solution file
```

### 3. Routing

#### Node.js (Express)
```javascript
// routes/search.js
module.exports = {
  '/': async ({req, res, request}) => {
    // Handle search
  },
  '/hot': async ({req, res}) => {
    // Handle hot searches
  }
};
```

#### ASP.NET Core
```csharp
// Controllers/SearchController.cs
[ApiController]
[Route("[controller]")]
public class SearchController : ControllerBase
{
    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Search([FromQuery] SearchRequest request) 
    {
        // Handle search
    }

    [HttpGet("hot")]
    public async Task<IActionResult> GetHotKeys() 
    {
        // Handle hot searches
    }
}
```

### 4. Dependency Injection

#### Node.js
```javascript
// Manual dependency passing
const cache = new Cache();
const request = Request(req, res, {globalCookie});

router.get('/', (req, res) => func({req, res, request, cache}));
```

#### ASP.NET Core
```csharp
// Built-in DI container
public class SearchController : ControllerBase
{
    private readonly IQqMusicClient _client;
    private readonly IResponseCacheService _cache;

    public SearchController(IQqMusicClient client, IResponseCacheService cache)
    {
        _client = client;
        _cache = cache;
    }
}
```

### 5. HTTP Requests

#### Node.js (axios)
```javascript
const result = await request({
    url: 'https://u.y.qq.com/cgi-bin/musicu.fcg',
    method: 'POST',
    data: params,
    headers: {
        Referer: 'https://y.qq.com'
    }
});
```

#### ASP.NET Core (HttpClient)
```csharp
var content = new StringContent(
    JsonConvert.SerializeObject(requestData), 
    Encoding.UTF8, 
    "application/json");

_httpClient.DefaultRequestHeaders.Add("Referer", "https://y.qq.com");
var response = await _httpClient.PostAsync(url, content);
var json = await response.Content.ReadAsStringAsync();
```

### 6. Caching

#### Node.js
```javascript
const cacheKey = `search_${key}_${pageNo}`;
const cacheData = cache.get(cacheKey);
if (cacheData) {
    return res.send(cacheData);
}
// ... fetch data
cache.set(cacheKey, data);
```

#### ASP.NET Core
```csharp
var cacheKey = $"search_{key}_{pageNo}";
var result = await _cacheService.GetOrCreateAsync(
    cacheKey,
    async () => await _client.SearchAsync(request),
    TimeSpan.FromMinutes(10));
```

### 7. Error Handling

#### Node.js
```javascript
try {
    result = await request({url, data});
} catch (error) {
    return res.send({
        result: 400,
        error
    });
}
```

#### ASP.NET Core
```csharp
try
{
    var result = await _client.SearchAsync(request);
    return Ok(new ApiResponse<SearchResponse> 
    { 
        Result = 100, 
        Data = responseData 
    });
}
catch (Exception ex)
{
    _logger.LogError(ex, "Error searching for {Key}", key);
    return BadRequest(new ApiResponse 
    { 
        Result = 400, 
        ErrMsg = ex.Message 
    });
}
```

### 8. Configuration

#### Node.js
```javascript
// bin/config.js
module.exports = {
    useDataStatistics: process.env.USE_DATA_STATISTICS === 'true',
    port: process.env.PORT || 3000
};
```

#### ASP.NET Core
```json
// appsettings.json
{
  "QQMusicApi": {
    "BaseUrl": "https://u.y.qq.com",
    "CacheExpirationMinutes": 10
  }
}
```

```csharp
// Access in code
var config = builder.Configuration.GetSection("QQMusicApi");
```

## Migration Benefits

1. **Type Safety**: C# provides compile-time type checking, reducing runtime errors
2. **Performance**: ASP.NET Core is highly optimized and generally faster than Node.js
3. **Async/Await**: Native async/await support with better performance characteristics
4. **Dependency Injection**: Built-in DI container with lifetime management
5. **API Documentation**: Swagger/OpenAPI support out of the box
6. **Strong Ecosystem**: Access to the vast .NET ecosystem and NuGet packages
7. **Cross-Platform**: Runs on Windows, Linux, and macOS
8. **Memory Management**: Automatic garbage collection with better memory efficiency

## Migrated Features

The following features have been migrated from the Node.js version:

- ✅ Search API (single songs, albums, playlists, etc.)
- ✅ Hot search keywords
- ✅ Quick search suggestions
- ✅ Response caching
- ✅ Error handling and logging
- ✅ CORS support
- ✅ API documentation (Swagger)

## Features Not Yet Migrated

The following features from the Node.js version are not yet implemented:

- ❌ User authentication and cookie management
- ❌ Album details
- ❌ Song details and URL retrieval
- ❌ Singer information
- ❌ MV endpoints
- ❌ Playlist management
- ❌ Comment retrieval
- ❌ Lyrics
- ❌ Radio
- ❌ Recommendations
- ❌ Top charts
- ❌ Data statistics middleware
- ❌ Feedback endpoints

## Running Both Versions

You can run both versions simultaneously for comparison:

### Node.js Version (Port 3000)
```bash
git checkout master
npm install
npm start
```

### ASP.NET Core Version (Port 5000)
```bash
git checkout CSharp
cd src/QQMusicApi
dotnet run
```

## Testing Migration

To verify the migration was successful:

1. Start both applications
2. Compare API responses:

```bash
# Node.js version
curl "http://localhost:3000/search?key=周杰伦"

# ASP.NET Core version
curl "http://localhost:5000/search?key=周杰伦"
```

3. Verify response structure and data are identical

## Future Enhancements

Planned improvements for the ASP.NET Core version:

1. Implement remaining API endpoints
2. Add unit and integration tests using xUnit
3. Add rate limiting middleware
4. Implement health checks
5. Add Redis caching support
6. Implement structured logging with Serilog
7. Add API versioning
8. Implement authentication/authorization
9. Add metrics and monitoring

## Contributing

When adding new features, please follow these conventions:

1. **Controllers**: One controller per resource (e.g., SearchController, SongController)
2. **Services**: Extract business logic to services with interfaces
3. **Models**: Use strongly-typed models for requests and responses
4. **Naming**: Use PascalCase for public members, camelCase for parameters
5. **Async**: All I/O operations should be async
6. **Logging**: Use ILogger for all logging
7. **Error Handling**: Use try-catch and return appropriate HTTP status codes

## References

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [.NET API Guidelines](https://github.com/microsoft/api-guidelines/blob/vNext/Guidelines.md)
- [Original Node.js Repository](https://github.com/jsososo/QQMusicApi)
