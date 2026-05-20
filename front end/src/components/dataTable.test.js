import { describe, expect, it } from "vitest";
import "../test/setup.js";
import { filterRows, sortRows } from "./dataTable.js";

describe("DataTable helpers", () => {
  const rows = [
    { id: 1, nome: "Saude", valor: 20 },
    { id: 2, nome: "Educacao", valor: 10 }
  ];

  it("filters rows by text", () => {
    expect(filterRows(rows, "edu")).toHaveLength(1);
  });

  it("sorts rows by column", () => {
    expect(sortRows(rows, "valor", "asc")[0].nome).toBe("Educacao");
    expect(sortRows(rows, "valor", "desc")[0].nome).toBe("Saude");
  });
});
