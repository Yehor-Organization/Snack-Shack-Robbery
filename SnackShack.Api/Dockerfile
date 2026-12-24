# Build from the repository root (the API compiles the game's shared rules), with AppSkeleton (the admin's shared server
# parts, AppSkeleton.Server) as the "appskeleton" build context (docker-compose.yml):
#   docker build --build-context appskeleton=../AppSkeleton -f SnackShack.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["SnackShack.Api/SnackShack.Api.csproj", "SnackShack.Api/"]
# Where SnackShack.Api.csproj looks for it: next to the repository (..\..\AppSkeleton from the project).
COPY --from=appskeleton ["AppSkeleton.Server/AppSkeleton.Server.csproj", "/AppSkeleton/AppSkeleton.Server/"]
RUN dotnet restore "SnackShack.Api/SnackShack.Api.csproj"

COPY SnackShack.Api/ SnackShack.Api/
COPY Assets/Scripts/Online/Shared/ Assets/Scripts/Online/Shared/
COPY Assets/Icons/icon_rounded.png Assets/Icons/
COPY --from=appskeleton AppSkeleton.Server/ /AppSkeleton/AppSkeleton.Server/
RUN dotnet publish "SnackShack.Api/SnackShack.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
# Keys the API makes for itself, writable by its user.
RUN mkdir -p /data && chown $APP_UID /data
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "SnackShack.Api.dll"]
