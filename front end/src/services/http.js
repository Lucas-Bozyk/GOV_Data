import { API_BASE_URL, HTTP_ERRORS } from "../config/apiCatalog.js";

export class ApiError extends Error {
  constructor(message, { status, payload, url } = {}) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.payload = payload;
    this.url = url;
  }
}

export function buildUrl(path, { params = {}, query = {} } = {}) {
  let resolved = path;
  for (const [key, value] of Object.entries(params)) {
    if (value === undefined || value === null || value === "") {
      throw new ApiError(`Parametro obrigatorio ausente: ${key}`, { status: 400, url: path });
    }
    resolved = resolved.replace(`{${key}}`, encodeURIComponent(value));
  }
  const missingParam = resolved.match(/\{([^}]+)\}/);
  if (missingParam) {
    throw new ApiError(`Parametro obrigatorio ausente: ${missingParam[1]}`, { status: 400, url: path });
  }

  const url = new URL(resolved, API_BASE_URL);
  Object.entries(query)
    .filter(([, value]) => value !== undefined && value !== null && value !== "")
    .forEach(([key, value]) => url.searchParams.set(key, value));

  return url.toString();
}

export async function apiRequest(path, { method = "GET", params, query, body, headers = {} } = {}) {
  const url = buildUrl(path, { params, query });
  let response;
  try {
    response = await fetch(url, {
      method,
      headers: {
        Accept: "application/json",
        ...(body ? { "Content-Type": "application/json" } : {}),
        ...headers
      },
      body: body ? JSON.stringify(body) : undefined
    });
  } catch {
    throw new ApiError(
      "Falha de conexao com a API. Verifique se o backend esta rodando em http://localhost:5226.",
      { status: 0, url }
    );
  }

  if (response.status === 204) return null;

  const contentType = response.headers.get("content-type") || "";
  const payload = contentType.includes("application/json") ? await response.json() : await response.text();

  if (!response.ok) {
    const message = typeof payload === "string"
      ? HTTP_ERRORS[response.status] || `Erro HTTP ${response.status}`
      : payload?.message || payload?.title || HTTP_ERRORS[response.status] || `Erro HTTP ${response.status}`;
    throw new ApiError(message, { status: response.status, payload, url });
  }

  return payload;
}
