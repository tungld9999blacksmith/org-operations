# Frontend SPA (React + Vite). Build bằng Node, phục vụ bằng nginx; nginx chuyển /api sang hrm-api.
# Build context: thư mục hrm/src/hrm-web (xem docker-compose.yml cùng thư mục).

# ---------- build: biên dịch SPA ----------
FROM node:22-alpine AS build
WORKDIR /web
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
# Container dùng API thật: VITE_API_MODE=http, gọi /api/v1 cùng origin (nginx chuyển tiếp).
ARG VITE_API_MODE=http
ARG VITE_API_BASE_URL=/api/v1
ENV VITE_API_MODE=$VITE_API_MODE \
    VITE_API_BASE_URL=$VITE_API_BASE_URL
RUN npm run build

# ---------- runtime: nginx không chạy root ----------
FROM nginxinc/nginx-unprivileged:1.27-alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /web/dist /usr/share/nginx/html
EXPOSE 8080
