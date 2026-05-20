import { getByPath, formatValue } from "../utils/object.js";

export function DataTable({ rows, columns, sortKey, sortDirection, page, pageSize, query }) {
  const filtered = filterRows(rows, query);
  const sorted = sortRows(filtered, sortKey, sortDirection);
  const pages = Math.max(1, Math.ceil(sorted.length / pageSize));
  const current = Math.min(page, pages);
  const start = (current - 1) * pageSize;
  const visible = sorted.slice(start, start + pageSize);

  return `
    <div class="panel overflow-hidden rounded-lg">
      <div class="flex flex-col gap-3 border-b border-slate-200 p-4 md:flex-row md:items-center md:justify-between">
        <div>
          <p class="text-sm font-medium text-slate-900">${filtered.length} registro(s)</p>
          <p class="text-xs text-slate-500">Busca, ordenacao e paginacao aplicadas no cliente.</p>
        </div>
        <label class="relative block md:w-80">
          <i data-lucide="search" class="absolute left-3 top-2.5 h-4 w-4 text-slate-400"></i>
          <input data-action="table-search" class="input pl-9" placeholder="Buscar na tabela" value="${escapeHtml(query || "")}" />
        </label>
      </div>
      <div class="overflow-x-auto">
        <table class="min-w-full divide-y divide-slate-200 text-sm">
          <thead class="table-head">
            <tr>
              ${columns.map((column) => `
                <th class="whitespace-nowrap px-4 py-3">
                  <button class="inline-flex items-center gap-1" data-action="sort" data-column="${column}">
                    ${labelize(column)}
                    <i data-lucide="${sortKey === column && sortDirection === "desc" ? "arrow-down" : "arrow-up"}" class="h-3.5 w-3.5"></i>
                  </button>
                </th>
              `).join("")}
              <th class="px-4 py-3 text-right">Acoes</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100 bg-white">
            ${visible.map((row) => `
              <tr class="hover:bg-slate-50">
                ${columns.map((column) => `<td class="max-w-72 truncate px-4 py-3 text-slate-700">${escapeHtml(formatValue(getByPath(row, column)))}</td>`).join("")}
                <td class="whitespace-nowrap px-4 py-3 text-right">
                  <button class="btn h-8 px-2" data-action="edit-row" data-id="${row.id ?? row.Id ?? ""}" title="Editar">
                    <i data-lucide="pencil" class="h-4 w-4"></i>
                  </button>
                  <button class="btn h-8 px-2 text-red-700" data-action="delete-row" data-id="${row.id ?? row.Id ?? ""}" title="Excluir">
                    <i data-lucide="trash-2" class="h-4 w-4"></i>
                  </button>
                </td>
              </tr>
            `).join("")}
          </tbody>
        </table>
      </div>
      <div class="flex flex-col gap-3 border-t border-slate-200 p-4 text-sm md:flex-row md:items-center md:justify-between">
        <span class="text-slate-500">Pagina ${current} de ${pages}</span>
        <div class="flex gap-2">
          <button class="btn" data-action="prev-page" ${current <= 1 ? "disabled" : ""}>Anterior</button>
          <button class="btn" data-action="next-page" ${current >= pages ? "disabled" : ""}>Proxima</button>
        </div>
      </div>
    </div>
  `;
}

export function filterRows(rows, query = "") {
  const term = query.trim().toLowerCase();
  if (!term) return rows;
  return rows.filter((row) => JSON.stringify(row).toLowerCase().includes(term));
}

export function sortRows(rows, sortKey, direction = "asc") {
  if (!sortKey) return [...rows];
  return [...rows].sort((a, b) => {
    const va = getByPath(a, sortKey);
    const vb = getByPath(b, sortKey);
    const result = String(va ?? "").localeCompare(String(vb ?? ""), "pt-BR", { numeric: true });
    return direction === "desc" ? -result : result;
  });
}

function labelize(value) {
  return value.split(".").at(-1).replace(/([A-Z])/g, " $1").replace(/^./, (x) => x.toUpperCase());
}

function escapeHtml(value) {
  return String(value)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;");
}
