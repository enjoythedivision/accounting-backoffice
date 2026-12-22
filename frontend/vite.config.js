import react from '@vitejs/plugin-react'
import { fileURLToPath, URL } from 'node:url'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
  build: {
    outDir: fileURLToPath(new URL('../backend/Accounting.BackOffice.Api/wwwroot', import.meta.url)),
    emptyOutDir: true,
  },
})
