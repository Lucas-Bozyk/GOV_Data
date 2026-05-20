import { apiRequest } from "./http.js";

export const Api = {
  get: (path, options) => apiRequest(path, { ...options, method: "GET" }),
  post: (path, body) => apiRequest(path, { method: "POST", body }),
  put: (path, id, body) => apiRequest(`${path}/{id}`, { method: "PUT", params: { id }, body }),
  delete: (path, id) => apiRequest(`${path}/{id}`, { method: "DELETE", params: { id } }),
  endpoint: (endpoint, values = {}) => apiRequest(endpoint.path, {
    method: endpoint.method,
    params: pick(values, endpoint.params),
    query: pick(values, endpoint.query)
  })
};

export function listResource(resource) {
  return Api.get(resource.basePath);
}

export function createResource(resource, values) {
  return Api.post(resource.basePath, values);
}

export function updateResource(resource, id, values) {
  return Api.put(resource.basePath, id, values);
}

export function deleteResource(resource, id) {
  return Api.delete(resource.basePath, id);
}

function pick(values, keys = []) {
  return Object.fromEntries(keys.map((key) => [key, values[key]]));
}
