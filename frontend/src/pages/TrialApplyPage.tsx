import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { Layout, SectionLabel } from "../site-layout";

export default function TrialApplyPage() {
  const { accountEmail, isAuthenticated } = useAuth();
  const [form, setForm] = useState({ email: "", company: "", purpose: "" });
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");
  const [submitted, setSubmitted] = useState(false);

  useEffect(() => {
    if (isAuthenticated && accountEmail) setForm((current) => ({ ...current, email: accountEmail }));
  }, [isAuthenticated, accountEmail]);

  const update = (event) => setForm((current) => ({ ...current, [event.target.name]: event.target.value }));

  const submit = async (event) => {
    event.preventDefault();
    setSubmitting(true);
    setError("");
    try {
      await apiRequest("/trial-requests", {
        method: "POST",
        body: JSON.stringify(form)
      });
      setSubmitted(true);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Layout>
      <main className="page-shell trial-page">
        <SectionLabel>免费申请 · API 接入</SectionLabel>
        <h1>申请Token</h1>
        <p className="trial-intro">提交申请后，管理员审批通过即签发一个有效期 30 天的 API token，可访问全部数据接口。审批结果将通过邮件联系。</p>

        {submitted ? (
          <div className="trial-result">
            <div className="trial-result-check">✓</div>
            <h2>申请已提交</h2>
            <p>我们已收到 <b>{form.email}</b> 的 Token 申请，管理员审批通过后会将 token 发送到该邮箱。请留意邮件通知。</p>
            <Link className="button button-quiet" to="/">返回首页</Link>
          </div>
        ) : (
          <form className="trial-form" onSubmit={submit}>
            <label>
              <span>邮箱 <em>*</em></span>
              <input type="email" name="email" required maxLength={320} value={form.email} onChange={update}
                placeholder="用于接收 API token" />
            </label>
            <label>
              <span>公司 / 团队</span>
              <input name="company" maxLength={200} value={form.company} onChange={update}
                placeholder="选填" />
            </label>
            <label>
              <span>用途说明</span>
              <textarea name="purpose" maxLength={1000} rows={5} value={form.purpose} onChange={update}
                placeholder="简单描述你打算用这些数据做什么，便于我们更快审批。" />
            </label>
            {error && <div className="inline-error" role="alert">{error}</div>}
            <button className="button button-lime" disabled={submitting}>
              {submitting ? "正在提交…" : "提交申请"} <span>↗</span>
            </button>
          </form>
        )}
      </main>
    </Layout>
  );
}
