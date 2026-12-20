// 弹窗通用的 Escape 关闭：只在 enabled 时监听，卸载时自动移除监听器。
// 之前多个页面各写一份 window.addEventListener("keydown", ...)，逻辑完全一致。
import { useEffect } from "react";

/** enabled 为真时按 Escape 调用 onEscape；busy 时可通过 enabled=false 阻止关闭。 */
export function useEscapeKey(enabled, onEscape) {
  useEffect(() => {
    if (!enabled) return undefined;
    const onKeyDown = (event) => { if (event.key === "Escape") onEscape(); };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [enabled, onEscape]);
}
