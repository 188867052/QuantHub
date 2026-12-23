import { memo, useCallback, useEffect, useRef, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "./api";
import { useAuth } from "./app-context";
import { SsoLoginLink } from "./components/sso-login-link";

const kindLabels = { Support: "工单", Order: "订单", OrderAdmin: "新订单", System: "系统" };

const formatTime = (value) =>
  new Date(value).toLocaleString("zh-CN", { month: "2-digit", day: "2-digit", hour: "2-digit", minute: "2-digit" });

// 挂在全站 Header 上：主题切换、账户菜单开关等父级状态变化会重渲染 Header，
// 但通知铃无 props、仅订阅 AuthContext（context 变化会穿透 memo），可安全跳过这些渲染。
const NotificationBell = memo(function NotificationBell() {
  const { isAuthenticated, signOut } = useAuth();
  const [open, setOpen] = useState(false);
  const [items, setItems] = useState([]);
  const [unreadCount, setUnreadCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const rootRef = useRef(null);

  const load = useCallback(async () => {
    if (!isAuthenticated) {
      setItems([]);
      setUnreadCount(0);
      setError("");
      return;
    }

    setLoading(true);
    try {
      const result = await apiRequest("/notifications");
      setItems(result.items);
      setUnreadCount(result.unreadCount);
      setError("");
    } catch (err) {
      if (err.status === 401) {
        signOut();
        return;
      }
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, [isAuthenticated, signOut]);

  useEffect(() => { load(); }, [load]);

  useEffect(() => {
    if (!open) return;
    const onPointerDown = (event) => {
      if (!rootRef.current?.contains(event.target)) setOpen(false);
    };
    const onKeyDown = (event) => {
      if (event.key === "Escape") setOpen(false);
    };
    document.addEventListener("pointerdown", onPointerDown);
    document.addEventListener("keydown", onKeyDown);
    return () => {
      document.removeEventListener("pointerdown", onPointerDown);
      document.removeEventListener("keydown", onKeyDown);
    };
  }, [open]);

  const toggle = () => {
    if (!open) load();
    setOpen(!open);
  };

  const markAllRead = async () => {
    try {
      await apiRequest("/notifications/read-all", { method: "POST" });
      setItems((current) => current.map((item) => ({ ...item, isRead: true })));
      setUnreadCount(0);
    } catch (err) {
      setError(err.message);
    }
  };

  const markRead = (item) => {
    if (item.isRead) return;
    setItems((current) => current.map((entry) => entry.id === item.id ? { ...entry, isRead: true } : entry));
    setUnreadCount((current) => Math.max(0, current - 1));
    apiRequest(`/notifications/${item.id}/read`, { method: "POST" }).catch(() => load());
  };

  const openItem = (item) => {
    markRead(item);
    setOpen(false);
  };

  const itemClass = (item) => item.isRead ? "notification-item" : "notification-item is-unread";

  const renderItem = (item) => {
    const content = <>
      <div className="notification-item-top">
        <span className="market-chip">{kindLabels[item.kind] ?? item.kind}</span>
        {!item.isRead && <i className="notification-dot" aria-hidden="true" />}
      </div>
      <strong>{item.title}</strong>
      <p>{item.message}</p>
      <time dateTime={item.createdAtUtc}>{formatTime(item.createdAtUtc)}</time>
    </>;

    return item.linkUrl
      ? <Link className={itemClass(item)} key={item.id} to={item.linkUrl} onClick={() => openItem(item)}>{content}</Link>
      : <button type="button" className={itemClass(item)} key={item.id} onClick={() => openItem(item)}>{content}</button>;
  };

  return <div className="notification" ref={rootRef}>
    <button
      type="button"
      className="notification-trigger"
      onClick={toggle}
      aria-expanded={open}
      aria-haspopup="true"
      aria-label={unreadCount > 0 ? `通知，${unreadCount} 条未读` : "通知"}
      title="通知"
    >
      <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
        <path d="M18 8.5a6 6 0 1 0-12 0c0 4.2-1.5 5.8-1.5 5.8h15S18 12.7 18 8.5" />
        <path d="M13.7 19a2 2 0 0 1-3.4 0" />
      </svg>
      {unreadCount > 0 && <b className="notification-badge">{unreadCount > 9 ? "9+" : unreadCount}</b>}
    </button>

    {open && <div className="notification-panel" role="dialog" aria-label="通知列表">
      <div className="notification-head">
        <span>通知{unreadCount > 0 ? ` · ${unreadCount} 条未读` : ""}</span>
        {isAuthenticated && unreadCount > 0 && <button type="button" onClick={markAllRead}>全部已读</button>}
      </div>
      {!isAuthenticated ? <p className="notification-empty">登录后可以在这里收到工单与订单通知。<SsoLoginLink className="sso-link-button" onClick={() => setOpen(false)}>去登录 ↗</SsoLoginLink></p> :
        error ? <p className="notification-empty">{error}</p> :
          loading && items.length === 0 ? <p className="notification-empty">正在加载…</p> :
            items.length === 0 ? <p className="notification-empty">暂时没有通知。</p> :
              <div className="notification-list">{items.map(renderItem)}</div>}
    </div>}
  </div>;
});

export default NotificationBell;
