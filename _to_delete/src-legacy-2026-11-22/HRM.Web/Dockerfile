# Build context: the src folder (contains HRM.slnx). Called from docker-compose.yml.
# The stage names base / build / publish / final are the standard names Visual Studio needs to debug in a container.

# ---------- base: ASP.NET 10 runtime (runs as a non-root user) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ---------- build: restore + build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy the csproj files first to reuse the layer cache on restore
COPY ["HRM.Web/HRM.Web.csproj", "HRM.Web/"]
COPY ["HRM.ServiceDefaults/HRM.ServiceDefaults.csproj", "HRM.ServiceDefaults/"]
RUN dotnet restore "HRM.Web/HRM.Web.csproj"

COPY . .
WORKDIR "/src/HRM.Web"
RUN dotnet build "HRM.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# ---------- publish ----------
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "HRM.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

# ---------- final: the image that actually runs ----------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HRM.Web.dll"]
