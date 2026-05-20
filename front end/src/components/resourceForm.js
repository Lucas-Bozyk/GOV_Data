import { validateFields } from "../utils/validation.js";
import { toNumberOrNull } from "../utils/object.js";

export function ResourceForm({ resource, values = {}, errors = {}, mode = "create" }) {
  return `
    <form data-testid="resource-form" class="panel rounded-lg p-4" novalidate>
      <div class="mb-4 flex items-center justify-between">
        <div>
          <h3 class="text-sm font-semibold text-slate-900">${mode === "edit" ? "Editar" : "Novo"} ${resource.title}</h3>
          <p class="text-xs text-slate-500">Campos seguem o DTO da API.</p>
        </div>
        <button type="button" class="btn" data-action="cancel-form">
          <i data-lucide="x" class="h-4 w-4"></i>
          Fechar
        </button>
      </div>
      <div class="grid gap-4 md:grid-cols-2">
        ${resource.fields.map((item) => renderField(item, values[item.name], errors[item.name])).join("")}
      </div>
      <div class="mt-5 flex justify-end gap-2">
        <button type="button" class="btn" data-action="cancel-form">Cancelar</button>
        <button type="submit" class="btn btn-primary">
          <i data-lucide="save" class="h-4 w-4"></i>
          Salvar
        </button>
      </div>
    </form>
  `;
}

export function collectFormValues(form, fields) {
  const data = new FormData(form);
  return Object.fromEntries(fields.map((field) => {
    if (field.type === "checkbox") return [field.name, form.elements[field.name]?.checked ?? false];
    const raw = data.get(field.name);
    if (field.type === "number") return [field.name, toNumberOrNull(raw)];
    if (raw === "") return [field.name, null];
    return [field.name, raw];
  }));
}

export { validateFields };

function renderField(field, value, error) {
  const id = `field-${field.name}`;
  const common = `id="${id}" name="${field.name}" data-field="${field.name}"`;
  const current = value ?? field.defaultValue ?? "";
  const required = field.required ? "required" : "";
  const described = error ? `aria-describedby="${id}-error"` : "";

  if (field.type === "textarea") {
    return wrap(field, error, `
      <textarea ${common} ${required} ${described} rows="3" class="input h-auto py-2">${escapeHtml(current)}</textarea>
    `);
  }

  if (field.type === "select") {
    return wrap(field, error, `
      <select ${common} ${required} ${described} class="input">
        ${(field.options || []).map((option) => `<option value="${option}" ${String(current) === String(option) ? "selected" : ""}>${option || "Selecione"}</option>`).join("")}
      </select>
    `);
  }

  if (field.type === "checkbox") {
    return `
      <label class="flex items-center gap-3 rounded-md border border-slate-200 p-3 text-sm">
        <input ${common} type="checkbox" class="h-4 w-4 rounded border-slate-300 text-brand-700" ${current ? "checked" : ""} />
        <span>${field.label}</span>
      </label>
    `;
  }

  return wrap(field, error, `
    <input ${common} ${required} ${described} type="${field.type}" class="input" value="${escapeHtml(current)}" />
  `);
}

function wrap(field, error, input) {
  const id = `field-${field.name}`;
  return `
    <label class="block">
      <span class="label">${field.label}${field.required ? " *" : ""}</span>
      <span class="mt-1 block">${input}</span>
      ${error ? `<span id="${id}-error" class="mt-1 block text-xs text-red-600">${error}</span>` : ""}
    </label>
  `;
}

function escapeHtml(value) {
  return String(value).replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");
}
