import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { Layout, SectionLabel } from "../site-layout.jsx";

const emptyForm = {
  subject: "",
  message: "",
  market: "",
  symbols: "",
  frequency: "",
  dateFrom: "",
  dateTo: "",
  requestedFields: ""
};

const ticketTypeLabels = {
  CustomData: "定制数据",
  Support: "客服咨询"
};

const ticketStatusLabels = {
  Submitted: "待处理",
  InProgress: "处理中",
  Resolved: "已解决",
  Closed: "已关闭"
};

export default function SupportPage({ type }) {
  const { accountEmail, isAuthenticated, signOut } = useAuth();
  const [form, setForm] = useState(emptyForm);
  const [tickets, setTickets] = useState([]);
  const [loadError, setLoadError] = useState("");
  const [submitError, setSubmitError] = useState("");
  const [success, setSuccess] = useState("");
  const [loadingTickets, setLoadingTickets] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const isCustomData = type === "CustomData";

  useEffect(() => {
    if (!isAuthenticated) {
      setTickets([]);
      return;
    }

    setLoadingTickets(true);
    apiRequest("/support-tickets/mine")
      .then((result) => { setTickets(result); setLoadError(""); })
      .catch((error) => {
        if (error.status === 401) {
          signOut();
          setLoadError("登录状态已失效，请重新登录。");
          return;
        }
        setLoadError(error.message);
      })
      .finally(() => setLoadingTickets(false));
  }, [isAuthenticated, signOut]);

  const updateForm = (event) => {
    setForm((current) => ({ ...current, [event.target.name]: event.target.value }));
  };

  const submit = async (event) => {
    event.preventDefault();
    setSubmitting(true);
    setSubmitError("");
    setSuccess("");

    try {
      const payload = Object.fromEntries(
        Object.entries({ ...form, type }).filter(([, value]) => value !== "")
      );
      const ticket = await apiRequest("/support-tickets", {
        method: "POST",
        body: JSON.stringify(payload)
      });
      setTickets((current) => [ticket, ...current]);
      setSuccess(`工单 #${ticket.id} 已提交，可在右侧查看处理状态。`);
      setForm(emptyForm);
    } catch (error) {
      if (error.status === 401) {
        signOut();
        setSubmitError("登录状态已失效，请重新登录。");
      } else {
        setSubmitError(error.message);
      }
    } finally {
      setSubmitting(false);
    }
  };

  return <Layout><main className="page-shell support-shell">
    <div className="page-intro">
      <SectionLabel>{isCustomData ? "CUSTOM DATA REQUEST" : "CUSTOMER SUPPORT"}</SectionLabel>
      <h1>{isCustomData ? "告诉我们你需要什么数据。" : "有什么问题？我们来帮你。"}</h1>
      <p>{isCustomData ? "提交市场、频率和字段需求，客服会通过站内工单跟进。" : "通过站内工单联系客户服务，并在这里查看你的工单记录。"}</p>
    </div>

    <nav className="support-tabs" aria-label="客服服务">
      <Link className={isCustomData ? "support-tab active" : "support-tab"} to="/custom-data">定制数据</Link>
      <Link className={!isCustomData ? "support-tab active" : "support-tab"} to="/support">联系客服</Link>
    </nav>

    <div className="support-grid">
      <section className="support-card">
        <div className="support-card-heading">
          <div><SectionLabel>{isCustomData ? "DATA SPECIFICATION" : "SUPPORT TICKET"}</SectionLabel><h2>{isCustomData ? "提交定制需求" : "提交客服工单"}</h2></div>
          {isAuthenticated && <span className="account-chip">{accountEmail}</span>}
        </div>

        {!isAuthenticated ? <div className="support-login">
          <p>登录后即可提交工单，并在此查看处理状态。</p>
          <Link className="button button-lime" to="/account">登录或注册 <span>↗</span></Link>
        </div> : <form className="support-form" onSubmit={submit}>
          <label>工单主题
            <input name="subject" required minLength="3" maxLength="120" value={form.subject} onChange={updateForm} placeholder={isCustomData ? "例如：申请港股分钟行情数据" : "简要描述你遇到的问题"} />
          </label>

          {isCustomData && <>
            <div className="support-form-row">
              <label>市场 / 品类
                <input name="market" required maxLength="80" value={form.market} onChange={updateForm} placeholder="例如：A 股、港股、期货" />
              </label>
              <label>数据频率
                <select name="frequency" required value={form.frequency} onChange={updateForm}>
                  <option value="">请选择频率</option>
                  <option>日线</option><option>分钟</option><option>Tick</option><option>其他</option>
                </select>
              </label>
            </div>
            <label>证券代码 / 品种
              <textarea name="symbols" maxLength="1000" rows="2" value={form.symbols} onChange={updateForm} placeholder="多个代码可用逗号或换行分隔；不确定时可留空" />
            </label>
            <div className="support-form-row">
              <label>起始日期<input name="dateFrom" type="date" value={form.dateFrom} onChange={updateForm} /></label>
              <label>结束日期<input name="dateTo" type="date" value={form.dateTo} onChange={updateForm} /></label>
            </div>
            <label>需要的字段
              <input name="requestedFields" maxLength="1000" value={form.requestedFields} onChange={updateForm} placeholder="例如：开高低收、成交量、复权因子" />
            </label>
          </>}

          <label>{isCustomData ? "补充说明" : "问题描述"}
            <textarea name="message" required minLength="5" maxLength="4000" rows="5" value={form.message} onChange={updateForm} placeholder={isCustomData ? "请说明使用场景、交付格式或其他数据要求。" : "请描述你需要协助的内容。"} />
          </label>

          {submitError && <div className="inline-error" role="alert">{submitError}</div>}
          {success && <div className="success-message" role="status">{success}</div>}
          <button className="button button-lime" disabled={submitting}>{submitting ? "正在提交…" : "提交工单"} <span>↗</span></button>
          <p className="support-form-note">工单会关联当前登录账户，不需要在内容中重复填写密码等敏感信息。</p>
        </form>}
      </section>

      <aside className="support-aside">
        <section className="support-card contact-card">
          <SectionLabel>CONTACT</SectionLabel>
          <h2>站内联系客服</h2>
          <p>提交工单后，客服可以根据工单内容为你提供帮助。你可在本页查看自己提交的工单和当前状态。</p>
          {!isCustomData && <Link className="text-link" to="/custom-data">申请定制数据 <span>↗</span></Link>}
        </section>
        <section className="support-card ticket-card">
          <div className="ticket-list-heading"><div><SectionLabel>MY TICKETS</SectionLabel><h2>我的工单</h2></div><span>{tickets.length}</span></div>
          {!isAuthenticated ? <p className="ticket-empty">{loadError || "登录后可查看工单记录。"}</p> :
            loadingTickets ? <p className="ticket-empty">正在加载工单…</p> :
              loadError ? <div className="inline-error" role="alert">{loadError}</div> :
                tickets.length === 0 ? <p className="ticket-empty">还没有工单，提交需求后会显示在这里。</p> :
                  <div className="ticket-list">{tickets.map((ticket) => <article className="ticket-item" key={ticket.id}>
                    <div className="ticket-item-top"><span className="market-chip">{ticketTypeLabels[ticket.type] ?? ticket.type}</span><span className="ticket-status">{ticketStatusLabels[ticket.status] ?? ticket.status}</span></div>
                    <h3>#{ticket.id} · {ticket.subject}</h3>
                    <p>{ticket.message}</p>
                    <time dateTime={ticket.createdAtUtc}>{new Date(ticket.createdAtUtc).toLocaleString("zh-CN")}</time>
                  </article>)}</div>}
        </section>
      </aside>
    </div>
  </main></Layout>;
}
