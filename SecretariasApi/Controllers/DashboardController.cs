using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _service;
    public DashboardController(DashboardService service) => _service = service;

    [HttpGet("resumo-geral")]
    public async Task<IActionResult> GetResumoGeral() => Ok(await _service.GetResumoGeral());

    [HttpGet("financeiro")]
    public async Task<IActionResult> GetFinanceiro() => Ok(await _service.GetFinanceiro());

    [HttpGet("pessoas")]
    public async Task<IActionResult> GetPessoas() => Ok(await _service.GetPessoas());

    [HttpGet("instituicoes")]
    public async Task<IActionResult> GetInstituicoes() => Ok(await _service.GetInstituicoes());

    [HttpGet("alertas")]
    public async Task<IActionResult> GetAlertas() => Ok(await _service.GetAlertas());

    [HttpGet("secretarias/{secretariaId}/resumo")]
    public async Task<IActionResult> GetResumoSecretaria(uint secretariaId)
        => Ok(await _service.GetResumoSecretaria(secretariaId));

    [HttpGet("secretarias/{secretariaId}/financeiro")]
    public async Task<IActionResult> GetFinanceiroSecretaria(
        uint secretariaId,
        [FromQuery] short? ano = null,
        [FromQuery] byte? mes = null,
        [FromQuery] string? inicio = null,
        [FromQuery] string? fim = null)
    {
        var periodo = ParsePeriodo(inicio, fim);
        if (!periodo.Valido) return BadRequest(periodo.Erro);

        return Ok(await _service.GetFinanceiroSecretaria(
            secretariaId,
            ano,
            mes,
            periodo.Inicio,
            periodo.Fim));
    }

    [HttpGet("secretarias/{secretariaId}/alertas")]
    public async Task<IActionResult> GetAlertasSecretaria(uint secretariaId)
        => Ok(await _service.GetAlertasSecretaria(secretariaId));

    [HttpGet("secretarias/{secretariaId}/contratos")]
    public async Task<IActionResult> GetContratosSecretaria(uint secretariaId)
        => Ok(await _service.GetContratosSecretaria(secretariaId));

    [HttpGet("secretarias/{secretariaId}/despesas")]
    public async Task<IActionResult> GetDespesasSecretaria(
        uint secretariaId,
        [FromQuery] short? ano = null,
        [FromQuery] byte? mes = null,
        [FromQuery] string? inicio = null,
        [FromQuery] string? fim = null)
    {
        var periodo = ParsePeriodo(inicio, fim);
        if (!periodo.Valido) return BadRequest(periodo.Erro);

        return Ok(await _service.GetDespesasSecretaria(
            secretariaId,
            ano,
            mes,
            periodo.Inicio,
            periodo.Fim));
    }

    [HttpGet("secretarias/{secretariaId}/colaboradores")]
    public async Task<IActionResult> GetColaboradoresSecretaria(
        uint secretariaId,
        [FromQuery] bool? ativo = null)
        => Ok(await _service.GetColaboradoresSecretaria(secretariaId, ativo));

    [HttpGet("colaboradores/{colaboradorId}")]
    public async Task<IActionResult> GetColaboradorDetalhe(uint colaboradorId)
    {
        var colaborador = await _service.GetColaboradorDetalhe(colaboradorId);
        return colaborador == null ? NotFound() : Ok(colaborador);
    }

    [HttpGet("pessoas/{pessoaId}")]
    public async Task<IActionResult> GetPessoaDetalhe(uint pessoaId)
    {
        var pessoa = await _service.GetPessoaDetalhe(pessoaId);
        return pessoa == null ? NotFound() : Ok(pessoa);
    }

    [HttpGet("cidadaos/{cidadaoId}")]
    public async Task<IActionResult> GetCidadaoDetalhe(uint cidadaoId)
    {
        var cidadao = await _service.GetCidadaoDetalhe(cidadaoId);
        return cidadao == null ? NotFound() : Ok(cidadao);
    }

    private static (bool Valido, DateOnly? Inicio, DateOnly? Fim, string? Erro) ParsePeriodo(
        string? inicio,
        string? fim)
    {
        if (string.IsNullOrWhiteSpace(inicio) && string.IsNullOrWhiteSpace(fim))
            return (true, null, null, null);

        if (string.IsNullOrWhiteSpace(inicio) || string.IsNullOrWhiteSpace(fim))
            return (false, null, null, "Informe inicio e fim juntos no formato YYYY-MM-DD.");

        if (!DateOnly.TryParse(inicio, out var dataInicio) ||
            !DateOnly.TryParse(fim, out var dataFim))
            return (false, null, null, "Datas invalidas. Use o formato YYYY-MM-DD.");

        if (dataInicio > dataFim)
            return (false, null, null, "A data inicio nao pode ser maior que a data fim.");

        return (true, dataInicio, dataFim, null);
    }
}
