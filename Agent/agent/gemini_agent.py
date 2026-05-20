"""
Módulo do Agente Gemini com Function Calling.

Fluxo:
1. Usuário envia pergunta.
2. O modelo Gemini decide qual tool chamar.
3. O orquestrador executa a tool (chamada HTTP).
4. O resultado é enviado de volta ao modelo.
5. O modelo gera a resposta final em linguagem natural.
"""

import json
from google import genai
from google.genai import types

from config.settings import GEMINI_API_KEY
from services.api_client import ApiClient


# ── DEFINIÇÃO DAS TOOLS ───────────────────────────────────────────────────────

TOOLS_DECLARATION = [
    types.Tool(
        function_declarations=[
            # ANALYTICS
            types.FunctionDeclaration(
                name="get_gastos_mensais",
                description="Retorna os gastos mensais consolidados de todas as secretarias.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_gastos_por_secretaria",
                description="Retorna os gastos agrupados por secretaria. Use quando o usuário perguntar qual secretaria gastou mais ou menos.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_maiores_gastos",
                description="Retorna as secretarias com os maiores gastos registrados.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_menores_gastos",
                description="Retorna as secretarias com os menores gastos registrados.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_ranking_secretarias",
                description="Retorna o ranking completo de secretarias ordenado por volume de gastos.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_anomalias_analytics",
                description="Retorna anomalias financeiras detectadas, como gastos incomuns ou fora do padrão.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_tendencias",
                description="Retorna tendências de gastos ao longo do tempo para análise de evolução financeira.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_comparativo_periodos",
                description="Retorna um comparativo de gastos entre períodos diferentes.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            # DASHBOARD
            types.FunctionDeclaration(
                name="get_dashboard_resumo_geral",
                description="Retorna um resumo geral do sistema: totais de pessoas, gastos, contratos e alertas.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_dashboard_financeiro",
                description="Retorna o painel financeiro consolidado com receitas, despesas e saldo.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_dashboard_alertas",
                description="Retorna os alertas ativos no sistema, como orçamentos excedidos ou anomalias.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            # ALERTAS
            types.FunctionDeclaration(
                name="get_alertas_gastos_excedidos",
                description="Retorna alertas de secretarias que excederam seu orçamento.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_alertas_orcamento_limite",
                description="Retorna alertas de secretarias que estão próximas do limite de orçamento.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            # FINANCEIRO
            types.FunctionDeclaration(
                name="get_despesas",
                description="Retorna todas as despesas registradas no sistema.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_despesas_por_secretaria",
                description="Retorna as despesas de uma secretaria específica. Requer o ID numérico da secretaria.",
                parameters=types.Schema(
                    type=types.Type.OBJECT,
                    properties={
                        "secretaria_id": types.Schema(
                            type=types.Type.INTEGER,
                            description="ID numérico da secretaria.",
                        )
                    },
                    required=["secretaria_id"],
                ),
            ),
            types.FunctionDeclaration(
                name="get_despesas_por_periodo",
                description="Retorna as despesas dentro de um período específico. Use quando o usuário mencionar datas ou meses.",
                parameters=types.Schema(
                    type=types.Type.OBJECT,
                    properties={
                        "inicio": types.Schema(
                            type=types.Type.STRING,
                            description="Data de início no formato YYYY-MM-DD.",
                        ),
                        "fim": types.Schema(
                            type=types.Type.STRING,
                            description="Data de fim no formato YYYY-MM-DD.",
                        ),
                    },
                    required=["inicio", "fim"],
                ),
            ),
            types.FunctionDeclaration(
                name="get_receitas",
                description="Retorna todas as receitas registradas.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_orcamentos",
                description="Retorna informações sobre os orçamentos de todas as secretarias.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_orcamento_por_ano",
                description="Retorna o orçamento de um ano específico.",
                parameters=types.Schema(
                    type=types.Type.OBJECT,
                    properties={
                        "ano": types.Schema(
                            type=types.Type.INTEGER,
                            description="Ano do orçamento (ex: 2024).",
                        )
                    },
                    required=["ano"],
                ),
            ),
            # SECRETARIAS / PESSOAS
            types.FunctionDeclaration(
                name="get_secretarias",
                description="Retorna a lista de todas as secretarias do município.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_colaboradores_ativos",
                description="Retorna todos os colaboradores ativos no município.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            # SETORES
            types.FunctionDeclaration(
                name="get_atendimentos_saude",
                description="Retorna os atendimentos de saúde realizados.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_matriculas_educacao",
                description="Retorna os dados de matrículas escolares.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_beneficios_ativos",
                description="Retorna os benefícios de assistência social atualmente ativos.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            # AI ENDPOINTS
            types.FunctionDeclaration(
                name="get_ai_gastos_por_secretaria",
                description="Retorna dados de gastos por secretaria enriquecidos e prontos para análise de IA.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_ai_resumo_financeiro",
                description="Retorna um resumo financeiro completo gerado pela IA da própria API.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_ai_anomalias",
                description="Retorna anomalias detectadas pelo módulo de IA da API.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
            types.FunctionDeclaration(
                name="get_ai_indicadores",
                description="Retorna indicadores-chave de desempenho calculados pela IA da API.",
                parameters=types.Schema(type=types.Type.OBJECT, properties={}, required=[]),
            ),
        ]
    )
]

SYSTEM_PROMPT = """
Você é um assistente inteligente especializado na gestão pública municipal.
Você tem acesso a dados reais de secretarias, gastos, receitas, contratos e 
indicadores sociais (saúde, educação, assistência social).

Sempre que o usuário fizer uma pergunta, identifique a ferramenta (tool) 
correta para buscar os dados, analise as informações retornadas e responda 
de forma clara, objetiva e em português, com dados precisos.

Se a API retornar um erro de conexão, informe o usuário de forma amigável 
que o servidor local pode estar desligado.
"""


# ── ORQUESTRADOR DE TOOLS ─────────────────────────────────────────────────────

def _executar_tool(nome: str, args: dict, client: ApiClient) -> str:
    """Mapeia o nome da tool chamada pelo Gemini para o método do ApiClient."""

    tool_map = {
        # analytics
        "get_gastos_mensais":           lambda: client.get_gastos_mensais(),
        "get_gastos_por_secretaria":    lambda: client.get_gastos_por_secretaria(),
        "get_maiores_gastos":           lambda: client.get_maiores_gastos(),
        "get_menores_gastos":           lambda: client.get_menores_gastos(),
        "get_ranking_secretarias":      lambda: client.get_ranking_secretarias(),
        "get_anomalias_analytics":      lambda: client.get_anomalias_analytics(),
        "get_tendencias":               lambda: client.get_tendencias(),
        "get_comparativo_periodos":     lambda: client.get_comparativo_periodos(),
        # dashboard
        "get_dashboard_resumo_geral":   lambda: client.get_dashboard_resumo_geral(),
        "get_dashboard_financeiro":     lambda: client.get_dashboard_financeiro(),
        "get_dashboard_alertas":        lambda: client.get_dashboard_alertas(),
        # alertas
        "get_alertas_gastos_excedidos": lambda: client.get_alertas_gastos_excedidos(),
        "get_alertas_orcamento_limite": lambda: client.get_alertas_orcamento_limite(),
        # financeiro
        "get_despesas":                 lambda: client.get_despesas(),
        "get_despesas_por_secretaria":  lambda: client.get_despesas_por_secretaria(args["secretaria_id"]),
        "get_despesas_por_periodo":     lambda: client.get_despesas_por_periodo(args["inicio"], args["fim"]),
        "get_receitas":                 lambda: client.get_receitas(),
        "get_orcamentos":               lambda: client.get_orcamentos(),
        "get_orcamento_por_ano":        lambda: client.get_orcamento_por_ano(args["ano"]),
        # secretarias / pessoas
        "get_secretarias":              lambda: client.get_secretarias(),
        "get_colaboradores_ativos":     lambda: client.get_colaboradores_ativos(),
        # setores
        "get_atendimentos_saude":       lambda: client.get_atendimentos_saude(),
        "get_matriculas_educacao":      lambda: client.get_matriculas_educacao(),
        "get_beneficios_ativos":        lambda: client.get_beneficios_ativos(),
        # ai
        "get_ai_gastos_por_secretaria": lambda: client.get_ai_gastos_por_secretaria(),
        "get_ai_resumo_financeiro":     lambda: client.get_ai_resumo_financeiro(),
        "get_ai_anomalias":             lambda: client.get_ai_anomalias(),
        "get_ai_indicadores":           lambda: client.get_ai_indicadores(),
    }

    fn = tool_map.get(nome)
    if fn is None:
        return json.dumps({"erro": f"Tool desconhecida: {nome}"})

    resultado = fn()
    return json.dumps(resultado, ensure_ascii=False, default=str)


# ── CLASSE DO AGENTE ──────────────────────────────────────────────────────────

class AgenteSecretarias:
    def __init__(self):
        
        self.gemini = genai.Client(api_key=GEMINI_API_KEY)
        self.api_client = ApiClient()
        self.historico: list[types.Content] = []
        self.model = "models/gemini-2.5-flash"

        #print("=== MODELOS DISPONÍVEIS ===")
        #for m in self.gemini.models.list():
        #    print(m.name)

    def perguntar(self, pergunta: str) -> str:
        """
        Processa a pergunta do usuário e retorna a resposta final em linguagem natural.
        Suporta múltiplos turnos de function calling.
        """
        # Adiciona a mensagem do usuário ao histórico
        self.historico.append(
            types.Content(role="user", parts=[types.Part(text=pergunta)])
        )

        while True:
            # Chama o modelo
            response = self.gemini.models.generate_content(
                model=self.model,
                contents=self.historico,
                config=types.GenerateContentConfig(
                    system_instruction=SYSTEM_PROMPT,
                    tools=TOOLS_DECLARATION,
                    temperature=0.2,
                ),
            )

            candidate = response.candidates[0]
            content = candidate.content

            # Adiciona a resposta do modelo ao histórico
            self.historico.append(content)

            # Verifica se há function calls
            function_calls = [
                part for part in content.parts if part.function_call is not None
            ]

            if not function_calls:
                # Sem function calls → resposta de texto final
                texto = "".join(
                    part.text for part in content.parts if part.text is not None
                )
                return texto.strip()

            # Executa todas as function calls e coleta os resultados
            resultados_parts = []
            for part in function_calls:
                fc = part.function_call
                nome = fc.name
                args = dict(fc.args) if fc.args else {}

                print(f"  [tool] Chamando: {nome}({args})")
                resultado_str = _executar_tool(nome, args, self.api_client)

                resultados_parts.append(
                    types.Part(
                        function_response=types.FunctionResponse(
                            name=nome,
                            response={"result": resultado_str},
                        )
                    )
                )

            # Adiciona os resultados das tools ao histórico para o próximo turno
            self.historico.append(
                types.Content(role="tool", parts=resultados_parts)
            )

    def limpar_historico(self):
        """Reinicia a conversa."""
        self.historico = []
