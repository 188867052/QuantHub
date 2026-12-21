import { describe, expect, it } from "vitest";
import { tokenizeSql } from "./sql-highlight";

describe("tokenizeSql", () => {
  it("关键字、类型名与方括号标识符分类正确", () => {
    const tokens = tokenizeSql("CREATE TABLE IF NOT EXISTS [StockManagers] ([TsCode] TEXT NOT NULL, [Lev] TEXT NULL)");
    expect(tokens.filter((t) => t.type === "keyword").map((t) => t.value)).toEqual([
      "CREATE", "TABLE", "IF", "NOT", "EXISTS", "TEXT", "NOT", "NULL", "TEXT", "NULL",
    ]);
    expect(tokens.filter((t) => t.type === "identifier").map((t) => t.value)).toEqual([
      "[StockManagers]", "[TsCode]", "[Lev]",
    ]);
  });

  it("关键字大小写不敏感（与 VS Code 一致）", () => {
    const tokens = tokenizeSql("create index if not exists");
    expect(tokens.filter((t) => t.type === "keyword").map((t) => t.value)).toEqual([
      "create", "index", "if", "not", "exists",
    ]);
  });

  it("字符串、数字与行注释分类正确", () => {
    const tokens = tokenizeSql("DEFAULT 'ab''cd', 123 -- a comment");
    expect(tokens.filter((t) => t.type === "string").map((t) => t.value)).toEqual(["'ab''cd'"]);
    expect(tokens.filter((t) => t.type === "number").map((t) => t.value)).toEqual(["123"]);
    expect(tokens.filter((t) => t.type === "comment").map((t) => t.value)).toEqual(["-- a comment"]);
  });

  it("普通单词与标点保持 plain 且拼接后与原文一致", () => {
    const sql = "CONSTRAINT [PK_X] PRIMARY KEY ([A], [B]);";
    const tokens = tokenizeSql(sql);
    expect(tokens.filter((t) => t.type === "keyword").map((t) => t.value)).toEqual([
      "CONSTRAINT", "PRIMARY", "KEY",
    ]);
    expect(tokens.map((t) => t.value).join("")).toBe(sql);
  });

  it("空行不产生 token", () => {
    expect(tokenizeSql("")).toEqual([]);
  });
});
