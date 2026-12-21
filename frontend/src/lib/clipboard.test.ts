import { afterEach, describe, expect, it, vi } from "vitest";
import { copyText } from "./clipboard";

const writeText = vi.fn();
const execCommand = vi.fn();
const originalExecCommand = document.execCommand;

/** jsdom 没有 execCommand，用 defineProperty 挂一个可控 mock。 */
function mockExecCommand(impl: (...args) => boolean = execCommand) {
  Object.defineProperty(document, "execCommand", { value: impl, configurable: true });
}

function setClipboardApi(value) {
  Object.defineProperty(navigator, "clipboard", { value, configurable: true });
}

afterEach(() => {
  vi.clearAllMocks();
  document.body.innerHTML = "";
  setClipboardApi(undefined);
  Object.defineProperty(document, "execCommand", { value: originalExecCommand, configurable: true });
});

describe("copyText", () => {
  it("Clipboard API 可用时优先使用，不触碰 execCommand", async () => {
    writeText.mockResolvedValue(undefined);
    setClipboardApi({ writeText });
    const execSpy = vi.fn();
    mockExecCommand(execSpy);

    expect(await copyText("qf_abc")).toBe(true);
    expect(writeText).toHaveBeenCalledWith("qf_abc");
    expect(execSpy).not.toHaveBeenCalled();
  });

  it("Clipboard API 不可用（http 非安全上下文）时回退 execCommand", async () => {
    setClipboardApi(undefined);
    execCommand.mockReturnValue(true);
    mockExecCommand();

    expect(await copyText("qf_abc")).toBe(true);
    expect(execCommand).toHaveBeenCalledWith("copy");
    expect(document.querySelector("textarea")).toBeNull();
  });

  it("Clipboard API 抛错时也回退 execCommand", async () => {
    writeText.mockRejectedValue(new Error("denied"));
    setClipboardApi({ writeText });
    execCommand.mockReturnValue(true);
    mockExecCommand();

    expect(await copyText("qf_abc")).toBe(true);
    expect(execCommand).toHaveBeenCalledWith("copy");
  });

  it("execCommand 返回 false 时返回 false 且清理 textarea", async () => {
    setClipboardApi(undefined);
    execCommand.mockReturnValue(false);
    mockExecCommand();

    expect(await copyText("qf_abc")).toBe(false);
    expect(document.querySelector("textarea")).toBeNull();
  });

  it("execCommand 抛错时返回 false 且清理 textarea", async () => {
    setClipboardApi(undefined);
    mockExecCommand(() => { throw new Error("boom"); });

    expect(await copyText("qf_abc")).toBe(false);
    expect(document.querySelector("textarea")).toBeNull();
  });

  it("空值安全：传入 undefined 复制空串不报错", async () => {
    writeText.mockResolvedValue(undefined);
    setClipboardApi({ writeText });

    expect(await copyText(undefined)).toBe(true);
    expect(writeText).toHaveBeenCalledWith("");
  });
});
