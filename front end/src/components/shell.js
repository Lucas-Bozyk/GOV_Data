import { resourceDefinitions } from "../config/apiCatalog.js";
import { Toast } from "./toast.js";

const nav = [
  { route: "dashboard", label: "Dashboard", icon: "layout-dashboard" },
  { route: "resources", label: "Cadastros", icon: "database" },
  { route: "analytics", label: "Analytics", icon: "chart-no-axes-combined" },
  { route: "endpoints", label: "Endpoints", icon: "network" }
];

export function Shell({ state, content }) {
  return `
    <div class="min-h-screen">
      <aside class="fixed inset-y-0 left-0 z-40 hidden w-72 border-r border-slate-200 bg-white lg:block">
        <div class="flex h-16 items-center border-b border-slate-200 px-5">
          <div class="flex h-9 w-9 items-center justify-center rounded-md bg-brand-700 text-white">
            <i data-lucide="landmark" class="h-5 w-5"></i>
          </div>
          <div class="ml-3">
            <p class="text-sm font-semibold text-slate-950">Gestao Municipal</p>
            <p class="text-xs text-slate-500">Secretarias e servidores</p>
          </div>
        </div>
        <nav class="space-y-1 p-3">
          ${nav.map((item) => navButton(item, state.route)).join("")}
        </nav>
        <div class="border-t border-slate-200 p-3">
          <p class="px-2 text-xs font-semibold uppercase tracking-normal text-slate-500">Recursos</p>
          <div class="mt-2 max-h-[42vh] overflow-y-auto pr-1">
            ${resourceDefinitions.map((resource) => `
              <button data-route="resources" data-resource="${resource.key}" class="flex w-full items-center rounded-md px-2 py-2 text-left text-sm ${state.resourceKey === resource.key && state.route === "resources" ? "bg-brand-50 text-brand-900" : "text-slate-700 hover:bg-slate-100"}">
                ${resource.title}
              </button>
            `).join("")}
          </div>
        </div>
      </aside>
      <main class="lg:pl-72">
        <header class="sticky top-0 z-30 border-b border-slate-200 bg-white/95 backdrop-blur">
          <div class="flex min-h-16 flex-col gap-3 px-4 py-3 md:flex-row md:items-center md:justify-between lg:px-8">
            <div>
              <h1 class="text-lg font-semibold text-slate-950">${titleFor(state.route)}</h1>
              <p class="text-sm text-slate-500">API base: <code>${import.meta.env.VITE_API_BASE_URL || "http://localhost:5226"}</code></p>
            </div>
            <div class="flex flex-wrap gap-2 lg:hidden">
              ${nav.map((item) => navButton(item, state.route, true)).join("")}
            </div>
          </div>
        </header>
        <div class="p-4 lg:p-8">
          ${content}
        </div>
      </main>
      ${Toast(state.toast)}
    </div>
  `;
}

function navButton(item, active, compact = false) {
  return `
    <button data-route="${item.route}" class="flex ${compact ? "h-9" : "w-full"} items-center gap-2 rounded-md px-3 py-2 text-sm font-medium ${active === item.route ? "bg-brand-50 text-brand-900" : "text-slate-700 hover:bg-slate-100"}">
      <i data-lucide="${item.icon}" class="h-4 w-4"></i>
      ${item.label}
    </button>
  `;
}

function titleFor(route) {
  return {
    dashboard: "Dashboard principal",
    resources: "Gestao de dados",
    analytics: "Analytics e alertas",
    endpoints: "Contrato da API"
  }[route] || "Dashboard";
}
