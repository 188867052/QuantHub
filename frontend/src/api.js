const API_BASE = import.meta.env.VITE_API_BASE_URL ?? "/api";

export async function apiRequest(path, options = {}) {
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
    const body = await response.json().catch(() => null);
    if (response.status === 401 && localStorage.getItem("qf_token")) {
      localStorage.removeItem("qf_token");
      localStorage.removeItem("qf_email");
      window.dispatchEvent(new Event("qf:unauthorized"));
    }
    const error = new Error(body?.message ??
      (response.status === 401 ? "登录状态已失效，请重新登录。" : `请求失败 (${response.status})`));
    error.status = response.status;
    throw error;
  }

  return response.status === 204 ? null : response.json();
}

export function apiUrl(path) {
  return `${API_BASE}${path}`;
}

// 把查询参数对象转成 querystring，自动跳过空值，避免各页面重复拼 URLSearchParams。
export function toQuery(params = {}) {
  const search = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value === undefined || value === null || value === "") return;
    search.set(key, String(value));
  });
  return search.toString();
}

