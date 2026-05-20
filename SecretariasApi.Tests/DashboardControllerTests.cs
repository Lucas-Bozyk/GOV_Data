using Microsoft.AspNetCore.Mvc;
using SecretariasApi.Controllers;
using SecretariasApi.Services;

namespace SecretariasApi.Tests;

public class DashboardControllerTests
{
    [Fact]
    public async Task GetFinanceiroSecretaria_Returns_BadRequest_When_Date_Range_Is_Incomplete()
    {
        await using var db = TestDb.Create();
        var controller = new DashboardController(new DashboardService(db));

        var result = await controller.GetFinanceiroSecretaria(1, inicio: "2026-05-01");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetDespesasSecretaria_Returns_BadRequest_When_Start_Is_After_End()
    {
        await using var db = TestDb.Create();
        var controller = new DashboardController(new DashboardService(db));

        var result = await controller.GetDespesasSecretaria(
            1,
            inicio: "2026-06-01",
            fim: "2026-05-01");

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
