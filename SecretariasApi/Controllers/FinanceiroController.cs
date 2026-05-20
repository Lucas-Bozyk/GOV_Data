using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Models.DTOs;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api")]
public class FinanceiroController : ControllerBase
{
    private readonly FinanceiroService _service;
    public FinanceiroController(FinanceiroService service) => _service = service;

    // ── Despesas ─────────────────────────────────────────────────────────────

    [HttpGet("despesas")]
    public async Task<IActionResult> GetDespesas() => Ok(await _service.GetDespesas());

    [HttpGet("despesas/{id}")]
    public async Task<IActionResult> GetDespesaById(uint id)
    {
        var entity = await _service.GetDespesaById(id);
        return entity == null ? NotFound() : Ok(entity);
    }

    [HttpGet("despesas/por-secretaria/{secretariaId}")]
    public async Task<IActionResult> GetDespesasPorSecretaria(uint secretariaId)
        => Ok(await _service.GetDespesasPorSecretaria(secretariaId));

    [HttpGet("despesas/por-periodo")]
    public async Task<IActionResult> GetDespesasPorPeriodo(
        [FromQuery] string inicio, [FromQuery] string fim)
    {
        if (!DateOnly.TryParse(inicio, out var di) || !DateOnly.TryParse(fim, out var df))
            return BadRequest("Datas inválidas. Use o formato YYYY-MM-DD.");
        return Ok(await _service.GetDespesasPorPeriodo(di, df));
    }

    [HttpPost("despesas")]
    public async Task<IActionResult> CreateDespesa([FromBody] DespesaDto dto)
        => Ok(await _service.CreateDespesa(dto));

    // ── Receitas ─────────────────────────────────────────────────────────────

    [HttpGet("receitas")]
    public async Task<IActionResult> GetReceitas() => Ok(await _service.GetReceitas());

    [HttpGet("receitas/por-secretaria/{secretariaId}")]
    public async Task<IActionResult> GetReceitasPorSecretaria(uint secretariaId)
        => Ok(await _service.GetReceitasPorSecretaria(secretariaId));

    [HttpPost("receitas")]
    public async Task<IActionResult> CreateReceita([FromBody] ReceitaDto dto)
        => Ok(await _service.CreateReceita(dto));

    // ── Orçamentos ───────────────────────────────────────────────────────────

    [HttpGet("orcamentos")]
    public async Task<IActionResult> GetOrcamentos() => Ok(await _service.GetOrcamentos());

    [HttpGet("orcamentos/{ano}")]
    public async Task<IActionResult> GetOrcamentosPorAno(short ano)
        => Ok(await _service.GetOrcamentosPorAno(ano));

    [HttpPost("orcamentos")]
    public async Task<IActionResult> CreateOrcamento([FromBody] OrcamentoDto dto)
        => Ok(await _service.CreateOrcamento(dto));

    // ── Contratos ────────────────────────────────────────────────────────────

    [HttpGet("contratos")]
    public async Task<IActionResult> GetContratos() => Ok(await _service.GetContratos());

    [HttpGet("contratos/{id}")]
    public async Task<IActionResult> GetContratoById(uint id)
    {
        var entity = await _service.GetContratoById(id);
        return entity == null ? NotFound() : Ok(entity);
    }

    [HttpGet("contratos/por-secretaria/{secretariaId}")]
    public async Task<IActionResult> GetContratosPorSecretaria(uint secretariaId)
        => Ok(await _service.GetContratosPorSecretaria(secretariaId));

    [HttpPost("contratos")]
    public async Task<IActionResult> CreateContrato([FromBody] ContratoDto dto)
        => Ok(await _service.CreateContrato(dto));
}
