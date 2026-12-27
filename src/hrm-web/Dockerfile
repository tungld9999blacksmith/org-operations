# Frontend SPA (React + Vite). Built with Node, served by nginx; nginx forwards /api to hrm-api.
# Build context: the hrm/src/hrm-web folder (see docker-compose.yml in the same folder).

# ---------- build: compile the SPA ----------
FROM node:22-alpine AS build
WORKDIR /web
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
# The container uses the real API: VITE_API_MODE=http, calls /api/v1 on the same origin (forwarded by nginx).
ARG VITE_API_MODE=http
ARG VITE_API_BASE_URL=/api/v1
ENV VITE_API_MODE=$VITE_API_MODE \
    VITE_API_BASE_URL=$VITE_API_BASE_URL
RUN npm run build

# ---------- runtime: nginx without root ----------
FROM nginxinc/nginx-unprivileged:1.27-alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /web/dist /usr/share/nginx/html
EXPOSE 8080
