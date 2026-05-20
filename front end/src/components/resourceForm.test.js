import { describe, expect, it } from "vitest";
import "../test/setup.js";
import { fireEvent, getByLabelText } from "@testing-library/dom";
import { ResourceForm, collectFormValues, validateFields } from "./resourceForm.js";

const resource = {
  title: "Secretarias",
  fields: [
    { name: "nome", label: "Nome", type: "text", required: true },
    { name: "codigo", label: "Codigo", type: "text", required: true },
    { name: "ativo", label: "Ativo", type: "checkbox", defaultValue: true }
  ]
};

describe("ResourceForm", () => {
  it("collects typed values and checkbox state", () => {
    document.body.innerHTML = ResourceForm({ resource });
    const form = document.querySelector("form");

    fireEvent.input(getByLabelText(document.body, /Nome/), { target: { value: "Saude" } });
    fireEvent.input(getByLabelText(document.body, /Codigo/), { target: { value: "SAU" } });

    expect(collectFormValues(form, resource.fields)).toEqual({
      nome: "Saude",
      codigo: "SAU",
      ativo: true
    });
  });

  it("validates required fields", () => {
    const errors = validateFields(resource.fields, { nome: "", codigo: "", ativo: true });
    expect(errors.nome).toContain("obrigatorio");
    expect(errors.codigo).toContain("obrigatorio");
  });
});
