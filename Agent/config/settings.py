import os
from dotenv import load_dotenv

load_dotenv()

GEMINI_API_KEY: str = os.getenv("GEMINI_API_KEY")
API_BASE_URL: str = os.getenv("API_BASE_URL")

if not GEMINI_API_KEY:
    raise ValueError("A variável de ambiente GEMINI_API_KEY não foi definida. Crie um arquivo .env com base no .env.example.")
