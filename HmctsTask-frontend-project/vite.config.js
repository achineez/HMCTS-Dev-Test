import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import { configDefaults } from 'vitest/config'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  test: {
    environment: 'jsdom',
    setupFiles: ['./setupTests.js'],
    globals: true,
    css: true,
    coverage: {
      reporter: ['text', 'lcov'],
      exclude: [...configDefaults.coverage.exclude, 'src/main.jsx']
    }
  }
})
