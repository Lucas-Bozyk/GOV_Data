export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || "http://localhost:5226";

export const HTTP_ERRORS = {
  400: "Requisicao invalida. Confira os campos enviados.",
  401: "Sessao nao autenticada.",
  403: "Acesso negado para esta operacao.",
  404: "Registro ou endpoint nao encontrado.",
  409: "Conflito de dados. Verifique duplicidade ou relacionamento existente.",
  422: "Dados nao puderam ser processados.",
  500: "Erro interno da API."
};

export const endpointGroups = [
  {
    name: "Dashboard",
    endpoints: [
      { key: "dashboardResumo", method: "GET", path: "/api/dashboard/resumo-geral" },
      { key: "dashboardFinanceiro", method: "GET", path: "/api/dashboard/financeiro" },
      { key: "dashboardPessoas", method: "GET", path: "/api/dashboard/pessoas" },
      { key: "dashboardInstituicoes", method: "GET", path: "/api/dashboard/instituicoes" },
      { key: "dashboardAlertas", method: "GET", path: "/api/dashboard/alertas" },
      { key: "dashboardSecretariaResumo", method: "GET", path: "/api/dashboard/secretarias/{secretariaId}/resumo", params: ["secretariaId"] },
      { key: "dashboardSecretariaFinanceiro", method: "GET", path: "/api/dashboard/secretarias/{secretariaId}/financeiro", params: ["secretariaId"], query: ["ano", "mes", "inicio", "fim"] },
      { key: "dashboardSecretariaAlertas", method: "GET", path: "/api/dashboard/secretarias/{secretariaId}/alertas", params: ["secretariaId"] },
      { key: "dashboardSecretariaContratos", method: "GET", path: "/api/dashboard/secretarias/{secretariaId}/contratos", params: ["secretariaId"] },
      { key: "dashboardSecretariaDespesas", method: "GET", path: "/api/dashboard/secretarias/{secretariaId}/despesas", params: ["secretariaId"], query: ["ano", "mes", "inicio", "fim"] },
      { key: "dashboardSecretariaColaboradores", method: "GET", path: "/api/dashboard/secretarias/{secretariaId}/colaboradores", params: ["secretariaId"], query: ["ativo"] },
      { key: "dashboardColaboradorDetalhe", method: "GET", path: "/api/dashboard/colaboradores/{colaboradorId}", params: ["colaboradorId"] },
      { key: "dashboardPessoaDetalhe", method: "GET", path: "/api/dashboard/pessoas/{pessoaId}", params: ["pessoaId"] },
      { key: "dashboardCidadaoDetalhe", method: "GET", path: "/api/dashboard/cidadaos/{cidadaoId}", params: ["cidadaoId"] }
    ]
  },
  {
    name: "Analytics",
    endpoints: [
      { key: "analyticsGastosMensais", method: "GET", path: "/api/analytics/gastos-mensais" },
      { key: "analyticsGastosPorSecretaria", method: "GET", path: "/api/analytics/gastos-por-secretaria" },
      { key: "analyticsGastosPorSecretariaId", method: "GET", path: "/api/analytics/gastos-por-secretaria/{secretariaId}", params: ["secretariaId"] },
      { key: "analyticsMaioresGastos", method: "GET", path: "/api/analytics/maiores-gastos", query: ["top"] },
      { key: "analyticsMenoresGastos", method: "GET", path: "/api/analytics/menores-gastos", query: ["top"] },
      { key: "analyticsRankingSecretarias", method: "GET", path: "/api/analytics/ranking-secretarias", query: ["ano"] },
      { key: "analyticsTendencias", method: "GET", path: "/api/analytics/tendencias" },
      { key: "analyticsComparativoPeriodos", method: "GET", path: "/api/analytics/comparativo-periodos", query: ["ano1", "ano2"] },
      { key: "analyticsAnomalias", method: "GET", path: "/api/analytics/anomalias" },
      { key: "analyticsAnomaliasSecretaria", method: "GET", path: "/api/analytics/anomalias/{secretariaId}", params: ["secretariaId"] }
    ]
  },
  {
    name: "Alertas e IA",
    endpoints: [
      { key: "alertasGastosExcedidos", method: "GET", path: "/api/alertas/gastos-excedidos" },
      { key: "alertasAnomalias", method: "GET", path: "/api/alertas/anomalias" },
      { key: "alertasOrcamentoLimite", method: "GET", path: "/api/alertas/orcamento-limite" },
      { key: "aiGastosPorSecretaria", method: "GET", path: "/api/ai/gastos/por-secretaria" },
      { key: "aiGastosComparativo", method: "GET", path: "/api/ai/gastos/comparativo" },
      { key: "aiAnomalias", method: "GET", path: "/api/ai/anomalias" },
      { key: "aiResumoFinanceiro", method: "GET", path: "/api/ai/resumo-financeiro" },
      { key: "aiIndicadores", method: "GET", path: "/api/ai/indicadores" }
    ]
  }
];

const field = (name, label, type = "text", options = {}) => ({ name, label, type, ...options });
const required = true;

export const resourceDefinitions = [
  {
    key: "secretarias",
    title: "Secretarias",
    description: "Cadastro de secretarias municipais.",
    basePath: "/api/secretarias",
    methods: ["GET", "POST", "PUT", "DELETE"],
    idField: "id",
    columns: ["id", "nome", "codigo", "responsavel", "ativo"],
    fields: [
      field("nome", "Nome", "text", { required }),
      field("codigo", "Codigo", "text", { required }),
      field("responsavel", "Responsavel"),
      field("ativo", "Ativo", "checkbox", { defaultValue: true })
    ]
  },
  {
    key: "categorias",
    title: "Categorias",
    basePath: "/api/categorias",
    methods: ["GET", "POST", "PUT", "DELETE"],
    idField: "id",
    columns: ["id", "nome", "tipo"],
    fields: [field("nome", "Nome", "text", { required }), field("tipo", "Tipo")]
  },
  {
    key: "enderecos",
    title: "Enderecos",
    basePath: "/api/enderecos",
    methods: ["GET", "POST", "PUT", "DELETE"],
    idField: "id",
    columns: ["id", "logradouro", "numero", "bairro", "cidade", "estado", "cep"],
    fields: [
      field("logradouro", "Logradouro", "text", { required }),
      field("numero", "Numero"),
      field("bairro", "Bairro"),
      field("cidade", "Cidade", "text", { required }),
      field("estado", "UF", "text", { required, minLength: 2, maxLength: 2 }),
      field("cep", "CEP")
    ]
  },
  {
    key: "pessoas",
    title: "Pessoas",
    basePath: "/api/pessoas",
    methods: ["GET", "POST", "PUT", "DELETE"],
    extraReads: [{ label: "Buscar por CPF", path: "/api/pessoas/cpf/{cpf}", params: ["cpf"] }],
    idField: "id",
    columns: ["id", "nome", "cpf", "telefone", "email", "tipoPessoa"],
    fields: [
      field("nome", "Nome", "text", { required }),
      field("cpf", "CPF", "text", { required }),
      field("dataNascimento", "Data de nascimento", "date"),
      field("sexo", "Sexo", "select", { options: ["", "M", "F"] }),
      field("telefone", "Telefone"),
      field("email", "Email", "email"),
      field("enderecoId", "Endereco ID", "number"),
      field("tipoPessoa", "Tipo de pessoa", "select", { required, options: ["cidadao", "colaborador"] })
    ]
  },
  {
    key: "colaboradores",
    title: "Colaboradores",
    basePath: "/api/colaboradores",
    methods: ["GET", "POST", "PUT", "DELETE"],
    extraReads: [
      { label: "Ativos", path: "/api/colaboradores/ativos" },
      { label: "Por secretaria", path: "/api/colaboradores/por-secretaria/{secretariaId}", params: ["secretariaId"] }
    ],
    idField: "id",
    columns: ["id", "pessoa.nome", "secretaria.nome", "cargo", "tipoVinculo", "ativo"],
    fields: [
      field("pessoaId", "Pessoa ID", "number", { required }),
      field("secretariaId", "Secretaria ID", "number", { required }),
      field("cargo", "Cargo"),
      field("tipoVinculo", "Tipo de vinculo"),
      field("dataAdmissao", "Data de admissao", "date"),
      field("salario", "Salario", "number"),
      field("ativo", "Ativo", "checkbox", { defaultValue: true })
    ]
  },
  {
    key: "cidadaos",
    title: "Cidadaos",
    basePath: "/api/cidadaos",
    methods: ["GET", "POST", "PUT", "DELETE"],
    idField: "id",
    columns: ["id", "pessoa.nome", "nis", "susNumero", "situacao"],
    fields: [
      field("pessoaId", "Pessoa ID", "number", { required }),
      field("nis", "NIS"),
      field("susNumero", "Numero SUS"),
      field("situacao", "Situacao")
    ]
  },
  {
    key: "instituicoes",
    title: "Instituicoes",
    basePath: "/api/instituicoes",
    methods: ["GET", "POST", "PUT", "DELETE"],
    extraReads: [
      { label: "Ativas", path: "/api/instituicoes/ativas" },
      { label: "Por secretaria", path: "/api/instituicoes/por-secretaria/{secretariaId}", params: ["secretariaId"] },
      { label: "Secretarias vinculadas", path: "/api/instituicoes/{id}/secretarias", params: ["id"] }
    ],
    idField: "id",
    columns: ["id", "nome", "razaoSocial", "cnpj", "tipo.nome", "ativo"],
    fields: [
      field("nome", "Nome", "text", { required }),
      field("razaoSocial", "Razao social"),
      field("cnpj", "CNPJ", "text", { required }),
      field("tipoId", "Tipo ID", "number"),
      field("telefone", "Telefone"),
      field("email", "Email", "email"),
      field("enderecoId", "Endereco ID", "number"),
      field("ativo", "Ativo", "checkbox", { defaultValue: true }),
      field("dataCadastro", "Data de cadastro", "date")
    ]
  },
  {
    key: "tiposInstituicao",
    title: "Tipos de instituicao",
    basePath: "/api/instituicoes/tipos",
    methods: ["GET", "POST"],
    idField: "id",
    columns: ["id", "nome", "descricao"],
    fields: [field("nome", "Nome", "text", { required }), field("descricao", "Descricao", "textarea")]
  },
  {
    key: "vinculosInstituicao",
    title: "Vinculos instituicao-secretaria",
    basePath: "/api/instituicoes/vinculos",
    methods: ["POST"],
    idField: "id",
    columns: ["id", "instituicaoId", "secretariaId", "tipoRelacao", "ativo"],
    fields: [
      field("instituicaoId", "Instituicao ID", "number", { required }),
      field("secretariaId", "Secretaria ID", "number", { required }),
      field("tipoRelacao", "Tipo de relacao"),
      field("ativo", "Ativo", "checkbox", { defaultValue: true })
    ]
  },
  {
    key: "despesas",
    title: "Despesas",
    basePath: "/api/despesas",
    methods: ["GET", "POST"],
    extraReads: [
      { label: "Por secretaria", path: "/api/despesas/por-secretaria/{secretariaId}", params: ["secretariaId"] },
      { label: "Por periodo", path: "/api/despesas/por-periodo", query: ["inicio", "fim"] }
    ],
    idField: "id",
    columns: ["id", "secretaria.nome", "data", "valor", "categoria.nome", "instituicao.nome", "empenhoNumero"],
    fields: [
      field("secretariaId", "Secretaria ID", "number", { required }),
      field("data", "Data", "date", { required }),
      field("valor", "Valor", "number", { required }),
      field("categoriaId", "Categoria ID", "number"),
      field("instituicaoId", "Instituicao ID", "number"),
      field("descricao", "Descricao", "textarea"),
      field("empenhoNumero", "Empenho")
    ]
  },
  {
    key: "receitas",
    title: "Receitas",
    basePath: "/api/receitas",
    methods: ["GET", "POST"],
    extraReads: [{ label: "Por secretaria", path: "/api/receitas/por-secretaria/{secretariaId}", params: ["secretariaId"] }],
    idField: "id",
    columns: ["id", "secretaria.nome", "data", "valor", "fonte", "descricao"],
    fields: [
      field("secretariaId", "Secretaria ID", "number", { required }),
      field("data", "Data", "date", { required }),
      field("valor", "Valor", "number", { required }),
      field("fonte", "Fonte"),
      field("descricao", "Descricao", "textarea")
    ]
  },
  {
    key: "orcamentos",
    title: "Orcamentos",
    basePath: "/api/orcamentos",
    methods: ["GET", "POST"],
    extraReads: [{ label: "Por ano", path: "/api/orcamentos/{ano}", params: ["ano"] }],
    idField: "id",
    columns: ["id", "secretaria.nome", "ano", "valorAprovado", "valorExecutado"],
    fields: [
      field("secretariaId", "Secretaria ID", "number", { required }),
      field("ano", "Ano", "number", { required }),
      field("valorAprovado", "Valor aprovado", "number", { required }),
      field("valorExecutado", "Valor executado", "number", { defaultValue: 0 })
    ]
  },
  {
    key: "contratos",
    title: "Contratos",
    basePath: "/api/contratos",
    methods: ["GET", "POST"],
    extraReads: [{ label: "Por secretaria", path: "/api/contratos/por-secretaria/{secretariaId}", params: ["secretariaId"] }],
    idField: "id",
    columns: ["id", "secretaria.nome", "instituicao.nome", "valorTotal", "dataInicio", "dataFim"],
    fields: [
      field("secretariaId", "Secretaria ID", "number", { required }),
      field("instituicaoId", "Instituicao ID", "number", { required }),
      field("valorTotal", "Valor total", "number", { required }),
      field("dataInicio", "Data inicio", "date", { required }),
      field("dataFim", "Data fim", "date"),
      field("objeto", "Objeto", "textarea")
    ]
  },
  {
    key: "saudeAtendimentos",
    title: "Atendimentos de saude",
    basePath: "/api/saude/atendimentos",
    methods: ["GET", "POST"],
    extraReads: [
      { label: "Por cidadao", path: "/api/saude/atendimentos/cidadao/{cidadaoId}", params: ["cidadaoId"] },
      { label: "Por periodo", path: "/api/saude/atendimentos/por-periodo", query: ["inicio", "fim"] },
      { label: "Por unidade", path: "/api/saude/atendimentos/por-unidade" }
    ],
    idField: "id",
    columns: ["id", "cidadao.pessoa.nome", "unidade", "data", "tipoAtendimento", "profissional"],
    fields: [
      field("cidadaoId", "Cidadao ID", "number", { required }),
      field("unidade", "Unidade"),
      field("data", "Data", "date", { required }),
      field("tipoAtendimento", "Tipo de atendimento"),
      field("profissional", "Profissional")
    ]
  },
  {
    key: "educacaoMatriculas",
    title: "Matriculas",
    basePath: "/api/educacao/matriculas",
    methods: ["GET", "POST"],
    extraReads: [
      { label: "Por cidadao", path: "/api/educacao/matriculas/cidadao/{cidadaoId}", params: ["cidadaoId"] },
      { label: "Por escola", path: "/api/educacao/matriculas/por-escola" },
      { label: "Por ano", path: "/api/educacao/matriculas/por-ano" }
    ],
    idField: "id",
    columns: ["id", "cidadao.pessoa.nome", "escola", "serie", "ano"],
    fields: [
      field("cidadaoId", "Cidadao ID", "number", { required }),
      field("escola", "Escola"),
      field("serie", "Serie"),
      field("ano", "Ano", "number")
    ]
  },
  {
    key: "assistenciaBeneficios",
    title: "Beneficios",
    basePath: "/api/assistencia/beneficios",
    methods: ["GET", "POST"],
    extraReads: [
      { label: "Ativos", path: "/api/assistencia/beneficios/ativos" },
      { label: "Por cidadao", path: "/api/assistencia/beneficios/cidadao/{cidadaoId}", params: ["cidadaoId"] },
      { label: "Por tipo", path: "/api/assistencia/beneficios/por-tipo" }
    ],
    idField: "id",
    columns: ["id", "cidadao.pessoa.nome", "tipo", "valor", "dataInicio", "dataFim"],
    fields: [
      field("cidadaoId", "Cidadao ID", "number", { required }),
      field("tipo", "Tipo", "text", { required }),
      field("valor", "Valor", "number"),
      field("dataInicio", "Data inicio", "date", { required }),
      field("dataFim", "Data fim", "date")
    ]
  }
];

export const readOnlyCollections = [
  ...endpointGroups.flatMap((group) => group.endpoints),
  ...resourceDefinitions.flatMap((resource) => resource.extraReads || [])
];

export const allEndpoints = [
  ...endpointGroups.flatMap((group) => group.endpoints.map((endpoint) => ({ group: group.name, ...endpoint }))),
  ...resourceDefinitions.flatMap((resource) => {
    const base = [];
    if (resource.methods.includes("GET")) base.push({ group: "CRUD", key: `${resource.key}List`, method: "GET", path: resource.basePath });
    if (resource.methods.includes("POST")) base.push({ group: "CRUD", key: `${resource.key}Create`, method: "POST", path: resource.basePath });
    if (resource.methods.includes("PUT")) base.push({ group: "CRUD", key: `${resource.key}Update`, method: "PUT", path: `${resource.basePath}/{id}`, params: ["id"] });
    if (resource.methods.includes("DELETE")) base.push({ group: "CRUD", key: `${resource.key}Delete`, method: "DELETE", path: `${resource.basePath}/{id}`, params: ["id"] });
    return base;
  }),
  ...resourceDefinitions.flatMap((resource) =>
    (resource.extraReads || []).map((endpoint, index) => ({
      group: "Leituras complementares",
      key: `${resource.key}ExtraRead${index + 1}`,
      method: "GET",
      ...endpoint
    }))
  )
];
