import { act, renderHook } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiDownload, saveBlob } from "../api";
import { useExcelExport } from "./use-excel-export";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiDownload: vi.fn(), saveBlob: vi.fn() };
});

const apiDownloadMock = vi.mocked(apiDownload);
const saveBlobMock = vi.mocked(saveBlob);

function downloaded(fileName: string, headers: Record<string, string> = {}) {
  return { blob: new Blob(["xlsx"]), fileName, headers: new Headers(headers) };
}

describe("useExcelExport", () => {
  beforeEach(() => {
    apiDownloadMock.mockReset();
    saveBlobMock.mockReset();
  });

  it("下载并保存服务端文件名，回调响应头", async () => {
    const onSuccess = vi.fn();
    apiDownloadMock.mockResolvedValue(downloaded("server.xlsx", { "X-Export-Rows": "12" }));
    const { result } = renderHook(() => useExcelExport());

    let ok;
    await act(async () => {
      ok = await result.current.exportFile("/data/x/export", {
        fallbackFileName: "fallback.xlsx", onSuccess
      });
    });

    expect(ok).toBe(true);
    expect(apiDownloadMock).toHaveBeenCalledWith("/data/x/export");
    expect(saveBlobMock).toHaveBeenCalledWith(expect.any(Blob), "server.xlsx");
    expect(onSuccess).toHaveBeenCalledTimes(1);
    expect(onSuccess.mock.calls[0][0].get("X-Export-Rows")).toBe("12");
    expect(result.current.exporting).toBe(false);
  });

  it("服务端没有文件名时退回兜底名", async () => {
    apiDownloadMock.mockResolvedValue(downloaded(""));
    const { result } = renderHook(() => useExcelExport());

    await act(async () => {
      await result.current.exportFile("/admin/orders/export", { fallbackFileName: "订单.xlsx" });
    });

    expect(saveBlobMock).toHaveBeenCalledWith(expect.any(Blob), "订单.xlsx");
  });

  it("失败时把错误交给页面且不保存文件", async () => {
    const error = Object.assign(new Error("boom"), { status: 401 });
    const onError = vi.fn();
    apiDownloadMock.mockRejectedValue(error);
    const { result } = renderHook(() => useExcelExport());

    let ok;
    await act(async () => {
      ok = await result.current.exportFile("/x", { fallbackFileName: "x.xlsx", onError });
    });

    expect(ok).toBe(false);
    expect(onError).toHaveBeenCalledWith(error);
    expect(saveBlobMock).not.toHaveBeenCalled();
    expect(result.current.exporting).toBe(false);
  });

  it("连续点击只发出一次请求", async () => {
    let release;
    apiDownloadMock.mockImplementation(() => new Promise((resolve) => { release = resolve; }));
    const { result } = renderHook(() => useExcelExport());

    let first;
    let second;
    act(() => {
      first = result.current.exportFile("/x", { fallbackFileName: "x.xlsx" });
      second = result.current.exportFile("/x", { fallbackFileName: "x.xlsx" });
    });
    expect(apiDownloadMock).toHaveBeenCalledTimes(1);
    expect(result.current.exporting).toBe(true);

    await act(async () => {
      release(downloaded("x.xlsx"));
      expect(await first).toBe(true);
      expect(await second).toBe(false);
    });
    expect(saveBlobMock).toHaveBeenCalledTimes(1);
    expect(result.current.exporting).toBe(false);
  });
});
