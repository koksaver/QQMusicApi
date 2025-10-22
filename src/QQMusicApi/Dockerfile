FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/QQMusicApi/QQMusicApi.csproj", "QQMusicApi/"]
RUN dotnet restore "QQMusicApi/QQMusicApi.csproj"
COPY src/QQMusicApi/. QQMusicApi/
WORKDIR "/src/QQMusicApi"
RUN dotnet build "QQMusicApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "QQMusicApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "QQMusicApi.dll"]
