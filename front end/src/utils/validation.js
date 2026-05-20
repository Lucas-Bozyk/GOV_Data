export function validateFields(fields, values) {
  const errors = {};

  for (const field of fields) {
    const value = values[field.name];

    if (field.required && (value === "" || value === null || value === undefined)) {
      errors[field.name] = `${field.label} e obrigatorio.`;
      continue;
    }

    if (field.type === "email" && value && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) {
      errors[field.name] = "Informe um email valido.";
    }

    if (field.minLength && value && String(value).length < field.minLength) {
      errors[field.name] = `${field.label} deve ter no minimo ${field.minLength} caracteres.`;
    }

    if (field.maxLength && value && String(value).length > field.maxLength) {
      errors[field.name] = `${field.label} deve ter no maximo ${field.maxLength} caracteres.`;
    }
  }

  return errors;
}
