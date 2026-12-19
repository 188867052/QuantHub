// 复制到剪贴板：优先 Clipboard API，失败时回退到 execCommand（兼容非安全上下文 / 老浏览器）。
// 返回是否复制成功，交由调用方决定提示文案。
export async function copyText(text) {
  const value = text ?? "";
  try {
    if (navigator.clipboard?.writeText) {
      await navigator.clipboard.writeText(value);
      return true;
    }
  } catch {
    // 继续走 execCommand 回退
  }
  try {
    const area = document.createElement("textarea");
    area.value = value;
    area.style.position = "fixed";
    area.style.top = "-1000px";
    area.style.opacity = "0";
    document.body.appendChild(area);
    area.select();
    const ok = document.execCommand("copy");
    document.body.removeChild(area);
    return ok;
  } catch {
    return false;
  }
}
