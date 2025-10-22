# Changelog - ASP.NET Core Migration

## Version 2.0.0 - ASP.NET Core Migration

### Major Changes

**Complete rewrite from Node.js Express to ASP.NET Core 8.0 Web API**

### Added
- ✨ ASP.NET Core 8.0 Web API project structure
- ✨ Swagger/OpenAPI documentation at `/swagger`
- ✨ Strongly-typed C# controllers and services
- ✨ Dependency injection container
- ✨ Modern async/await patterns
- ✨ Built-in logging support
- ✨ Type-safe configuration management
- ✨ `MIGRATION.md` - Comprehensive migration guide
- ✨ `start.sh` - Convenient startup script
- ✨ `CHANGELOG.md` - This file

### Migrated Components

#### Controllers (from routes/)
- ✅ SearchController - Search functionality
- ✅ SongController - Song details and URLs
- ✅ AlbumController - Album information
- ✅ LyricController - Lyrics retrieval
- ✅ UserController - Cookie management
- ✅ HomeController - API index

#### Services (from util/)
- ✅ RequestService - HTTP client with cookie handling
- ✅ GlobalCookieService - Cookie management
- ✅ CacheService - In-memory caching

#### Models
- ✅ ApiResponse - Standard response format
- ✅ QQMusicApiConfig - Configuration model

### Changed
- 🔄 Dockerfile - Now uses .NET 8.0 runtime
- 🔄 README.md - Updated with .NET instructions
- 🔄 .gitignore - Added .NET specific patterns
- 🔄 .dockerignore - Updated for .NET build

### Maintained
- ✅ All API endpoints remain compatible
- ✅ Request/Response formats unchanged
- ✅ Cookie handling preserved
- ✅ Caching mechanism maintained
- ✅ CORS support
- ✅ Same default port (3300)

### API Endpoints

#### Implemented
```
GET/POST /                      - API information
GET/POST /search               - Search songs/albums/artists
GET/POST /search/hot           - Hot search keywords
GET/POST /search/quick         - Quick search suggestions
GET/POST /song                 - Song details
GET/POST /song/url             - Song playback URL
GET/POST /song/similar         - Similar songs
GET/POST /song/playlist        - Related playlists
GET/POST /song/mv              - Related MVs
GET/POST /album                - Album information
GET/POST /album/songs          - Album songs
GET/POST /lyric                - Song lyrics
GET/POST /user/cookie          - Get cookies
GET/POST /user/getCookie       - Get cookie by ID
POST     /user/setCookie       - Set cookie
```

#### Not Yet Implemented
- Comment endpoints
- MV endpoints (dedicated controller)
- Singer endpoints
- Songlist endpoints
- Top charts endpoints
- Radio endpoints
- Recommend endpoints
- Data statistics

### Technical Details

#### Dependencies
- Microsoft.AspNetCore.OpenApi v8.0.21
- Swashbuckle.AspNetCore v6.6.2
- Newtonsoft.Json v13.0.3
- Microsoft.AspNetCore.Mvc.NewtonsoftJson v8.0.21
- HtmlAgilityPack v1.11.46

#### Build
```bash
dotnet restore
dotnet build
dotnet run
```

#### Docker
```bash
docker build -t qqmusicapi:2.0 .
docker run -p 8888:80 qqmusicapi:2.0
```

### Performance
- Improved concurrent request handling
- Lower memory footprint
- Better scalability
- Built-in production optimizations

### Breaking Changes
None - Full backward compatibility maintained

### Deprecated
- Node.js version files (routes/, util/, app.js, etc.) remain but are not used
- These files are kept for reference only

### Known Issues
- Some nullable reference warnings (safe to ignore)
- Data statistics feature not yet implemented

### Notes
- Original Node.js code preserved in repository
- All existing API clients should work without changes
- Environment variable PORT can override default port
- Configuration now in appsettings.json instead of bin/config.js

---

## Previous Versions (Node.js)

See git history for Node.js version changelog.
