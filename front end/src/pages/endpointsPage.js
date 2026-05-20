import { allEndpoints, endpointGroups, resourceDefinitions } from "../config/apiCatalog.js";

export function EndpointsPage(container) {
  const grouped = [...endpointGroups.map((group) => ({ name: group.name, endpoints: group.endpoints })), {
    name: "CRUD",
    endpoints: allEndpoints.filter((endpoint) => endpoint.group === "CRUD")
  }];

  container.innerHTML = `
    <section class="space-y-6">
      <div>
        <h2 class="text-xl font-semibold text-slate-950">Contrato implementado</h2>
        <p class="text-sm text-slate-500">Lista derivada dos controllers e DTOs locais. Autenticacao ainda nao esta configurada na API.</p>
      </div>
      <div class="grid gap-6 xl:grid-cols-[1fr_360px]">
        <div class="space-y-5">
          ${grouped.map((group) => `
            <div class="panel rounded-lg p-4">
              <h3 class="mb-3 text-sm font-semibold text-slate-950">${group.name}</h3>
              <div class="space-y-2">
                ${group.endpoints.map((endpoint) => `
                  <div class="flex items-center gap-3 rounded-md border border-slate-200 p-2 text-sm">
                    <span class="w-16 rounded bg-slate-100 px-2 py-1 text-center text-xs font-semibold">${endpoint.method}</span>
                    <code class="break-all text-slate-700">${endpoint.path}</code>
                  </div>
                `).join("")}
              </div>
            </div>
          `).join("")}
        </div>
        <div class="panel h-fit rounded-lg p-4">
          <h3 class="text-sm font-semibold text-slate-950">Recursos CRUD</h3>
          <div class="mt-3 space-y-3">
            ${resourceDefinitions.map((resource) => `
              <div class="rounded-md border border-slate-200 p-3">
                <p class="text-sm font-medium text-slate-900">${resource.title}</p>
                <p class="mt-1 text-xs text-slate-500">${resource.methods.join(", ")} - ${resource.basePath}</p>
              </div>
            `).join("")}
          </div>
        </div>
      </div>
    </section>
  `;
}
