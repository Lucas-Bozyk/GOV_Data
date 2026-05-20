import { resourceDefinitions } from "../config/apiCatalog.js";
import { listResource, createResource, updateResource, deleteResource, Api } from "../services/api.js";
import { DataTable } from "../components/dataTable.js";
import { ResourceForm, collectFormValues, validateFields } from "../components/resourceForm.js";
import { EmptyState, ErrorState, LoadingState } from "../components/states.js";
import { normalizeList } from "../utils/object.js";
import { notify, setState } from "../state/store.js";

const view = {
  rows: [],
  loading: false,
  error: null,
  formOpen: false,
  editing: null,
  errors: {},
  table: { page: 1, pageSize: 10, sortKey: null, sortDirection: "asc", query: "" }
};

export async function ResourcePage(container, state) {
  const resource = resourceDefinitions.find((item) => item.key === state.resourceKey) || resourceDefinitions[0];
  await loadResource(container, resource);
}

async function loadResource(container, resource) {
  view.loading = true;
  render(container, resource);
  try {
    view.rows = resource.methods.includes("GET") ? normalizeList(await listResource(resource)) : [];
    view.error = null;
  } catch (error) {
    view.error = error;
  } finally {
    view.loading = false;
    render(container, resource);
  }
}

function render(container, resource) {
  container.innerHTML = `
    <section class="space-y-5">
      <div class="flex flex-col gap-3 md:flex-row md:items-end md:justify-between">
        <div>
          <h2 class="text-xl font-semibold text-slate-950">${resource.title}</h2>
          <p class="text-sm text-slate-500">${resource.description || "Operacoes conectadas aos endpoints reais da API."}</p>
        </div>
        <div class="flex flex-wrap gap-2">
          ${resource.methods.includes("POST") ? `<button class="btn btn-primary" data-action="new-record"><i data-lucide="plus" class="h-4 w-4"></i>Novo</button>` : ""}
          <button class="btn" data-action="refresh"><i data-lucide="refresh-cw" class="h-4 w-4"></i>Atualizar</button>
        </div>
      </div>
      ${extraReads(resource)}
      ${view.formOpen ? ResourceForm({ resource, values: view.editing || {}, errors: view.errors, mode: view.editing ? "edit" : "create" }) : ""}
      ${view.loading ? LoadingState() : view.error ? ErrorState(view.error) : view.rows.length ? DataTable({ rows: view.rows, columns: resource.columns, ...view.table }) : EmptyState()}
    </section>
  `;
  bind(container, resource);
}

function bind(container, resource) {
  container.querySelector("[data-action='new-record']")?.addEventListener("click", () => {
    view.formOpen = true;
    view.editing = null;
    view.errors = {};
    render(container, resource);
  });

  container.querySelector("[data-action='refresh']")?.addEventListener("click", () => loadResource(container, resource));

  container.querySelector("[data-action='cancel-form']")?.addEventListener("click", () => {
    view.formOpen = false;
    view.errors = {};
    render(container, resource);
  });

  container.querySelector("[data-testid='resource-form']")?.addEventListener("submit", async (event) => {
    event.preventDefault();
    const values = collectFormValues(event.currentTarget, resource.fields);
    const errors = validateFields(resource.fields, values);
    if (Object.keys(errors).length) {
      view.errors = errors;
      render(container, resource);
      return;
    }

    try {
      if (view.editing) await updateResource(resource, view.editing[resource.idField], values);
      else await createResource(resource, values);
      notify("Registro salvo com sucesso.");
      view.formOpen = false;
      view.editing = null;
      await loadResource(container, resource);
    } catch (error) {
      notify(error.message, "error");
    }
  });

  container.querySelectorAll("[data-action='edit-row']").forEach((button) => button.addEventListener("click", () => {
    const row = view.rows.find((item) => String(item[resource.idField]) === button.dataset.id);
    if (!row || !resource.methods.includes("PUT")) {
      notify("Este recurso nao possui endpoint de edicao.", "error");
      return;
    }
    view.editing = row;
    view.formOpen = true;
    view.errors = {};
    render(container, resource);
  }));

  container.querySelectorAll("[data-action='delete-row']").forEach((button) => button.addEventListener("click", async () => {
    if (!resource.methods.includes("DELETE")) {
      notify("Este recurso nao possui endpoint de exclusao.", "error");
      return;
    }
    try {
      await deleteResource(resource, button.dataset.id);
      notify("Registro excluido com sucesso.");
      await loadResource(container, resource);
    } catch (error) {
      notify(error.message, "error");
    }
  }));

  container.querySelector("[data-action='table-search']")?.addEventListener("input", (event) => {
    view.table.query = event.target.value;
    view.table.page = 1;
    render(container, resource);
  });

  container.querySelectorAll("[data-action='sort']").forEach((button) => button.addEventListener("click", () => {
    const key = button.dataset.column;
    view.table.sortDirection = view.table.sortKey === key && view.table.sortDirection === "asc" ? "desc" : "asc";
    view.table.sortKey = key;
    render(container, resource);
  }));

  container.querySelector("[data-action='prev-page']")?.addEventListener("click", () => {
    view.table.page = Math.max(1, view.table.page - 1);
    render(container, resource);
  });

  container.querySelector("[data-action='next-page']")?.addEventListener("click", () => {
    view.table.page += 1;
    render(container, resource);
  });

  container.querySelectorAll("[data-action='select-resource']").forEach((button) => button.addEventListener("click", () => {
    setState({ resourceKey: button.dataset.resource });
  }));

  container.querySelectorAll("[data-action='extra-read']").forEach((button) => button.addEventListener("click", async () => {
    const extra = resource.extraReads[Number(button.dataset.index)];
    const values = {};
    for (const key of [...(extra.params || []), ...(extra.query || [])]) {
      const value = window.prompt(`Informe ${key}`);
      if (value === null) return;
      values[key] = value;
    }
    try {
      view.rows = normalizeList(await Api.endpoint({ method: "GET", path: extra.path, params: extra.params, query: extra.query }, values));
      notify("Consulta executada.");
      render(container, resource);
    } catch (error) {
      notify(error.message, "error");
    }
  }));
}

function extraReads(resource) {
  const resources = `
    <div class="panel flex flex-wrap gap-2 rounded-lg p-3">
      ${resourceDefinitions.map((item) => `<button class="btn h-8" data-action="select-resource" data-resource="${item.key}">${item.title}</button>`).join("")}
    </div>
  `;
  const extra = resource.extraReads?.length
    ? `<div class="flex flex-wrap gap-2">${resource.extraReads.map((item, index) => `<button class="btn" data-action="extra-read" data-index="${index}"><i data-lucide="filter" class="h-4 w-4"></i>${item.label}</button>`).join("")}</div>`
    : "";
  return `${resources}${extra}`;
}
