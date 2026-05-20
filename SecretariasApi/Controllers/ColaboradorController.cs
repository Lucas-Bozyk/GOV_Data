using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Models.DTOs;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/colaboradores")]
public class ColaboradorController : ControllerBase
{
    private readonly ColaboradorService _service;
    public ColaboradorController(ColaboradorService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("ativos")]
    public async Task<IActionResult> GetAtivos() => Ok(await _service.GetAtivos());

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
    public async Task<IActionResult> Create([FromBody] ColaboradorDto dto)
    {
        var entity = await _service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(uint id, [FromBody] ColaboradorDto dto)
        => await _service.Update(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(uint id)
        => await _service.Delete(id) ? NoContent() : NotFound();
}
