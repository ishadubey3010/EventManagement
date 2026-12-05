import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: { port: 5173, proxy: { "/api": "http://localhost:5069" } },
  build: { outDir: "../src/EventManagement.API/wwwroot", emptyOutDir: true },
});