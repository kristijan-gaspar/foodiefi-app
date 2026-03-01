import {defineConfig, loadEnv} from 'vite'
import react from '@vitejs/plugin-react-swc'
import path from 'node:path';

// https://vite.dev/config/
export default defineConfig(({mode}) => {
  const config = {
    plugins: [react()],
    resolve: {
      alias: {
        '@': path.resolve(__dirname, './src'),
        '@assets': path.resolve(__dirname, './src/assets'),
        '@components': path.resolve(__dirname, './src/components'),
        '@features': path.resolve(__dirname, './src/features'),
        '@styles': path.resolve(__dirname, './src/styles'),
        '@utils': path.resolve(__dirname, './src/utils'),
        '@pages': path.resolve(__dirname, './src/pages'),
        '@redux': path.resolve(__dirname, './src/redux'),
      },
    },
  }

  if (mode === 'development') {
    const env = loadEnv(mode, process.cwd())

    config.server = {
      proxy: {
        '/api': {
          target: env.VITE_API_URL, // Backend server
          changeOrigin: false,
          //rewrite: (path) => path.replace(/^\/api/, ''), // Optional: Remove '/api' prefix
        },
      },
    }
  }

  return config;
})
