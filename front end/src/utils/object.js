export function getByPath(value, path) {
  return path.split(".").reduce((current, key) => current?.[key], value);
}

export function formatValue(value) {
  if (value === null || value === undefined || value === "") return "-";
  if (typeof value === "boolean") return value ? "Sim" : "Nao";
  if (typeof value === "number") return value.toLocaleString("pt-BR");
  if (typeof value === "string" && /^\d{4}-\d{2}-\d{2}/.test(value)) {
    const [date] = value.split("T");
    return date.split("-").reverse().join("/");
  }
  if (typeof value === "object") {
    return value.nome || value.name || JSON.stringify(value);
  }
  return String(value);
}

export function normalizeList(payload) {
  if (Array.isArray(payload)) return payload;
  if (!payload || typeof payload !== "object") return [];
  const arrayValue = Object.values(payload).find(Array.isArray);
  return arrayValue || [payload];
}

export function toNumberOrNull(value) {
  if (value === "" || value === null || value === undefined) return null;
  const number = Number(value);
  return Number.isNaN(number) ? null : number;
}
