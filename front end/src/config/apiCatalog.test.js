import { describe, expect, it } from "vitest";
import "../test/setup.js";
import { allEndpoints, endpointGroups, resourceDefinitions } from "./apiCatalog.js";

describe("api catalog", () => {
  it("does not keep unresolved static endpoint metadata", () => {
    expect(endpointGroups.flatMap((group) => group.endpoints).length).toBeGreaterThan(20);
    expect(resourceDefinitions.length).toBeGreaterThan(10);
    expect(allEndpoints.every((endpoint) => endpoint.method && endpoint.path)).toBe(true);
  });

  it("maps CRUD resources to known API paths", () => {
    const paths = resourceDefinitions.map((resource) => resource.basePath);
    expect(paths).toContain("/api/secretarias");
    expect(paths).toContain("/api/despesas");
    expect(paths).toContain("/api/assistencia/beneficios");
  });
});
