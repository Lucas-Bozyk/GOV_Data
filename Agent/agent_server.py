"""
Servidor HTTP para o Agente Gemini.
Expõe o agente como API REST para ser consumido pelo frontend.

Instalar dependências:  pip install fastapi uvicorn
Executar:               uvicorn agent_server:app --port 8765 --reload
"""

import sys
import os

# Garante que os módulos do agente sejam encontrados
sys.path.insert(0, os.path.dirname(__file__))

from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel

from agent.gemini_agent import AgenteSecretarias

app = FastAPI(title="Agente Secretarias API", version="1.0.0")

# CORS – permite chamadas do frontend
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)

# Instância única do agente (mantém histórico de sessão simples)
agente = AgenteSecretarias()


class ChatRequest(BaseModel):
    mensagem: str


class ChatResponse(BaseModel):
    resposta: str


@app.post("/chat", response_model=ChatResponse)
async def chat(req: ChatRequest):
    """Envia uma mensagem ao agente e retorna a resposta em linguagem natural."""
    try:
        resposta = agente.perguntar(req.mensagem)
        return ChatResponse(resposta=resposta)
    except Exception as e:
        return ChatResponse(resposta=f"[Erro] {str(e)}")


@app.post("/limpar")
async def limpar_historico():
    """Reinicia o histórico de conversa do agente."""
    agente.limpar_historico()
    return {"status": "ok", "mensagem": "Histórico reiniciado."}


@app.get("/health")
async def health():
    return {"status": "ok", "agente": "AgenteSecretarias"}
