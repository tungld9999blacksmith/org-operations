# Build context: thư mục src (chứa HRM.slnx). Được gọi từ docker-compose.yml.
# Stage tên base / build / publish / final là chuẩn để Visual Studio debug trong container.

# ---------- base: runtime ASP.NET 10 (chạy bằng user không phải root) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ---------- build: restore + build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy file csproj trước để tận dụng cache layer khi restore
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

# ---------- final: image chạy thật ----------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HRM.Web.dll"]
