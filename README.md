# QQMusicApi

QQMusicApi 已从 Node.js Express 服务迁移至 ASP.NET Core Web API，并创建了新的 `CSharp` 分支以承载最新的 C# 实现。

- 原仓库: [QQMusicApi (Node.js 版本)](https://github.com/jsososo/QQMusicApi)
- 当前分支: `migrate-master-to-aspnet-webapi-core-csharp`
- 新功能: 使用 ASP.NET Core 8.0 构建的 Web API

## 目录

- [快速开始](#快速开始)
- [API 接口](#api-接口)
- [项目结构](#项目结构)
- [从 Node.js 到 ASP.NET Core 的迁移要点](#从-nodejs-到-aspnet-core-的迁移要点)
- [许可证](#许可证)

## 快速开始

### 环境要求

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) 或更高版本

### 克隆仓库并运行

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

### Docker 部署

```bash
# 构建 Docker 镜像
docker build -t qqmusic-csharp:1.0 -f src/QQMusicApi/Dockerfile .

# 运行容器
docker run --name qqmusic-csharp -p 8888:80 -d qqmusic-csharp:1.0
```

### 编写发布包

```bash
cd src/QQMusicApi
dotnet publish -c Release -o ./publish
```

## API 接口

### 搜索

#### GET/POST `/search`

搜索歌曲、歌手、专辑等资源。

**参数**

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

**示例**

```bash
curl "http://localhost:5000/search?key=周杰伦&pageNo=1&pageSize=10"
```

#### GET `/search/hot`

获取热搜关键词列表。

**示例**

```bash
curl "http://localhost:5000/search/hot"
```

#### GET `/search/quick`

快速搜索提示。

**参数**

- `key` (必填): 搜索关键词
- `raw` (可选): 是否返回原始数据

**示例**

```bash
curl "http://localhost:5000/search/quick?key=周杰伦"
```

## 项目结构

```
src/QQMusicApi/
├── Controllers/
│   ├── HomeController.cs
│   └── SearchController.cs
├── Models/
│   ├── ApiResponse.cs
│   ├── SearchRequest.cs
│   └── SearchResponse.cs
├── Services/
│   ├── IQqMusicClient.cs
│   ├── IResponseCacheService.cs
│   ├── QqMusicClient.cs
│   └── ResponseCacheService.cs
├── Program.cs
├── appsettings.json
└── QQMusicApi.csproj
```

### 旧版 Node.js 代码

为方便对比，仓库根目录仍保留了 Node.js 版本的源码（如 `routes/`、`util/`、`app.js` 等）。这些代码不会再进行维护，仅供参考。如需运行旧版，请切换回 `master` 分支。

## 从 Node.js 到 ASP.NET Core 的迁移要点

1. **框架转换**: Express.js → ASP.NET Core
2. **语言改写**: JavaScript → C#
3. **路由到控制器**: Express 路由 → ASP.NET Core 控制器
4. **缓存机制**: node-cache → IMemoryCache
5. **HTTP 请求**: axios → HttpClient
6. **配置管理**: `config` → `appsettings.json`
7. **日志记录**: console.log → ILogger
8. **项目结构**: 统一在 `src/QQMusicApi` 目录下

## 许可证

MIT License
