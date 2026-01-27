import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react-swc'

// https://vite.dev/config/
export default defineConfig({
    plugins: [react()],
    server: {
        open: true, // 🚀 auto‑opens browser when dev server starts
        hmr: {
            overlay: true, // 🚀 shows full-screen error overlay in the browser
        }
    },
 
})
