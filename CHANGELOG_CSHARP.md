# Changelog - ASP.NET Core Migration

All notable changes in the ASP.NET Core migration of QQMusicApi.

## [1.0.0] - 2024 - Initial ASP.NET Core Migration

### Added

#### Core Infrastructure
- ASP.NET Core 8.0 Web API project structure
- Dependency injection configuration
- CORS support for cross-origin requests
- Swagger/OpenAPI documentation
- Structured logging with ILogger
- Configuration management via appsettings.json
- Memory caching with IMemoryCache

#### Controllers
- `HomeController` - Root endpoint returning API status
- `SearchController` - Search-related endpoints
  - GET/POST `/search` - Search for music (songs, albums, playlists, etc.)
  - GET `/search/hot` - Get hot search keywords
  - GET `/search/quick` - Quick search suggestions

#### Models
- `ApiResponse<T>` - Generic API response wrapper
- `SearchRequest` - Search request parameters with validation
- `SearchResponse` - Search response structure
- `QqMusicOptions` - Configuration options for QQ Music API

#### Services
- `IQqMusicClient` / `QqMusicClient` - HTTP client for QQ Music API
- `IResponseCacheService` / `ResponseCacheService` - Response caching service

#### Configuration
- `appsettings.json` - Production configuration
- `appsettings.Development.json` - Development configuration
- `launchSettings.json` - Launch profiles for development

#### Docker Support
- `Dockerfile` - Multi-stage Docker build for ASP.NET Core
- Docker build and run scripts

#### Documentation
- `README.md` - Updated main README with C# information
- `README_CSHARP.md` - Detailed C# specific documentation
- `MIGRATION_GUIDE.md` - Comprehensive migration guide from Node.js
- `GETTING_STARTED_CSHARP.md` - Step-by-step getting started guide
- `CSHARP_CONVERSION_SUMMARY.md` - Technical conversion summary
- `CHANGELOG_CSHARP.md` - This file

#### Development Tools
- `.vscode/launch.json` - VSCode debugging configuration
- `QQMusicApi.sln` - Visual Studio solution file
- `.gitignore` - Updated for .NET projects

### Changed

#### From Node.js to ASP.NET Core
- **Framework**: Express.js → ASP.NET Core 8.0
- **Language**: JavaScript → C# 12
- **HTTP Client**: axios → HttpClient
- **JSON**: Native JSON → Newtonsoft.Json
- **Caching**: Custom Cache class → IMemoryCache
- **Logging**: morgan/console → ILogger<T>
- **Configuration**: Environment variables → appsettings.json
- **Dependency Injection**: Manual passing → Built-in DI container

#### API Changes
- Maintained backward compatibility with Node.js version
- Same endpoint paths and parameter names
- Same response structure
- Support for both GET and POST methods

### Technical Details

#### Dependency Injection
```csharp
builder.Services.AddHttpClient<IQqMusicClient, QqMusicClient>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IResponseCacheService, ResponseCacheService>();
```

#### Configuration
```json
{
  "QQMusicApi": {
    "BaseUrl": "https://u.y.qq.com",
    "LegacyBaseUrl": "https://c.y.qq.com",
    "CacheExpirationMinutes": 10
  }
}
```

#### Caching
- In-memory caching with configurable expiration
- Cache key format: `{operation}_{params}`
- Default expiration: 10 minutes (configurable)

#### Error Handling
- Standardized error responses
- Proper HTTP status codes
- Structured error logging

### Not Migrated (Yet)

The following features from the original Node.js version are **not yet implemented**:

- Album API endpoints
- Song detail and URL retrieval endpoints
- Singer API endpoints
- MV API endpoints
- Playlist/Songlist API endpoints
- User authentication and cookie management
- Comment API endpoints
- Lyric API endpoints
- Radio API endpoints
- Recommendation API endpoints
- Top charts API endpoints
- New music API endpoints
- VKey API endpoints
- Feedback system
- Data statistics and IP tracking

### Breaking Changes

None - this is a new implementation maintaining compatibility with the original API.

### Security

- CORS configured to allow any origin (can be restricted in production)
- HTTPS support enabled
- No authentication implemented yet

### Performance Improvements

- Async/await throughout for better scalability
- HttpClient factory pattern for proper connection pooling
- Memory caching for frequently accessed data
- Cancellation token support for request cancellation

### Dependencies

#### Runtime Dependencies
- .NET 8.0 SDK
- Microsoft.AspNetCore.OpenApi (8.0.0)
- Swashbuckle.AspNetCore (6.5.0)
- Newtonsoft.Json (13.0.3)
- Microsoft.AspNetCore.Mvc.NewtonsoftJson (8.0.0)
- Microsoft.Extensions.Caching.Memory (8.0.0)

#### Development Dependencies
- Visual Studio Code / Visual Studio 2022
- Docker (optional)

### Deployment

Supports multiple deployment targets:
- Self-hosted (Kestrel)
- IIS (Windows)
- Linux services (systemd)
- Docker containers
- Cloud platforms (Azure, AWS, Google Cloud)

### Testing

- Swagger UI for manual testing
- Postman collection compatible
- cURL commands compatible with Node.js version

### Known Issues

None at this time.

### Future Plans

See CSHARP_CONVERSION_SUMMARY.md for a detailed roadmap of planned features.

---

## Version History

- **1.0.0** (2024) - Initial ASP.NET Core migration with search functionality

---

## Contributors

Migration to ASP.NET Core by the development team.

Original Node.js version: https://github.com/jsososo/QQMusicApi

---

## License

MIT License (same as original project)
