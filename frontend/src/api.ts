const API_BASE = import.meta.env.VITE_API_BASE_URL ?? "/api";

export interface ApiRequestOptions {
  method?: string;
  body?: BodyInit | null;
  headers?: Record<string, string>;
  signal?: AbortSignal;
}

export class ApiRequestError extends Error {
  status: number;

  constructor(message: string, status: number) {
    super(message);
    this.name = "ApiRequestError";
    this.status = status;
  }
}

function handleUnauthorized(response: Response) {
  if (response.status === 401 && localStorage.getItem("qf_token")) {
    localStorage.removeItem("qf_token");
    localStorage.removeItem("qf_email");
    window.dispatchEvent(new Event("qf:unauthorized"));
  }
}

async function toRequestError(response: Response): Promise<ApiRequestError> {
  const body = await response.json().catch(() => null);
  return new ApiRequestError(
    body?.message ??
      (response.status === 401 ? "登录状态已失效，请重新登录。" : `请求失败 (${response.status})`),
    response.status
  );
}

export async function apiRequest(path: string, options: ApiRequestOptions = {}): Promise<any> {
  const token = localStorage.getItem("qf_token");
  const response = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers: {
      ...(options.body ? { "Content-Type": "application/json" } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(options.headers ?? {})
    }
  });

  if (!response.ok) {
    handleUnauthorized(response);
    throw await toRequestError(response);
  }

  return response.status === 204 ? null : response.json();
}

/**
 * 探测接口连通性（API 一键测试用）：只关心 HTTP 状态，不解析响应体。
 * 导出类接口会返回 CSV / Excel 等非 JSON 内容，按 JSON 解析会误报「异常」；
 * 响应体直接取消读取，避免把整份导出文件下载到内存。
 */
export async function probeRequest(path: string): Promise<void> {
  const token = localStorage.getItem("qf_token");
  const response = await fetch(`${API_BASE}${path}`, {
    headers: {
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      "X-Probe-Request": "1"
    }
  });
  if (!response.ok) {
    handleUnauthorized(response);
    throw await toRequestError(response);
  }
  try {
    await response.body?.cancel();
  } catch {
    // 取消失败不影响探测结果。
  }
}

// 从 Content-Disposition 解析下载文件名：优先 RFC 5987 的 filename*=UTF-8''...（中文名），其次普通 filename。
function fileNameFromDisposition(header: string | null): string {
  if (!header) return "";
  const encoded = /filename\*\s*=\s*UTF-8''([^;]+)/i.exec(header);
  if (encoded) {
    try { return decodeURIComponent(encoded[1].trim().replace(/^"|"$/g, "")); } catch { /* 编码异常时退回普通文件名 */ }
  }
  const plain = /filename\s*=\s*"([^"]+)"/i.exec(header) ?? /filename\s*=\s*([^;]+)/i.exec(header);
  return plain ? plain[1].trim() : "";
}

/** 带登录令牌下载二进制文件（如 Excel 导出），返回文件内容、文件名与响应头；出错时抛出与 apiRequest 一致的错误。 */
export async function apiDownload(path: string): Promise<{ blob: Blob; fileName: string; headers: Headers }> {
  const token = localStorage.getItem("qf_token");
  const response = await fetch(`${API_BASE}${path}`, {
    headers: token ? { Authorization: `Bearer ${token}` } : {}
  });
  if (!response.ok) {
    handleUnauthorized(response);
    throw await toRequestError(response);
  }
  return {
    blob: await response.blob(),
    fileName: fileNameFromDisposition(response.headers.get("Content-Disposition")),
    headers: response.headers
  };
}

/** 触发浏览器保存 Blob 为本地文件。 */
export function saveBlob(blob: Blob, fileName: string) {
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement("a");
  anchor.href = url;
  anchor.download = fileName;
  anchor.style.display = "none";
  document.body.appendChild(anchor);
  anchor.click();
  anchor.remove();
  URL.revokeObjectURL(url);
}

export function apiUrl(path: string): string {
  return `${API_BASE}${path}`;
}

// 把查询参数对象转成 querystring，自动跳过空值，避免各页面重复拼 URLSearchParams。
export function toQuery(params: Record<string, unknown> = {}): string {
  const search = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value === undefined || value === null || value === "") return;
    search.set(key, String(value));
  });
  return search.toString();
}
