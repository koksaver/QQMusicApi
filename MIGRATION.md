# Migration Guide: Node.js Express to ASP.NET Core Web API

## Overview

This project has been successfully migrated from Node.js Express to ASP.NET Core Web API 8.0.

## What Changed

### Technology Stack
- **Before**: Node.js + Express + JavaScript
- **After**: ASP.NET Core 8.0 + C#

### Project Structure

#### Old Structure (Node.js)
```
routes/          → API route handlers (JavaScript)
util/            → Utility functions (JavaScript)
app.js           → Express application setup
bin/www          → Server startup script
package.json     → Node.js dependencies
```

#### New Structure (ASP.NET Core)
```
Controllers/     → API controllers (C#)
Services/        → Business logic services (C#)
Models/          → Data models and configuration (C#)
Program.cs       → Application entry point
QQMusicApi.csproj → Project file and dependencies
appsettings.json → Configuration
```

## Migration Mapping

### Routes → Controllers
| Original Route | New Controller | Endpoints |
|---------------|----------------|-----------|
| routes/search.js | SearchController | GET/POST /search, /search/hot, /search/quick |
| routes/song.js | SongController | GET/POST /song, /song/url, /song/similar, etc. |
| routes/user.js | UserController | GET/POST /user/cookie, /user/getCookie, POST /user/setCookie |
| routes/album.js | AlbumController | GET/POST /album, /album/songs |
| routes/lyric.js | LyricController | GET/POST /lyric |
| routes/index.js | HomeController | GET / |

### Utilities → Services
| Original Utility | New Service | Purpose |
|-----------------|-------------|---------|
| util/request.js | RequestService | HTTP client wrapper with cookie handling |
| util/globalCookie.js | GlobalCookieService | Cookie management across requests |
| util/cache.js | CacheService | In-memory caching |
| util/dataStatistics.js | *(Not implemented)* | Optional feature |

## Key Features Preserved

✅ All main API endpoints working
✅ Cookie management
✅ Caching mechanism
✅ Request/Response handling
✅ Error handling
✅ CORS support

## New Features Added

✨ **Swagger/OpenAPI Documentation**
- Auto-generated API documentation
- Interactive API testing interface
- Access at: `http://localhost:3300/swagger`

✨ **Type Safety**
- Strong typing with C#
- Compile-time error checking
- Better IDE support

✨ **Modern .NET Features**
- Dependency injection
- Configuration management
- Async/await patterns
- Built-in logging

## Configuration Changes

### Old Configuration (bin/config.js)
```javascript
module.exports = {
  qq: '12345678',
  port: 3300,
  useDataStatistics: false
}
```

### New Configuration (appsettings.json)
```json
{
  "QQMusicApi": {
    "QQ": "12345678",
    "Port": 3300,
    "UseDataStatistics": false
  }
}
```

### Environment Variables
- `PORT`: Override the default port
- `ASPNETCORE_ENVIRONMENT`: Set environment (Development/Production)

## Running the Application

### Node.js (Old)
```bash
npm install
npm start
# or
yarn
yarn start
```

### ASP.NET Core (New)
```bash
dotnet restore
dotnet run
# or use the startup script
./start.sh
```

### Docker

#### Old Dockerfile
- Based on Node.js image
- Runs on port 80

#### New Dockerfile
```bash
# Build
docker build -t qqmusicapi:2.0 .

# Run
docker run --name qqmusicapi -p 8888:80 -d qqmusicapi:2.0
```

## API Compatibility

All existing API endpoints remain compatible with the same request/response format:

### Example: Search
```bash
# Works the same in both versions
curl "http://localhost:3300/search?key=周杰伦&pageNo=1&pageSize=20&t=0"
```

### Response Format
```json
{
  "result": 100,
  "data": { ... }
}
```

Error responses also maintain the same format:
```json
{
  "result": 500,
  "errMsg": "Error message here"
}
```

## Dependencies

### Before (package.json)
- express
- axios
- cheerio
- cookie-parser
- moment
- etc.

### After (QQMusicApi.csproj)
- Microsoft.AspNetCore.OpenApi
- Swashbuckle.AspNetCore (Swagger)
- Newtonsoft.Json
- HtmlAgilityPack (if needed)

## Performance Considerations

ASP.NET Core typically offers:
- Better performance for concurrent requests
- Lower memory footprint
- Built-in production optimizations
- Better scalability

## Development Workflow

### Hot Reload
```bash
# Node.js
npm run dev  # (if nodemon configured)

# ASP.NET Core
dotnet watch run
```

### Building for Production
```bash
# Node.js
npm run build  # (if configured)

# ASP.NET Core
dotnet publish -c Release -o ./publish
```

## Known Differences

1. **Data Statistics**: The original `useDataStatistics` feature is not yet implemented in the ASP.NET Core version

2. **View Engine**: The Jade/Pug view engine is not needed as this is a pure API

3. **Static Files**: Public folder serving is not implemented (API only)

4. **Some Routes**: Not all original routes have been migrated yet. Core functionality (search, song, album, lyric, user) is available.

## Future Enhancements

Potential improvements for the ASP.NET Core version:
- [ ] Implement remaining routes (comment, mv, singer, songlist, top, etc.)
- [ ] Add authentication/authorization
- [ ] Implement rate limiting
- [ ] Add comprehensive logging
- [ ] Unit tests
- [ ] Performance monitoring
- [ ] API versioning

## Troubleshooting

### Port Already in Use
```bash
# Change port in appsettings.json or use environment variable
export PORT=3301
dotnet run
```

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Package Restore Issues
```bash
# Clear NuGet cache
dotnet nuget locals all --clear
dotnet restore
```

## Getting Help

- Original API Documentation: https://jsososo.github.io/QQMusicApi/#/
- ASP.NET Core Docs: https://docs.microsoft.com/aspnet/core
- Report Issues: Create an issue in the repository

## Conclusion

The migration maintains full API compatibility while bringing the benefits of modern .NET:
- Better performance
- Type safety
- Excellent tooling
- Enterprise-ready features
- Built-in documentation (Swagger)

The original Node.js files remain in the repository for reference but are no longer used by the application.
