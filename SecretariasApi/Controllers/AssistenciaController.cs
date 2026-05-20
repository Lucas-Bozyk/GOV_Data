using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Models.DTOs;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/assistencia")]
public class AssistenciaController : ControllerBase
{
    private readonly AssistenciaService _service;
    public AssistenciaController(AssistenciaService service) => _service = service;

    [HttpGet("beneficios")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("beneficios/ativos")]
    public async Task<IActionResult> GetAtivos() => Ok(await _service.GetAtivos());

    [HttpGet("beneficios/cidadao/{cidadaoId}")]
    public async Task<IActionResult> GetByCidadao(uint cidadaoId)
        => Ok(await _service.GetByCidadao(cidadaoId));

    [HttpGet("beneficios/por-tipo")]
    public async Task<IActionResult> GetByTipo() => Ok(await _service.GetByTipo());

    [HttpPost("beneficios")]
    public async Task<IActionResult> Create([FromBody] BeneficioDto dto)
        => Ok(await _service.Create(dto));
}
