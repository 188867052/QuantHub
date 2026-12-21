import type { ReactNode } from "react";

/** SQLite DDL 常见关键字与类型名。大小写不敏感，与 VS Code 的 SQL 高亮一致。 */
const SQL_KEYWORDS = new Set([
  "ADD", "ALL", "ALTER", "AND", "AS", "ASC", "AUTOINCREMENT", "BEFORE", "BEGIN",
  "BETWEEN", "BY", "CASCADE", "CASE", "CHECK", "COLLATE", "COLUMN", "COMMIT",
  "CONFLICT", "CONSTRAINT", "CREATE", "CROSS", "DEFAULT", "DELETE", "DESC",
  "DISTINCT", "DROP", "EACH", "ELSE", "END", "EXISTS", "FOREIGN", "FROM", "FULL",
  "IF", "IGNORE", "INDEX", "INNER", "INSERT", "INTO", "IS", "JOIN", "KEY", "LEFT",
  "LIKE", "LIMIT", "MATCH", "NATURAL", "NOT", "NULL", "OF", "OFFSET", "ON", "OR",
  "ORDER", "OUTER", "PRIMARY", "REFERENCES", "REPLACE", "RESTRICT", "RIGHT",
  "ROLLBACK", "ROW", "ROWID", "SELECT", "SET", "TABLE", "TEMP", "TEMPORARY",
  "THEN", "TO", "TRANSACTION", "TRIGGER", "UNION", "UNIQUE", "UPDATE", "USING",
  "VALUES", "VIEW", "WHEN", "WHERE", "WITHOUT",
  "BLOB", "CHAR", "DATE", "DATETIME", "FLOAT", "INT", "INTEGER", "NUMERIC",
  "REAL", "TEXT", "VARCHAR", "BOOLEAN",
]);

export type SqlTokenType = "keyword" | "identifier" | "string" | "number" | "comment" | "plain";

export interface SqlToken {
  type: SqlTokenType;
  value: string;
}

// 方括号标识符 | 字符串 | 行注释 | 数字 | 单词
const TOKEN_RE = /(\[[^\]\n]*\])|('(?:''|[^'\n])*')|(--[^\n]*)|(\b\d+(?:\.\d+)?\b)|([A-Za-z_][A-Za-z0-9_]*)/g;

/** 把一行 SQL 切成带类型的 token，供高亮渲染和测试使用。 */
export function tokenizeSql(sql: string): SqlToken[] {
  const tokens: SqlToken[] = [];
  let last = 0;
  TOKEN_RE.lastIndex = 0;
  for (let match = TOKEN_RE.exec(sql); match !== null; match = TOKEN_RE.exec(sql)) {
    if (match.index > last) tokens.push({ type: "plain", value: sql.slice(last, match.index) });
    const value = match[0];
    let type: SqlTokenType = "plain";
    if (match[1]) type = "identifier";
    else if (match[2]) type = "string";
    else if (match[3]) type = "comment";
    else if (match[4]) type = "number";
    else if (match[5] && SQL_KEYWORDS.has(value.toUpperCase())) type = "keyword";
    tokens.push({ type, value });
    last = match.index + value.length;
  }
  if (last < sql.length) tokens.push({ type: "plain", value: sql.slice(last) });
  return tokens;
}

function renderLine(line: string): ReactNode[] {
  return tokenizeSql(line).map((token, index) =>
    token.type === "plain"
      ? token.value
      : <span key={index} className={`sql-${token.type}`}>{token.value}</span>);
}

/** 带行号的 SQL 代码块，VS Code 风格语法高亮，零外部依赖。 */
export function SqlCode({ sql }: { sql: string }) {
  const lines = sql.split("\n");
  return (
    <pre className="sql-code"><code>
      {lines.map((line, index) => (
        <span className="sql-line" key={index}>
          <span className="sql-line-no" aria-hidden="true">{index + 1}</span>
          <span className="sql-line-text">{renderLine(line)}</span>
        </span>
      ))}
    </code></pre>
  );
}
