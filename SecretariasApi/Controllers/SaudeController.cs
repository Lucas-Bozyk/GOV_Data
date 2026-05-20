using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Models.DTOs;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/saude")]
public class SaudeController : ControllerBase
{
    private readonly SaudeService _service;
    public SaudeController(SaudeService service) => _service = service;

    [HttpGet("atendimentos")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("atendimentos/cidadao/{cidadaoId}")]
    public async Task<IActionResult> GetByCidadao(uint cidadaoId)
        => Ok(await _service.GetByCidadao(cidadaoId));

    [HttpGet("atendimentos/por-periodo")]
    public async Task<IActionResult> GetByPeriodo([FromQuery] string inicio, [FromQuery] string fim)
    {
        if (!DateOnly.TryParse(inicio, out var di) || !DateOnly.TryParse(fim, out var df))
            return BadRequest("Datas inválidas. Use o formato YYYY-MM-DD.");
        return Ok(await _service.GetByPeriodo(di, df));
    }

    [HttpGet("atendimentos/por-unidade")]
    public async Task<IActionResult> GetByUnidade() => Ok(await _service.GetByUnidade());

    [HttpPost("atendimentos")]
    public async Task<IActionResult> Create([FromBody] AtendimentoSaudeDto dto)
        => Ok(await _service.Create(dto));
}
