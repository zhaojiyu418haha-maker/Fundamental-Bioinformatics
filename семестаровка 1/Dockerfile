FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY BattlegroundsGallery.sln ./
COPY MiniHttpServer/MiniHttpServer.csproj MiniHttpServer/
COPY MiniHttpServer.Framework/MiniHttpServer.Framework.csproj MiniHttpServer.Framework/
COPY MiniHttpServer.HtmlTemplating/MiniHttpServer.HtmlTemplating.csproj MiniHttpServer.HtmlTemplating/
COPY MiniHttpServer.ORM/MiniHttpServer.ORM.csproj MiniHttpServer.ORM/

RUN dotnet restore MiniHttpServer/MiniHttpServer.csproj

COPY . .

RUN dotnet publish MiniHttpServer/MiniHttpServer.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5080

ENTRYPOINT ["dotnet", "MiniHttpServer.dll"]