# QQMusicApi - ASP.NET Core Web API

This is the ASP.NET Core Web API version of QQMusicApi, converted from the original Node.js Express application.

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-blue.svg)](https://docs.microsoft.com/aspnet/core)

接口参考：

[接口文档 Github](https://jsososo.github.io/QQMusicApi/#/)

[接口文档 Vercel](https://qq-api-soso.vercel.app/)

## 快速上手

### 环境要求

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) 或更高版本

### 本地开发

```bash
# 克隆仓库
git clone git@github.com:jsososo/QQMusicApi.git
cd QQMusicApi

# 切换到 C# 分支
git checkout CSharp

# 运行应用
cd src/QQMusicApi
dotnet run
```

应用将在 `http://localhost:5000` 或 `https://localhost:5001` 启动。

### Docker

```bash
# 构建 Docker 镜像
docker build -t qqmusic-csharp:1.0 -f src/QQMusicApi/Dockerfile .

# 运行容器
docker run --name qqmusic-csharp -p 8888:80 -d qqmusic-csharp:1.0
```

### 发布

```bash
cd src/QQMusicApi
dotnet publish -c Release -o ./publish
```

## API 接口

### 搜索

#### POST/GET /search

搜索歌曲、歌手、专辑等。

**参数：**

- `key` (必填): 搜索关键词
- `pageNo` (可选): 页码，默认 1
- `pageSize` (可选): 每页数量，默认 20，最大 60
- `t` (可选): 搜索类型
  - 0: 单曲 (默认)
  - 2: 歌单
  - 7: 歌词
  - 8: 专辑
  - 9: 歌手
  - 12: MV
- `raw` (可选): 是否返回原始数据

**示例：**

```bash
# 搜索单曲
curl "http://localhost:5000/search?key=周杰伦&pageNo=1&pageSize=10"

# 搜索歌手
curl "http://localhost:5000/search?key=周杰伦&t=9"
```

#### GET /search/hot

获取热搜关键词。

**参数：**

- `raw` (可选): 是否返回原始数据

**示例：**

```bash
curl "http://localhost:5000/search/hot"
```

#### GET /search/quick

快速搜索。

**参数：**

- `key` (必填): 搜索关键词
- `raw` (可选): 是否返回原始数据

**示例：**

```bash
curl "http://localhost:5000/search/quick?key=周杰伦"
```

## 项目结构

```
src/QQMusicApi/
├── Controllers/          # API 控制器
│   ├── HomeController.cs
│   └── SearchController.cs
├── Models/               # 数据模型
│   ├── ApiResponse.cs
│   ├── SearchRequest.cs
│   └── SearchResponse.cs
├── Services/             # 业务服务
│   ├── IQqMusicClient.cs
│   ├── QqMusicClient.cs
│   ├── IResponseCacheService.cs
│   └── ResponseCacheService.cs
├── appsettings.json      # 配置文件
├── Program.cs            # 应用入口
└── QQMusicApi.csproj     # 项目文件
```

## 技术栈

- **ASP.NET Core 8.0**: 现代化的 Web API 框架
- **Swagger/OpenAPI**: 自动生成 API 文档
- **Memory Cache**: 内存缓存，提升性能
- **Newtonsoft.Json**: JSON 序列化/反序列化
- **HttpClient**: HTTP 请求客户端

## 配置

在 `appsettings.json` 中可配置：

```json
{
  "QQMusicApi": {
    "BaseUrl": "https://u.y.qq.com",
    "CacheExpirationMinutes": 10
  }
}
```

## 开发

### 添加新的控制器

1. 在 `Controllers/` 目录下创建新的控制器类
2. 继承 `ControllerBase`
3. 添加 `[ApiController]` 和 `[Route]` 特性
4. 实现 API 方法

### 添加新的服务

1. 在 `Services/` 目录下创建接口和实现类
2. 在 `Program.cs` 中注册服务

```csharp
builder.Services.AddTransient<IYourService, YourService>();
```

## 从 Node.js 版本迁移的主要变化

1. **框架转换**: Express.js → ASP.NET Core
2. **语言转换**: JavaScript → C#
3. **依赖注入**: 使用 ASP.NET Core 的内置 DI 容器
4. **缓存**: node-cache → IMemoryCache
5. **HTTP 客户端**: axios → HttpClient
6. **配置管理**: 环境变量 → appsettings.json
7. **日志**: console.log → ILogger

## 许可证

MIT License
