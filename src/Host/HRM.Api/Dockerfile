# Build context: the src folder (contains HRM.slnx). Called from docker-compose.yml.
# The image contains the API only. The SPA (hrm-web) is built and served by its own image: hrm-web/Dockerfile.
# Stages base / build / publish / final keep their standard names so Visual Studio can debug in the container.

# ---------- base: ASP.NET 10 runtime (non-root user) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

# ---------- build: restore + build backend ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy all backend source code (.dockerignore excludes Tests, observability, hrm-web, bin, obj).
COPY . .
RUN dotnet restore "Host/HRM.Api/HRM.Api.csproj"
RUN dotnet build "Host/HRM.Api/HRM.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# ---------- publish ----------
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Host/HRM.Api/HRM.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

# ---------- final: the image that actually runs ----------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HRM.Api.dll"]
