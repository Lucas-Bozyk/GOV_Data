"""
Cliente HTTP para comunicação com a API C# local.
Cobre os principais endpoints de: analytics, dashboard, alertas,
financeiro, secretarias, colaboradores e saúde/educação/assistência.
"""

import requests
from config.settings import API_BASE_URL


class ApiClient:
    def __init__(self):
        self.base_url = API_BASE_URL.rstrip("/")
        self.session = requests.Session()
        self.session.headers.update({"Accept": "application/json"})

    def _get(self, path: str, params: dict = None) -> dict | list:
        """Executa um GET na API local e retorna o JSON ou erro."""
        url = f"{self.base_url}/{path.lstrip('/')}"
        try:
            response = self.session.get(url, params=params, timeout=10)
            response.raise_for_status()
            return response.json()
        except requests.exceptions.ConnectionError:
            return {"erro": f"Não foi possível conectar à API em {self.base_url}. Verifique se ela está rodando."}
        except requests.exceptions.Timeout:
            return {"erro": "A requisição à API demorou demais (timeout)."}
        except requests.exceptions.HTTPError as e:
            return {"erro": f"Erro HTTP {response.status_code}: {str(e)}"}
        except Exception as e:
            return {"erro": f"Erro inesperado: {str(e)}"}

    # ── ANALYTICS ────────────────────────────────────────────────────────────

    def get_gastos_mensais(self) -> dict | list:
        """Retorna os gastos mensais consolidados."""
        return self._get("/api/analytics/gastos-mensais")

    def get_gastos_por_secretaria(self) -> dict | list:
        """Retorna os gastos agrupados por secretaria."""
        return self._get("/api/analytics/gastos-por-secretaria")

    def get_maiores_gastos(self) -> dict | list:
        """Retorna as secretarias com os maiores gastos."""
        return self._get("/api/analytics/maiores-gastos")

    def get_menores_gastos(self) -> dict | list:
        """Retorna as secretarias com os menores gastos."""
        return self._get("/api/analytics/menores-gastos")

    def get_anomalias_analytics(self) -> dict | list:
        """Retorna anomalias financeiras detectadas."""
        return self._get("/api/analytics/anomalias")

    def get_tendencias(self) -> dict | list:
        """Retorna tendências de gastos ao longo do tempo."""
        return self._get("/api/analytics/tendencias")

    def get_ranking_secretarias(self) -> dict | list:
        """Retorna o ranking de secretarias por gastos."""
        return self._get("/api/analytics/ranking-secretarias")

    def get_comparativo_periodos(self) -> dict | list:
        """Retorna um comparativo de gastos entre períodos."""
        return self._get("/api/analytics/comparativo-periodos")

    # ── DASHBOARD ────────────────────────────────────────────────────────────

    def get_dashboard_resumo_geral(self) -> dict | list:
        """Retorna o resumo geral do dashboard."""
        return self._get("/api/dashboard/resumo-geral")

    def get_dashboard_financeiro(self) -> dict | list:
        """Retorna o painel financeiro do dashboard."""
        return self._get("/api/dashboard/financeiro")

    def get_dashboard_pessoas(self) -> dict | list:
        """Retorna os dados de pessoas no dashboard."""
        return self._get("/api/dashboard/pessoas")

    def get_dashboard_alertas(self) -> dict | list:
        """Retorna os alertas ativos no dashboard."""
        return self._get("/api/dashboard/alertas")

    # ── ALERTAS ──────────────────────────────────────────────────────────────

    def get_alertas_gastos_excedidos(self) -> dict | list:
        """Retorna alertas de gastos que excederam o orçamento."""
        return self._get("/api/alertas/gastos-excedidos")

    def get_alertas_anomalias(self) -> dict | list:
        """Retorna alertas de anomalias financeiras."""
        return self._get("/api/alertas/anomalias")

    def get_alertas_orcamento_limite(self) -> dict | list:
        """Retorna alertas de secretarias no limite do orçamento."""
        return self._get("/api/alertas/orcamento-limite")

    # ── FINANCEIRO ───────────────────────────────────────────────────────────

    def get_despesas(self) -> dict | list:
        """Retorna todas as despesas."""
        return self._get("/api/despesas")

    def get_despesas_por_secretaria(self, secretaria_id: int) -> dict | list:
        """Retorna despesas de uma secretaria específica pelo ID."""
        return self._get(f"/api/despesas/por-secretaria/{secretaria_id}")

    def get_despesas_por_periodo(self, inicio: str, fim: str) -> dict | list:
        """
        Retorna despesas em um período.
        Parâmetros: inicio e fim no formato YYYY-MM-DD.
        """
        return self._get("/api/despesas/por-periodo", params={"inicio": inicio, "fim": fim})

    def get_receitas(self) -> dict | list:
        """Retorna todas as receitas."""
        return self._get("/api/receitas")

    def get_receitas_por_secretaria(self, secretaria_id: int) -> dict | list:
        """Retorna receitas de uma secretaria específica pelo ID."""
        return self._get(f"/api/receitas/por-secretaria/{secretaria_id}")

    def get_contratos(self) -> dict | list:
        """Retorna todos os contratos."""
        return self._get("/api/contratos")

    def get_orcamentos(self) -> dict | list:
        """Retorna todos os orçamentos."""
        return self._get("/api/orcamentos")

    def get_orcamento_por_ano(self, ano: int) -> dict | list:
        """Retorna o orçamento de um ano específico."""
        return self._get(f"/api/orcamentos/{ano}")

    # ── SECRETARIAS E COLABORADORES ──────────────────────────────────────────

    def get_secretarias(self) -> dict | list:
        """Retorna a lista de secretarias."""
        return self._get("/api/secretarias")

    def get_secretaria_por_id(self, secretaria_id: int) -> dict | list:
        """Retorna os detalhes de uma secretaria pelo ID."""
        return self._get(f"/api/secretarias/{secretaria_id}")

    def get_colaboradores_por_secretaria(self, secretaria_id: int) -> dict | list:
        """Retorna os colaboradores de uma secretaria específica."""
        return self._get(f"/api/colaboradores/por-secretaria/{secretaria_id}")

    def get_colaboradores_ativos(self) -> dict | list:
        """Retorna todos os colaboradores ativos."""
        return self._get("/api/colaboradores/ativos")

    # ── SETORES ESPECÍFICOS ───────────────────────────────────────────────────

    def get_atendimentos_saude(self) -> dict | list:
        """Retorna todos os atendimentos de saúde."""
        return self._get("/api/saude/atendimentos")

    def get_matriculas_educacao(self) -> dict | list:
        """Retorna todas as matrículas de educação."""
        return self._get("/api/educacao/matriculas")

    def get_beneficios_assistencia(self) -> dict | list:
        """Retorna todos os benefícios de assistência social."""
        return self._get("/api/assistencia/beneficios")

    def get_beneficios_ativos(self) -> dict | list:
        """Retorna os benefícios de assistência atualmente ativos."""
        return self._get("/api/assistencia/beneficios/ativos")

    # ── AI ENDPOINTS ─────────────────────────────────────────────────────────

    def get_ai_gastos_por_secretaria(self) -> dict | list:
        """Retorna dados de gastos por secretaria otimizados para IA."""
        return self._get("/api/ai/gastos/por-secretaria")

    def get_ai_resumo_financeiro(self) -> dict | list:
        """Retorna resumo financeiro geral otimizado para IA."""
        return self._get("/api/ai/resumo-financeiro")

    def get_ai_anomalias(self) -> dict | list:
        """Retorna anomalias detectadas pela IA."""
        return self._get("/api/ai/anomalias")

    def get_ai_indicadores(self) -> dict | list:
        """Retorna indicadores-chave calculados pela IA."""
        return self._get("/api/ai/indicadores")
