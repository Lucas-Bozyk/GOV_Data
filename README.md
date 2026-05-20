# SecretariasApi

Sistema de gestão municipal com:
- API ASP.NET Core (`SecretariasApi`)
- Testes automatizados (`SecretariasApi.Tests`)
- App frontend com Vite/Tailwind (`front end`)
- Agente Python para consumo de endpoints e integração com IA (`Agent`)

## Requisitos

- .NET SDK 9
- MySQL
- Node.js 20+
- Python 3.11+

## Configuração de ambiente

### 1) API (.NET)

Arquivo de exemplo: `SecretariasApi/.env.example`

Defina a variável:

`ConnectionStrings__DefaultConnection=Server=localhost;Database=gestao_secretariasii;User Id=SEU_USUARIO;Password=SUA_SENHA;`

Observação: o ASP.NET Core lê `ConnectionStrings__DefaultConnection` automaticamente.

### 2) Frontend

Arquivo de exemplo: `front end/.env.example`

Defina:

`VITE_API_BASE_URL=http://localhost:5226`

### 3) Agent (Python)

Arquivo de exemplo: `Agent/.env.example`

Defina:

- `GEMINI_API_KEY=...`
- `API_BASE_URL=http://localhost:5226`

## Como rodar

### API

```bash
cd SecretariasApi
dotnet restore
dotnet run
```

### Testes

```bash
dotnet test
```

### Frontend

```bash
cd "front end"
npm install
npm run dev
```

### Agent

```bash
cd Agent
pip install -r requirements.txt
python main.py
```

## Segurança e GitHub

- O projeto agora ignora segredos com `.gitignore` na raiz.
- Nunca versionar arquivos `.env` reais.
- Use apenas os arquivos `.env.example` como template.
- Se alguma chave já foi exposta anteriormente, gere uma nova chave no provedor e revogue a antiga.
