import { describe, expect, it, vi } from "vitest";
import "../test/setup.js";
import { apiRequest, buildUrl, ApiError } from "./http.js";

describe("http service", () => {
  it("builds urls with path params and query params", () => {
    const url = buildUrl("/api/despesas/por-secretaria/{secretariaId}", {
      params: { secretariaId: 7 },
      query: { inicio: "2026-01-01", fim: "" }
    });

    expect(url).toContain("/api/despesas/por-secretaria/7");
    expect(url).toContain("inicio=2026-01-01");
    expect(url).not.toContain("fim=");
  });

  it("throws api errors with mapped status", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue({
      ok: false,
      status: 404,
      headers: new Headers({ "content-type": "application/json" }),
      json: async () => ({ title: "Nao encontrado" })
    }));

    await expect(apiRequest("/api/secretarias/999")).rejects.toMatchObject({
      name: "ApiError",
      status: 404,
      message: "Nao encontrado"
    });
  });

  it("uses mapped messages for text errors from developer exception pages", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue({
      ok: false,
      status: 500,
      headers: new Headers({ "content-type": "text/plain" }),
      text: async () => "MySqlConnector.MySqlException: long stack trace"
    }));

    await expect(apiRequest("/api/dashboard/pessoas")).rejects.toMatchObject({
      status: 500,
      message: "Erro interno da API."
    });
  });

  it("throws when required route params are missing", async () => {
    expect(() => buildUrl("/api/pessoas/{id}", { params: {} })).toThrow(ApiError);
  });
});
