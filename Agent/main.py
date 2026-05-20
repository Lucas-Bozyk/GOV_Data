"""
Ponto de entrada da aplicação.

Executa um loop interativo de CLI onde o usuário pode fazer perguntas
em linguagem natural sobre as secretarias e o sistema as responde
com dados reais da API C# local, interpretados pelo Gemini.
"""

from agent.gemini_agent import AgenteSecretarias

BANNER = """
╔══════════════════════════════════════════════════════════════════╗
║         🏛️  Agente de Secretarias Municipais  🏛️                ║
║                  Powered by Google Gemini                        ║
╠══════════════════════════════════════════════════════════════════╣
║  Comandos:                                                       ║
║    • Digite sua pergunta e pressione ENTER                       ║
║    • 'limpar'  → reinicia o histórico da conversa                ║
║    • 'sair'    → encerra o programa                              ║
╚══════════════════════════════════════════════════════════════════╝

  Exemplos de perguntas:
    ▸ "Qual secretaria gastou mais este mês?"
    ▸ "Existe alguma anomalia nos gastos?"
    ▸ "Me dá um resumo financeiro geral."
    ▸ "Quais alertas estão ativos?"
    ▸ "Mostre o ranking de secretarias por gastos."
    ▸ "Quais despesas foram registradas entre 2024-01-01 e 2024-03-31?"
"""


def main():
    print(BANNER)
    agente = AgenteSecretarias()

    while True:
        try:
            pergunta = input("Você: ").strip()
        except (KeyboardInterrupt, EOFError):
            print("\n\nAté logo!")
            break

        if not pergunta:
            continue

        if pergunta.lower() == "sair":
            print("Até logo!")
            break

        if pergunta.lower() == "limpar":
            agente.limpar_historico()
            print("[Sistema] Histórico da conversa reiniciado.\n")
            continue

        print("Agente: Processando...\n")
        try:
            resposta = agente.perguntar(pergunta)
            print(f"Agente: {resposta}\n")
        except Exception as e:
            print(f"[Erro] Algo deu errado: {e}\n")




if __name__ == "__main__":
    main()
