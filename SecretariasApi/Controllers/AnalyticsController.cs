using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Services;

namespace SecretariasApi.Controllers;

[ApiController]
[Route("api/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _service;
    public AnalyticsController(AnalyticsService service) => _service = service;

    [HttpGet("gastos-mensais")]
    public async Task<IActionResult> GetGastosMensais() => Ok(await _service.GetGastosMensais());

    [HttpGet("gastos-por-secretaria")]
    public async Task<IActionResult> GetGastosPorSecretaria()
        => Ok(await _service.GetGastosPorSecretaria());

    [HttpGet("gastos-por-secretaria/{secretariaId}")]
    public async Task<IActionResult> GetGastosPorSecretaria(uint secretariaId)
        => Ok(await _service.GetGastosPorSecretaria(secretariaId));

    [HttpGet("maiores-gastos")]
    public async Task<IActionResult> GetMaioresGastos([FromQuery] int top = 5)
        => Ok(await _service.GetMaioresGastos(top));

    [HttpGet("menores-gastos")]
    public async Task<IActionResult> GetMenoresGastos([FromQuery] int top = 5)
        => Ok(await _service.GetMenoresGastos(top));

    [HttpGet("ranking-secretarias")]
    public async Task<IActionResult> GetRanking([FromQuery] short? ano = null)
        => Ok(await _service.GetRankingSecretarias(ano));

    [HttpGet("tendencias")]
    public async Task<IActionResult> GetTendencias()
        => Ok(await _service.GetTendencias());

    [HttpGet("comparativo-periodos")]
    public async Task<IActionResult> GetComparativoPeriodos(
        [FromQuery] short? ano1 = null,
        [FromQuery] short? ano2 = null)
        => Ok(await _service.GetComparativoPeriodos(ano1, ano2));

    [HttpGet("anomalias")]
    public async Task<IActionResult> GetAnomalias() => Ok(await _service.GetAnomalias());

    [HttpGet("anomalias/{secretariaId}")]
    public async Task<IActionResult> GetAnomaliasPorSecretaria(uint secretariaId)
        => Ok(await _service.GetAnomaliasPorSecretaria(secretariaId));
}
