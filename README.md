# QQMusicApi

[![NPM](https://img.shields.io/npm/v/qq-music-api.svg)](https://www.npmjs.com/package/qq-music-api)
[![github](https://img.shields.io/badge/github-QQMusicApi-brightgreen.svg)](https://github.com/jsososo/QQMusicApi)
[![GitHub Pages Star](https://img.shields.io/github/stars/jsososo/QQMusicApi.svg)](https://github.com/jsososo/QQMusicApi)

## ASP.NET Core Web API 版本

本项目已从 Node.js Express 迁移到 ASP.NET Core Web API。

接口参考：

[接口文档 Github](https://jsososo.github.io/QQMusicApi/#/)

[接口文档 Vercel](https://qq-api-soso.vercel.app/)


## 快速上手

### .NET Core 服务

#### 前置要求
- .NET 8.0 SDK 或更高版本

```shell script
# 克隆项目
git clone git@github.com:jsososo/QQMusicApi.git
cd QQMusicApi

# 恢复依赖
dotnet restore

# 运行项目
dotnet run
```

项目默认运行在 `http://localhost:3300`

访问 Swagger UI: `http://localhost:3300/swagger`

### Docker

```shell script
# 构建 Docker 镜像
docker build -t qqmusicapi:2.0 .

# 运行容器
docker run --name qqmusicapi -p 8888:80 -d qqmusicapi:2.0
```

访问 API: `http://localhost:8888`

### 配置

编辑 `appsettings.json` 文件配置：

```json
{
  "QQMusicApi": {
    "QQ": "12345678",          // QQ号或wxuin
    "Port": 3300,              // 服务端口
    "UseDataStatistics": false // 是否启用数据统计
  }
}
```

也可以通过环境变量设置：
- `PORT`: 服务端口
- `ASPNETCORE_ENVIRONMENT`: 环境（Development/Production）

## API 端点

### 搜索相关
- `GET/POST /search` - 搜索歌曲/专辑/歌手等
  - 参数：`key` (关键词), `pageNo` (页码), `pageSize` (每页数量), `t` (类型: 0=单曲, 2=专辑, 1=歌手, 3=歌单, 4=MV, 7=歌词)
- `GET/POST /search/hot` - 获取热搜词
- `GET/POST /search/quick` - 快速搜索建议

### 歌曲相关
- `GET/POST /song` - 获取歌曲详情
  - 参数：`songmid` (歌曲mid)
- `GET/POST /song/url` - 获取歌曲播放链接
  - 参数：`id` (歌曲id), `type` (音质: 128/320/flac/ape/m4a), `isRedirect` (是否重定向)
- `GET/POST /song/similar` - 获取相似歌曲
- `GET/POST /song/playlist` - 获取相关歌单
- `GET/POST /song/mv` - 获取相关MV

### 用户相关
- `GET/POST /user/cookie` - 获取当前Cookie
- `GET/POST /user/getCookie` - 根据ID获取Cookie
- `POST /user/setCookie` - 设置Cookie

## 示例

### 搜索歌曲
```bash
curl "http://localhost:3300/search?key=周杰伦&pageNo=1&pageSize=20&t=0"
```

### 获取歌曲播放链接
```bash
curl "http://localhost:3300/song/url?id=001JD1SY1W8bUp&type=128"
```

### 获取热搜词
```bash
curl "http://localhost:3300/search/hot"
```

## 技术栈

- ASP.NET Core 8.0
- C# 12
- Swagger/OpenAPI (API 文档)
- Newtonsoft.Json (JSON 序列化)

## 开发

```shell script
# 开发模式运行（热重载）
dotnet watch run

# 构建项目
dotnet build

# 发布生产版本
dotnet publish -c Release -o ./publish
```

## 原 Node.js 版本

如需使用原 Node.js Express 版本，请参考旧的分支或提交记录。

### Node.js 版本快速启动

```shell script
yarn
yarn start
```

## 许可证

本项目保持原有的开源许可证。

## 贡献

欢迎提交 Issue 和 Pull Request！
