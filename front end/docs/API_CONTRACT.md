# Contrato da API consumido pelo dashboard

Base URL configuravel por `.env`:

```env
VITE_API_BASE_URL=http://localhost:5226
```

Headers enviados nas requisicoes com corpo:

```http
Accept: application/json
Content-Type: application/json
```

Erros tratados pela camada HTTP:

```text
400, 401, 403, 404, 409, 422, 500
```

## Dashboard

```text
GET /api/dashboard/resumo-geral
GET /api/dashboard/financeiro
GET /api/dashboard/pessoas
GET /api/dashboard/instituicoes
GET /api/dashboard/alertas
GET /api/dashboard/secretarias/{secretariaId}/resumo
GET /api/dashboard/secretarias/{secretariaId}/financeiro?ano=&mes=&inicio=&fim=
GET /api/dashboard/secretarias/{secretariaId}/alertas
GET /api/dashboard/secretarias/{secretariaId}/contratos
GET /api/dashboard/secretarias/{secretariaId}/despesas?ano=&mes=&inicio=&fim=
GET /api/dashboard/secretarias/{secretariaId}/colaboradores?ativo=
GET /api/dashboard/colaboradores/{colaboradorId}
GET /api/dashboard/pessoas/{pessoaId}
GET /api/dashboard/cidadaos/{cidadaoId}
```

## CRUD e cadastros

```text
GET    /api/secretarias
GET    /api/secretarias/{id}
POST   /api/secretarias
PUT    /api/secretarias/{id}
DELETE /api/secretarias/{id}

GET    /api/categorias
GET    /api/categorias/{id}
POST   /api/categorias
PUT    /api/categorias/{id}
DELETE /api/categorias/{id}

GET    /api/enderecos
GET    /api/enderecos/{id}
POST   /api/enderecos
PUT    /api/enderecos/{id}
DELETE /api/enderecos/{id}

GET    /api/pessoas
GET    /api/pessoas/{id}
GET    /api/pessoas/cpf/{cpf}
POST   /api/pessoas
PUT    /api/pessoas/{id}
DELETE /api/pessoas/{id}

GET    /api/colaboradores
GET    /api/colaboradores/ativos
GET    /api/colaboradores/{id}
GET    /api/colaboradores/por-secretaria/{secretariaId}
POST   /api/colaboradores
PUT    /api/colaboradores/{id}
DELETE /api/colaboradores/{id}

GET    /api/cidadaos
GET    /api/cidadaos/{id}
POST   /api/cidadaos
PUT    /api/cidadaos/{id}
DELETE /api/cidadaos/{id}

GET    /api/instituicoes
GET    /api/instituicoes/ativas
GET    /api/instituicoes/{id}
GET    /api/instituicoes/por-secretaria/{secretariaId}
POST   /api/instituicoes
PUT    /api/instituicoes/{id}
DELETE /api/instituicoes/{id}
GET    /api/instituicoes/tipos
POST   /api/instituicoes/tipos
GET    /api/instituicoes/{id}/secretarias
POST   /api/instituicoes/vinculos
```

## Financeiro e setores

```text
GET  /api/despesas
GET  /api/despesas/{id}
GET  /api/despesas/por-secretaria/{secretariaId}
GET  /api/despesas/por-periodo?inicio=&fim=
POST /api/despesas

GET  /api/receitas
GET  /api/receitas/por-secretaria/{secretariaId}
POST /api/receitas

GET  /api/orcamentos
GET  /api/orcamentos/{ano}
POST /api/orcamentos

GET  /api/contratos
GET  /api/contratos/{id}
GET  /api/contratos/por-secretaria/{secretariaId}
POST /api/contratos

GET  /api/saude/atendimentos
GET  /api/saude/atendimentos/cidadao/{cidadaoId}
GET  /api/saude/atendimentos/por-periodo?inicio=&fim=
GET  /api/saude/atendimentos/por-unidade
POST /api/saude/atendimentos

GET  /api/educacao/matriculas
GET  /api/educacao/matriculas/cidadao/{cidadaoId}
GET  /api/educacao/matriculas/por-escola
GET  /api/educacao/matriculas/por-ano
POST /api/educacao/matriculas

GET  /api/assistencia/beneficios
GET  /api/assistencia/beneficios/ativos
GET  /api/assistencia/beneficios/cidadao/{cidadaoId}
GET  /api/assistencia/beneficios/por-tipo
POST /api/assistencia/beneficios
```

## Analytics, alertas e IA

```text
GET /api/analytics/gastos-mensais
GET /api/analytics/gastos-por-secretaria
GET /api/analytics/gastos-por-secretaria/{secretariaId}
GET /api/analytics/maiores-gastos?top=
GET /api/analytics/menores-gastos?top=
GET /api/analytics/ranking-secretarias?ano=
GET /api/analytics/tendencias
GET /api/analytics/comparativo-periodos?ano1=&ano2=
GET /api/analytics/anomalias
GET /api/analytics/anomalias/{secretariaId}

GET /api/alertas/gastos-excedidos
GET /api/alertas/anomalias
GET /api/alertas/orcamento-limite

GET /api/ai/gastos/por-secretaria
GET /api/ai/gastos/comparativo
GET /api/ai/anomalias
GET /api/ai/resumo-financeiro
GET /api/ai/indicadores
```

## Ambiguidades atuais

- A API ainda nao tem autenticacao configurada, portanto o frontend nao envia token.
- Alguns recursos financeiros/setoriais possuem `POST`, mas nao possuem `PUT`/`DELETE`.
- Respostas de validacao seguem o comportamento padrao ASP.NET Core quando `ApiController` rejeita modelo invalido.
