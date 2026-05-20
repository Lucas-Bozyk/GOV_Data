using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Models.DTOs;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/instituicoes")]
public class InstituicaoController : ControllerBase
{
    private readonly InstituicaoService _service;
    public InstituicaoController(InstituicaoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("ativas")]
    public async Task<IActionResult> GetAtivas() => Ok(await _service.GetAtivas());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(uint id)
    {
        var entity = await _service.GetById(id);
        return entity == null ? NotFound() : Ok(entity);
    }

    [HttpGet("por-secretaria/{secretariaId}")]
    public async Task<IActionResult> GetBySecretaria(uint secretariaId)
        => Ok(await _service.GetBySecretaria(secretariaId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InstituicaoDto dto)
    {
        var entity = await _service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(uint id, [FromBody] InstituicaoDto dto)
        => await _service.Update(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(uint id)
        => await _service.Delete(id) ? NoContent() : NotFound();

    // ── Tipos ───────────────────────────────────────────────────────────────

    [HttpGet("tipos")]
    public async Task<IActionResult> GetTipos() => Ok(await _service.GetAllTipos());

    [HttpPost("tipos")]
    public async Task<IActionResult> CreateTipo([FromBody] TipoInstituicaoDto dto)
        => Ok(await _service.CreateTipo(dto));

    // ── Vínculos com Secretarias ────────────────────────────────────────────

    [HttpGet("{id}/secretarias")]
    public async Task<IActionResult> GetVinculos(uint id)
        => Ok(await _service.GetVinculos(id));

    [HttpPost("vinculos")]
    public async Task<IActionResult> CreateVinculo([FromBody] InstituicaoSecretariaDto dto)
        => Ok(await _service.CreateVinculo(dto));
}
