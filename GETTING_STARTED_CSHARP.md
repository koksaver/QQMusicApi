# Getting Started with QQMusicApi (ASP.NET Core)

This guide will help you get started with the ASP.NET Core version of QQMusicApi.

## Prerequisites

Before you begin, ensure you have the following installed:

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A code editor (recommended: [Visual Studio Code](https://code.visualstudio.com/) or [Visual Studio](https://visualstudio.microsoft.com/))
- (Optional) [Postman](https://www.postman.com/) or similar tool for testing APIs

## Installation

### 1. Clone the Repository

```bash
git clone git@github.com:jsososo/QQMusicApi.git
cd QQMusicApi
```

### 2. Switch to the C# Branch

```bash
git checkout CSharp
```

### 3. Navigate to the Project Directory

```bash
cd src/QQMusicApi
```

### 4. Restore Dependencies

```bash
dotnet restore
```

## Running the Application

### Development Mode

Run the application in development mode with hot reload:

```bash
dotnet run
```

Or with watch mode (auto-restart on file changes):

```bash
dotnet watch run
```

The application will start on:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

### Access Swagger UI

Once the application is running, navigate to:
- `http://localhost:5000/swagger` or
- `https://localhost:5001/swagger`

This will open the Swagger UI where you can explore and test all available API endpoints.

## Testing the API

### Using cURL

#### Search for songs:
```bash
curl "http://localhost:5000/search?key=周杰伦&pageNo=1&pageSize=10"
```

#### Get hot search keywords:
```bash
curl "http://localhost:5000/search/hot"
```

#### Quick search suggestions:
```bash
curl "http://localhost:5000/search/quick?key=周杰伦"
```

### Using PowerShell (Windows)

```powershell
Invoke-RestMethod -Uri "http://localhost:5000/search?key=周杰伦" -Method Get
```

### Using the Browser

Open your browser and navigate to:
```
http://localhost:5000/search?key=周杰伦
```

## Building for Production

### 1. Build the Project

```bash
dotnet build -c Release
```

### 2. Publish the Application

```bash
dotnet publish -c Release -o ./publish
```

The published files will be in the `./publish` directory.

### 3. Run the Published Application

```bash
cd publish
dotnet QQMusicApi.dll
```

## Docker Deployment

### Build Docker Image

From the root of the repository:

```bash
docker build -t qqmusic-csharp:1.0 -f src/QQMusicApi/Dockerfile .
```

### Run Docker Container

```bash
docker run --name qqmusic-csharp -p 8888:80 -d qqmusic-csharp:1.0
```

Access the API at: `http://localhost:8888`

### Stop and Remove Container

```bash
docker stop qqmusic-csharp
docker rm qqmusic-csharp
```

## Configuration

The application can be configured via `appsettings.json` or environment variables.

### appsettings.json

```json
{
  "QQMusicApi": {
    "BaseUrl": "https://u.y.qq.com",
    "CacheExpirationMinutes": 10
  }
}
```

### Environment Variables

Set environment variables to override configuration:

**Linux/macOS:**
```bash
export QQMusicApi__CacheExpirationMinutes=15
dotnet run
```

**Windows (PowerShell):**
```powershell
$env:QQMusicApi__CacheExpirationMinutes="15"
dotnet run
```

**Windows (Command Prompt):**
```cmd
set QQMusicApi__CacheExpirationMinutes=15
dotnet run
```

## Project Structure

```
src/QQMusicApi/
├── Controllers/              # API Controllers
│   ├── HomeController.cs      # Root endpoint
│   └── SearchController.cs    # Search endpoints
├── Models/                   # Data Transfer Objects
│   ├── ApiResponse.cs         # Standard API response wrapper
│   ├── SearchRequest.cs       # Search request parameters
│   └── SearchResponse.cs      # Search response structure
├── Services/                 # Business Logic Services
│   ├── IQqMusicClient.cs      # QQ Music client interface
│   ├── QqMusicClient.cs       # QQ Music client implementation
│   ├── IResponseCacheService.cs  # Cache service interface
│   └── ResponseCacheService.cs   # Cache service implementation
├── Properties/
│   └── launchSettings.json    # Launch profiles
├── appsettings.json          # Application configuration
├── appsettings.Development.json  # Development configuration
├── Program.cs                # Application entry point
├── QQMusicApi.csproj        # Project file
└── Dockerfile               # Docker configuration
```

## Common Issues and Troubleshooting

### Issue: Port Already in Use

If port 5000 or 5001 is already in use, you can:

1. Change the port in `Properties/launchSettings.json`
2. Or run with custom port:
   ```bash
   dotnet run --urls "http://localhost:3000"
   ```

### Issue: Certificate Trust (HTTPS)

If you encounter SSL certificate issues:

```bash
dotnet dev-certs https --trust
```

### Issue: Build Errors

If you encounter build errors, try:

1. Clean the solution:
   ```bash
   dotnet clean
   ```

2. Restore packages:
   ```bash
   dotnet restore
   ```

3. Rebuild:
   ```bash
   dotnet build
   ```

## Development Tools

### Visual Studio Code

Install the following extensions:
- [C# for Visual Studio Code](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp)
- [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)

### Visual Studio

Use Visual Studio 2022 or later for the best development experience.

## API Documentation

### Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET/POST | `/search` | Search for songs, albums, playlists, etc. |
| GET | `/search/hot` | Get hot search keywords |
| GET | `/search/quick` | Quick search suggestions |
| GET | `/` | API status |

### Response Format

All API responses follow this structure:

```json
{
  "result": 100,
  "data": { ... },
  "errMsg": null
}
```

- `result`: Status code (100 = success, 400 = error, 500 = invalid parameters)
- `data`: Response data
- `errMsg`: Error message (null if successful)

## Next Steps

- Explore the Swagger UI at `http://localhost:5000/swagger`
- Review the [Migration Guide](MIGRATION_GUIDE.md) to understand the conversion from Node.js
- Check out the [README](README.md) for more information
- Contribute by implementing additional endpoints from the original Node.js version

## Support

For issues and questions:
- Check the [Migration Guide](MIGRATION_GUIDE.md)
- Review the original [Node.js documentation](https://jsososo.github.io/QQMusicApi/#/)
- Open an issue on GitHub

## License

MIT License
