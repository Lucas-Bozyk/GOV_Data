# Dashboard Gestao de Secretarias

SPA em JavaScript puro com Vite e Tailwind CSS para consumir a API `SecretariasApi`.

## Arquitetura

```text
src/config/apiCatalog.js     Contrato de endpoints, recursos e campos dos formularios
src/services/http.js         Cliente HTTP, variaveis de ambiente e tratamento de erros
src/services/api.js          Operacoes REST reutilizaveis
src/components/              Tabela, formulario, estados, shell e toast
src/pages/                   Dashboard, cadastros, analytics e contrato da API
src/state/store.js           Estado global simples para navegacao/toast
src/test/                    Testes automatizados com Vitest e jsdom
```

## Configuracao

Crie `.env` na pasta `front end`:

```env
VITE_API_BASE_URL=http://localhost:5226
```

Use a URL real em que a API ASP.NET estiver rodando.

## Rodar

```bash
cd "front end"
npm install
npm run dev
```

## Build

```bash
npm run build
```

## Testes

```bash
npm test
```

## Pontos pendentes da API

- Autenticacao/autorizacao ainda nao existem na API.
- Alguns modulos possuem criacao, mas nao edicao/exclusao.
- Filtros server-side de listagens gerais ainda sao limitados; busca, ordenacao e paginacao da tabela sao client-side.

## Melhorias futuras

- Adicionar auth real e permissoes por secretaria.
- Trocar prompts dos filtros extras por formularios dedicados.
- Adicionar cache/invalidacao por recurso.
- Adicionar graficos reais quando houver padrao final de series temporais.
