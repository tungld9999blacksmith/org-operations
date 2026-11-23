# Build context: thư mục src (chứa HRM.slnx). Gọi từ docker-compose.yml.
# Image chỉ chứa API. SPA (hrm-web) được build và phục vụ bởi image riêng: hrm-web/Dockerfile.
# Stage base / build / publish / final giữ tên chuẩn để Visual Studio debug trong container.

# ---------- base: runtime ASP.NET 10 (user không phải root) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

# ---------- build: restore + build backend ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy toàn bộ mã nguồn backend (.dockerignore loại Tests, observability, hrm-web, bin, obj).
COPY . .
RUN dotnet restore "Host/HRM.Api/HRM.Api.csproj"
RUN dotnet build "Host/HRM.Api/HRM.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# ---------- publish ----------
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Host/HRM.Api/HRM.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

# ---------- final: image chạy thật ----------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HRM.Api.dll"]
