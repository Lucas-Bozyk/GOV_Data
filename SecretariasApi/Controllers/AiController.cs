using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController : ControllerBase
{
    private readonly AiService _service;
    public AiController(AiService service) => _service = service;

    [HttpGet("gastos/por-secretaria")]
    public async Task<IActionResult> GetGastosPorSecretaria()
        => Ok(await _service.GetGastosPorSecretaria());

    [HttpGet("gastos/comparativo")]
    public async Task<IActionResult> GetGastosComparativo()
        => Ok(await _service.GetGastosComparativo());

    [HttpGet("anomalias")]
    public async Task<IActionResult> GetAnomalias()
        => Ok(await _service.GetAnomalias());

    [HttpGet("resumo-financeiro")]
    public async Task<IActionResult> GetResumoFinanceiro()
        => Ok(await _service.GetResumoFinanceiro());

    [HttpGet("indicadores")]
    public async Task<IActionResult> GetIndicadores()
        => Ok(await _service.GetIndicadores());
}
