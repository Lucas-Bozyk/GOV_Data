import { endpointGroups } from "../config/apiCatalog.js";
import { Api } from "../services/api.js";
import { DataTable } from "../components/dataTable.js";
import { EmptyState, ErrorState, LoadingState } from "../components/states.js";
import { normalizeList } from "../utils/object.js";
import { notify } from "../state/store.js";

let selected = "analyticsRankingSecretarias";
let rows = [];
let loading = false;
let error = null;

export async function AnalyticsPage(container) {
  await run(container);
}

async function run(container, values = {}) {
  const endpoints = endpointGroups.flatMap((group) => group.endpoints);
  const endpoint = endpoints.find((item) => item.key === selected) || endpoints[0];
  loading = true;
  render(container, endpoint, endpoints);

  try {
    const result = await Api.endpoint(endpoint, values);
    rows = normalizeList(result);
    error = null;
  } catch (err) {
    error = err;
  } finally {
    loading = false;
    render(container, endpoint, endpoints);
  }
}

function render(container, endpoint, endpoints) {
  const columns = inferColumns(rows);
  container.innerHTML = `
    <section class="space-y-5">
      <div>
        <h2 class="text-xl font-semibold text-slate-950">Analytics, alertas e IA</h2>
        <p class="text-sm text-slate-500">Consultas somente leitura para rankings, tendencias, alertas e endpoints de apoio a IA.</p>
      </div>
      <div class="panel rounded-lg p-4">
        <div class="grid gap-3 md:grid-cols-[1fr_auto]">
          <select class="input" data-action="select-endpoint">
            ${endpoints.map((item) => `<option value="${item.key}" ${item.key === endpoint.key ? "selected" : ""}>${item.method} ${item.path}</option>`).join("")}
          </select>
          <button class="btn btn-primary" data-action="execute-endpoint"><i data-lucide="play" class="h-4 w-4"></i>Executar</button>
        </div>
        ${renderInputs(endpoint)}
      </div>
      ${loading ? LoadingState() : error ? ErrorState(error) : rows.length ? DataTable({ rows, columns, page: 1, pageSize: 10, query: "" }) : EmptyState()}
    </section>
  `;
  bind(container, endpoints);
}

function bind(container, endpoints) {
  container.querySelector("[data-action='select-endpoint']")?.addEventListener("change", (event) => {
    selected = event.target.value;
    const endpoint = endpoints.find((item) => item.key === selected);
    rows = [];
    error = null;
    render(container, endpoint, endpoints);
  });

  container.querySelector("[data-action='execute-endpoint']")?.addEventListener("click", () => {
    const values = Object.fromEntries([...container.querySelectorAll("[data-param]")].map((input) => [input.dataset.param, input.value]));
    run(container, values).catch((err) => notify(err.message, "error"));
  });
}

function renderInputs(endpoint) {
  const inputs = [...(endpoint.params || []), ...(endpoint.query || [])];
  if (!inputs.length) return "";
  return `
    <div class="mt-4 grid gap-3 md:grid-cols-4">
      ${inputs.map((name) => `
        <label>
          <span class="label">${name}</span>
          <input class="input mt-1" data-param="${name}" placeholder="${name}" />
        </label>
      `).join("")}
    </div>
  `;
}

function inferColumns(data) {
  const first = data[0] || {};
  return Object.keys(first).filter((key) => typeof first[key] !== "object").slice(0, 8);
}
