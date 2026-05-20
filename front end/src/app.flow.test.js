import { describe, expect, it, vi } from "vitest";
import "./test/setup.js";
import { fireEvent, screen, waitFor } from "@testing-library/dom";
import { createApp } from "./app.js";
import { setState } from "./state/store.js";

const fixture = {
  "/api/dashboard/resumo-geral": { totalSecretarias: 2, totalPessoas: 4, colaboradoresAtivos: 1 },
  "/api/dashboard/financeiro": { saldo: 100, porSecretaria: [{ secretaria: "Saude", totalDespesas: 50, totalReceitas: 150, saldo: 100 }] },
  "/api/dashboard/pessoas": { totalPessoas: 4, totalColaboradores: 1, totalCidadaos: 3, colaboradoresPorSecretaria: [], cidadaosPorSituacao: [] },
  "/api/dashboard/instituicoes": { totalInstituicoes: 1, ativas: 1, porTipo: [] },
  "/api/dashboard/alertas": { orcamentosExcedidos: [], proximosDoLimite: [], ultimasAnomalias: [] },
  "/api/secretarias": [{ id: 1, nome: "Saude", codigo: "SAU", ativo: true }]
};

describe("main app flow", () => {
  it("renders dashboard and navigates to resource list", async () => {
    vi.stubGlobal("fetch", vi.fn(async (url) => {
      const path = new URL(url).pathname;
      return {
        ok: true,
        status: 200,
        headers: new Headers({ "content-type": "application/json" }),
        json: async () => fixture[path] ?? []
      };
    }));

    createApp(document.body.appendChild(document.createElement("div")));

    await waitFor(() => expect(screen.getByText("Secretarias")).toBeTruthy());
    fireEvent.click(screen.getAllByRole("button", { name: /Cadastros/ })[0]);

    await waitFor(() => expect(screen.getByText("Gestao de dados")).toBeTruthy());
    expect(await screen.findByText("SAU")).toBeTruthy();
  });

  it("keeps dashboard usable when one dashboard endpoint fails", async () => {
    setState({ route: "dashboard" });

    vi.stubGlobal("fetch", vi.fn(async (url) => {
      const path = new URL(url).pathname;
      if (path === "/api/dashboard/pessoas") {
        return {
          ok: false,
          status: 500,
          headers: new Headers({ "content-type": "text/plain" }),
          text: async () => "MySqlConnector.MySqlException: Table does not exist"
        };
      }

      return {
        ok: true,
        status: 200,
        headers: new Headers({ "content-type": "application/json" }),
        json: async () => fixture[path] ?? []
      };
    }));

    createApp(document.body.appendChild(document.createElement("div")));

    await waitFor(() => expect(screen.getByText("Dashboard parcialmente carregada")).toBeTruthy());
    expect(screen.getByText("Erro interno da API.")).toBeTruthy();
    expect(screen.getByText("Financeiro por secretaria")).toBeTruthy();
  });
});
