using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/alertas")]
public class AlertasController : ControllerBase
{
    private readonly AlertasService _service;
    public AlertasController(AlertasService service) => _service = service;

    [HttpGet("gastos-excedidos")]
    public async Task<IActionResult> GetGastosExcedidos() => Ok(await _service.GetGastosExcedidos());

    [HttpGet("anomalias")]
    public async Task<IActionResult> GetAnomalias() => Ok(await _service.GetAnomalias());

    [HttpGet("orcamento-limite")]
    public async Task<IActionResult> GetOrcamentoLimite() => Ok(await _service.GetOrcamentoLimite());
}
