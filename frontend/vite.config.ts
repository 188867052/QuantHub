import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";
import path from "path";

// Vite 默认把打包后的 <link rel="stylesheet"> 放在入口 <script type="module"> 之后，
// 浏览器会先执行脚本再拿到样式，刷新时就会短暂闪出无样式文字。
// 这里在构建产物里把样式表提到脚本之前，保证首屏一定是带样式渲染的。
function hoistStylesheets() {
  return {
    name: "hoist-stylesheets",
    apply: "build",
    transformIndexHtml: {
      order: "post",
      handler(html) {
        const linkPattern = /<link rel="stylesheet"[^>]*>/g;
        const links = html.match(linkPattern);
        if (!links) return html;
        const withoutLinks = html.replace(linkPattern, "");
        const scriptIndex = withoutLinks.search(/<script type="module"/);
        if (scriptIndex === -1) return html;
        return `${withoutLinks.slice(0, scriptIndex)}${links.join("\n    ")}\n    ${withoutLinks.slice(scriptIndex)}`;
      }
    }
  };
}

// react-router 7 的 exports 把 development 设为默认导出，生产构建也会打进 dev 警告代码。
// 构建时显式指向 production 入口；dev 保持不变以保留开发期警告。
const routerProd = path.resolve("node_modules/react-router/dist/production");

export default defineConfig(({ command }) => ({
  plugins: [react(), hoistStylesheets()],
  resolve: {
    alias: command === "build"
      ? [
          { find: /^react-router$/, replacement: path.join(routerProd, "index.mjs") },
          { find: /^react-router\/dom$/, replacement: path.join(routerProd, "dom-export.mjs") }
        ]
      : []
  },
  server: {
    host: "0.0.0.0",
    port: 5173,
    proxy: {
      "/api": "http://localhost:5081"
    }
  },
  test: {
    environment: "jsdom",
    setupFiles: ["./src/test/setup.ts"],
    include: ["src/**/*.test.{ts,tsx}"],
    clearMocks: true
  }
}));
