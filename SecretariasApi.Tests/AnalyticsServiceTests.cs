using System.Collections;
using SecretariasApi.Services;

namespace SecretariasApi.Tests;

public class AnalyticsServiceTests
{
    [Fact]
    public async Task GetGastosPorSecretaria_Returns_All_Secretarias_Ordered_By_Total()
    {
        await using var db = TestDb.Create();
        var service = new AnalyticsService(db);

        var result = await service.GetGastosPorSecretaria();
        var rows = Assert.IsAssignableFrom<IEnumerable>(result).Cast<object>().ToList();

        Assert.Equal(2, rows.Count);
        Assert.Equal((uint)2, ObjectAssert.Property<uint>(rows[0], "SecretariaId"));
        Assert.Equal(300m, ObjectAssert.Property<decimal>(rows[0], "TotalGasto"));
    }

    [Fact]
    public async Task GetComparativoPeriodos_Uses_Provided_Years()
    {
        await using var db = TestDb.Create();
        var service = new AnalyticsService(db);

        var result = await service.GetComparativoPeriodos(2025, 2026);
        var rows = Assert.IsAssignableFrom<IEnumerable>(result).Cast<object>().ToList();
        var saude = rows.Single(row => ObjectAssert.Property<uint>(row, "SecretariaId") == 1);

        Assert.Equal((short)2025, ObjectAssert.Property<short>(saude, "AnoAnterior"));
        Assert.Equal((short)2026, ObjectAssert.Property<short>(saude, "AnoAtual"));
        Assert.Equal(80m, ObjectAssert.Property<decimal>(saude, "GastoAnterior"));
        Assert.Equal(100m, ObjectAssert.Property<decimal>(saude, "GastoAtual"));
    }
}
