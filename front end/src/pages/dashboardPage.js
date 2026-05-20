import { Api } from "../services/api.js";
import { ErrorState, LoadingState, EmptyState } from "../components/states.js";
import { formatValue, normalizeList } from "../utils/object.js";

const dashboardCalls = [
  ["resumo", "/api/dashboard/resumo-geral"],
  ["financeiro", "/api/dashboard/financeiro"],
  ["pessoas", "/api/dashboard/pessoas"],
  ["instituicoes", "/api/dashboard/instituicoes"],
  ["alertas", "/api/dashboard/alertas"]
];

export async function DashboardPage(container) {
  container.innerHTML = LoadingState({ label: "Carregando indicadores da dashboard..." });

  const results = await Promise.allSettled(dashboardCalls.map(async ([key, path]) => [key, await Api.get(path)]));
  const data = {};
  const errors = {};

  results.forEach((result, index) => {
    const key = dashboardCalls[index][0];
    if (result.status === "fulfilled") {
      data[result.value[0]] = result.value[1];
      return;
    }
    errors[key] = result.reason;
  });

  if (!Object.keys(data).length) {
    container.innerHTML = ErrorState(Object.values(errors)[0]);
    return;
  }

  container.innerHTML = renderDashboard(data, errors);
}

function renderDashboard(data, errors = {}) {
  const resumo = data.resumo || {};
  const financeiro = data.financeiro || {};
  const alertas = data.alertas || {};
  const porSecretaria = financeiro.porSecretaria || financeiro.PorSecretaria || [];
  const errorCount = Object.keys(errors).length;

  return `
    <section class="space-y-6">
      ${errorCount ? `
        <div class="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-900">
          <div class="flex items-start gap-3">
            <i data-lucide="triangle-alert" class="mt-0.5 h-4 w-4"></i>
            <div>
              <p class="font-semibold">Dashboard parcialmente carregada</p>
              <p class="mt-1">${errorCount} consulta(s) da API falharam. Os cards disponiveis continuam sendo exibidos.</p>
            </div>
          </div>
        </div>
      ` : ""}
      <div class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        ${metric("Secretarias", resumo.totalSecretarias ?? resumo.TotalSecretarias, "landmark")}
        ${metric("Pessoas", resumo.totalPessoas ?? resumo.TotalPessoas, "users")}
        ${metric("Colaboradores ativos", resumo.colaboradoresAtivos ?? resumo.ColaboradoresAtivos, "badge-check")}
        ${metric("Saldo financeiro", financeiro.saldo ?? financeiro.Saldo, "wallet")}
      </div>
      <div class="grid gap-6 xl:grid-cols-[1.4fr_1fr]">
        <div class="panel rounded-lg p-5">
          <div class="mb-4 flex items-center justify-between">
            <h2 class="text-base font-semibold text-slate-950">Financeiro por secretaria</h2>
            <i data-lucide="bar-chart-3" class="h-5 w-5 text-slate-500"></i>
          </div>
          ${errors.financeiro ? sectionError(errors.financeiro) : porSecretaria.length ? table(porSecretaria, ["secretaria", "totalDespesas", "totalReceitas", "saldo"]) : EmptyState({ title: "Sem dados financeiros" })}
        </div>
        <div class="panel rounded-lg p-5">
          <div class="mb-4 flex items-center justify-between">
            <h2 class="text-base font-semibold text-slate-950">Alertas</h2>
            <i data-lucide="bell" class="h-5 w-5 text-slate-500"></i>
          </div>
          ${errors.alertas ? sectionError(errors.alertas) : alertList(alertas)}
        </div>
      </div>
      <div class="grid gap-6 xl:grid-cols-2">
        <div class="panel rounded-lg p-5">
          <h2 class="mb-4 text-base font-semibold text-slate-950">Pessoas</h2>
          ${errors.pessoas ? sectionError(errors.pessoas) : table(data.pessoas?.colaboradoresPorSecretaria || data.pessoas?.ColaboradoresPorSecretaria || [], ["secretaria", "total", "ativos", "inativos"])}
        </div>
        <div class="panel rounded-lg p-5">
          <h2 class="mb-4 text-base font-semibold text-slate-950">Instituicoes por tipo</h2>
          ${errors.instituicoes ? sectionError(errors.instituicoes) : table(data.instituicoes?.porTipo || data.instituicoes?.PorTipo || [], ["tipo", "total", "ativas"])}
        </div>
      </div>
    </section>
  `;
}

function metric(label, value, icon) {
  return `
    <div class="panel rounded-lg p-5">
      <div class="flex items-center justify-between">
        <span class="text-sm text-slate-500">${label}</span>
        <i data-lucide="${icon}" class="h-5 w-5 text-brand-700"></i>
      </div>
      <p class="mt-3 text-2xl font-semibold text-slate-950">${formatValue(value)}</p>
    </div>
  `;
}

function table(rows, columns) {
  if (!rows.length) return EmptyState({ title: "Sem registros", description: "Nao ha dados para esta secao." });
  return `
    <div class="overflow-x-auto">
      <table class="min-w-full text-sm">
        <thead class="table-head"><tr>${columns.map((c) => `<th class="px-3 py-2">${c}</th>`).join("")}</tr></thead>
        <tbody class="divide-y divide-slate-100">
          ${rows.slice(0, 8).map((row) => `<tr>${columns.map((c) => `<td class="px-3 py-2">${formatValue(row[c] ?? row[toPascal(c)])}</td>`).join("")}</tr>`).join("")}
        </tbody>
      </table>
    </div>
  `;
}

function alertList(alertas) {
  const excedidos = normalizeList(alertas.orcamentosExcedidos || alertas.OrcamentosExcedidos);
  const limite = normalizeList(alertas.proximosDoLimite || alertas.ProximosDoLimite);
  const anomalias = normalizeList(alertas.ultimasAnomalias || alertas.UltimasAnomalias);
  const rows = [
    ...excedidos.map((x) => ({ tipo: "Orcamento excedido", ...x })),
    ...limite.map((x) => ({ tipo: "Proximo do limite", ...x })),
    ...anomalias.map((x) => ({ tipo: "Anomalia", ...x }))
  ].filter((row) => row && Object.keys(row).length > 1);

  if (!rows.length) return EmptyState({ title: "Sem alertas ativos", description: "Nao ha alertas retornados pela API." });
  return `
    <div class="space-y-3">
      ${rows.slice(0, 6).map((row) => `
        <div class="rounded-md border border-amber-200 bg-amber-50 p-3 text-sm text-amber-900">
          <p class="font-semibold">${row.tipo}</p>
          <p class="mt-1">${formatValue(row.secretaria || row.Secretaria)} ${row.ano || row.Ano ? `- ${row.ano || row.Ano}` : ""}</p>
        </div>
      `).join("")}
    </div>
  `;
}

function sectionError(error) {
  const status = error?.status ? `HTTP ${error.status}` : "Erro";
  return `
    <div class="rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800">
      <p class="font-semibold">${status}</p>
      <p class="mt-1">${error?.message || "Falha ao carregar esta secao."}</p>
    </div>
  `;
}

function toPascal(value) {
  return value.replace(/^./, (x) => x.toUpperCase());
}
