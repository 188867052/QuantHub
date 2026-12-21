// 复制到剪贴板：优先 Clipboard API，失败时回退到 execCommand（兼容非安全上下文 / 老浏览器）。
// 线上是 http（非安全上下文），navigator.clipboard 不可用，必须依赖 execCommand 回退。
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
  let area = null;
  try {
    area = document.createElement("textarea");
    area.value = value;
    // readonly 避免 iOS 弹出软键盘；留在视口内但透明，保证 select 生效
    area.setAttribute("readonly", "");
    area.style.position = "fixed";
    area.style.top = "0";
    area.style.left = "-9999px";
    area.style.opacity = "0";
    document.body.appendChild(area);
    area.focus();
    area.select();
    if (area.setSelectionRange) area.setSelectionRange(0, value.length);
    return document.execCommand("copy");
  } catch {
    return false;
  } finally {
    if (area?.parentNode) area.parentNode.removeChild(area);
  }
}
