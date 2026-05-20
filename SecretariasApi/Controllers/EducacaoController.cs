using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Models.DTOs;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/educacao")]
public class EducacaoController : ControllerBase
{
    private readonly EducacaoService _service;
    public EducacaoController(EducacaoService service) => _service = service;

    [HttpGet("matriculas")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("matriculas/cidadao/{cidadaoId}")]
    public async Task<IActionResult> GetByCidadao(uint cidadaoId)
        => Ok(await _service.GetByCidadao(cidadaoId));

    [HttpGet("matriculas/por-escola")]
    public async Task<IActionResult> GetByEscola() => Ok(await _service.GetByEscola());

    [HttpGet("matriculas/por-ano")]
    public async Task<IActionResult> GetByAno() => Ok(await _service.GetByAno());

    [HttpPost("matriculas")]
    public async Task<IActionResult> Create([FromBody] MatriculaDto dto)
        => Ok(await _service.Create(dto));
}
