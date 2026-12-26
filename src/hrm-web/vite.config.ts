import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'
import tailwindcss from '@tailwindcss/vite'
import path from 'node:path'

// Dev: /api is proxied to hrm-api. Under Aspire, AppHost provides the variable services__hrm-api__http__0.
const apiTarget =
  process.env['services__hrm-api__https__0'] ??
  process.env['services__hrm-api__http__0'] ??
  'http://localhost:5145'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
  server: {
    port: Number(process.env.PORT ?? 5173),
    proxy: {
      '/api': { target: apiTarget, changeOrigin: true, secure: false },
    },
  },
})
