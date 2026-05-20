using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Models.DTOs;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/secretarias")]
public class SecretariaController : ControllerBase
{
    private readonly SecretariaService _service;
    public SecretariaController(SecretariaService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(uint id)
    {
        var entity = await _service.GetById(id);
        return entity == null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SecretariaDto dto)
    {
        var entity = await _service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(uint id, [FromBody] SecretariaDto dto)
        => await _service.Update(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(uint id)
        => await _service.Delete(id) ? NoContent() : NotFound();
}
