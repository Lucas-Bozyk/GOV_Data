using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using SecretariasApi.Controllers;

namespace SecretariasApi.Tests;

public class RouteContractTests
{
    [Fact]
    public void All_Controller_Actions_Have_Explicit_Http_Methods()
    {
        var actions = ControllerTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(method => method.ReturnType.Name.Contains("IActionResult") ||
                                 method.ReturnType.Name.Contains("Task")))
            .Where(method => !method.IsSpecialName)
            .ToList();

        Assert.All(actions, action =>
            Assert.NotEmpty(action.GetCustomAttributes<HttpMethodAttribute>()));
    }

    [Fact]
    public void Api_Exposes_All_Expected_Endpoint_Routes()
    {
        var actual = GetRoutes();

        var expected = new[]
        {
            "GET api/ai/gastos/por-secretaria",
            "GET api/ai/gastos/comparativo",
            "GET api/ai/anomalias",
            "GET api/ai/resumo-financeiro",
            "GET api/ai/indicadores",
            "GET api/alertas/gastos-excedidos",
            "GET api/alertas/anomalias",
            "GET api/alertas/orcamento-limite",
            "GET api/analytics/gastos-mensais",
            "GET api/analytics/gastos-por-secretaria",
            "GET api/analytics/gastos-por-secretaria/{secretariaId}",
            "GET api/analytics/maiores-gastos",
            "GET api/analytics/menores-gastos",
            "GET api/analytics/ranking-secretarias",
            "GET api/analytics/tendencias",
            "GET api/analytics/comparativo-periodos",
            "GET api/analytics/anomalias",
            "GET api/analytics/anomalias/{secretariaId}",
            "GET api/assistencia/beneficios",
            "GET api/assistencia/beneficios/ativos",
            "GET api/assistencia/beneficios/cidadao/{cidadaoId}",
            "GET api/assistencia/beneficios/por-tipo",
            "POST api/assistencia/beneficios",
            "GET api/categorias",
            "GET api/categorias/{id}",
            "POST api/categorias",
            "PUT api/categorias/{id}",
            "DELETE api/categorias/{id}",
            "GET api/cidadaos",
            "GET api/cidadaos/{id}",
            "POST api/cidadaos",
            "PUT api/cidadaos/{id}",
            "DELETE api/cidadaos/{id}",
            "GET api/colaboradores",
            "GET api/colaboradores/ativos",
            "GET api/colaboradores/{id}",
            "GET api/colaboradores/por-secretaria/{secretariaId}",
            "POST api/colaboradores",
            "PUT api/colaboradores/{id}",
            "DELETE api/colaboradores/{id}",
            "GET api/dashboard/resumo-geral",
            "GET api/dashboard/financeiro",
            "GET api/dashboard/pessoas",
            "GET api/dashboard/instituicoes",
            "GET api/dashboard/alertas",
            "GET api/dashboard/secretarias/{secretariaId}/resumo",
            "GET api/dashboard/secretarias/{secretariaId}/financeiro",
            "GET api/dashboard/secretarias/{secretariaId}/alertas",
            "GET api/dashboard/secretarias/{secretariaId}/contratos",
            "GET api/dashboard/secretarias/{secretariaId}/despesas",
            "GET api/dashboard/secretarias/{secretariaId}/colaboradores",
            "GET api/dashboard/colaboradores/{colaboradorId}",
            "GET api/dashboard/pessoas/{pessoaId}",
            "GET api/dashboard/cidadaos/{cidadaoId}",
            "GET api/educacao/matriculas",
            "GET api/educacao/matriculas/cidadao/{cidadaoId}",
            "GET api/educacao/matriculas/por-escola",
            "GET api/educacao/matriculas/por-ano",
            "POST api/educacao/matriculas",
            "GET api/enderecos",
            "GET api/enderecos/{id}",
            "POST api/enderecos",
            "PUT api/enderecos/{id}",
            "DELETE api/enderecos/{id}",
            "GET api/despesas",
            "GET api/despesas/{id}",
            "GET api/despesas/por-secretaria/{secretariaId}",
            "GET api/despesas/por-periodo",
            "POST api/despesas",
            "GET api/receitas",
            "GET api/receitas/por-secretaria/{secretariaId}",
            "POST api/receitas",
            "GET api/orcamentos",
            "GET api/orcamentos/{ano}",
            "POST api/orcamentos",
            "GET api/contratos",
            "GET api/contratos/{id}",
            "GET api/contratos/por-secretaria/{secretariaId}",
            "POST api/contratos",
            "GET api/instituicoes",
            "GET api/instituicoes/ativas",
            "GET api/instituicoes/{id}",
            "GET api/instituicoes/por-secretaria/{secretariaId}",
            "POST api/instituicoes",
            "PUT api/instituicoes/{id}",
            "DELETE api/instituicoes/{id}",
            "GET api/instituicoes/tipos",
            "POST api/instituicoes/tipos",
            "GET api/instituicoes/{id}/secretarias",
            "POST api/instituicoes/vinculos",
            "GET api/pessoas",
            "GET api/pessoas/{id}",
            "GET api/pessoas/cpf/{cpf}",
            "POST api/pessoas",
            "PUT api/pessoas/{id}",
            "DELETE api/pessoas/{id}",
            "GET api/saude/atendimentos",
            "GET api/saude/atendimentos/cidadao/{cidadaoId}",
            "GET api/saude/atendimentos/por-periodo",
            "GET api/saude/atendimentos/por-unidade",
            "POST api/saude/atendimentos",
            "GET api/secretarias",
            "GET api/secretarias/{id}",
            "POST api/secretarias",
            "PUT api/secretarias/{id}",
            "DELETE api/secretarias/{id}"
        };

        foreach (var route in expected)
            Assert.Contains(route, actual);
    }

    private static HashSet<string> GetRoutes()
    {
        var routes = new HashSet<string>();

        foreach (var controller in ControllerTypes())
        {
            var prefix = controller.GetCustomAttribute<RouteAttribute>()?.Template ?? "";
            foreach (var method in controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                foreach (var attr in method.GetCustomAttributes<HttpMethodAttribute>())
                {
                    var route = Combine(prefix, attr.Template);
                    foreach (var httpMethod in attr.HttpMethods)
                        routes.Add($"{httpMethod} {route}");
                }
            }
        }

        return routes;
    }

    private static IEnumerable<Type> ControllerTypes()
        => typeof(SecretariaController).Assembly
            .GetTypes()
            .Where(type => type.IsSubclassOf(typeof(ControllerBase)) && !type.IsAbstract);

    private static string Combine(string prefix, string? template)
    {
        var route = string.Join("/", new[] { prefix, template }
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .Select(part => part!.Trim('/')));

        return route.Replace("//", "/");
    }
}
