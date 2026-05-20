export function LoadingState({ label = "Carregando dados..." } = {}) {
  return `
    <div class="panel flex min-h-40 items-center justify-center rounded-lg p-6 text-sm text-slate-600">
      <span class="mr-3 h-4 w-4 animate-spin rounded-full border-2 border-slate-300 border-t-brand-700"></span>
      ${label}
    </div>
  `;
}

export function EmptyState({ title = "Nenhum registro encontrado", description = "A API retornou uma lista vazia para esta consulta." } = {}) {
  return `
    <div class="panel rounded-lg p-8 text-center">
      <div class="mx-auto mb-3 flex h-10 w-10 items-center justify-center rounded-md bg-slate-100 text-slate-500">
        <i data-lucide="inbox" class="h-5 w-5"></i>
      </div>
      <h3 class="text-sm font-semibold text-slate-900">${title}</h3>
      <p class="mt-1 text-sm text-slate-500">${description}</p>
    </div>
  `;
}

export function ErrorState(error) {
  const status = error?.status ? `HTTP ${error.status}` : "Erro";
  return `
    <div class="rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-800">
      <div class="flex items-start gap-3">
        <i data-lucide="triangle-alert" class="mt-0.5 h-4 w-4"></i>
        <div>
          <p class="font-semibold">${status}</p>
          <p class="mt-1">${error?.message || "Falha inesperada ao consultar a API."}</p>
        </div>
      </div>
    </div>
  `;
}
