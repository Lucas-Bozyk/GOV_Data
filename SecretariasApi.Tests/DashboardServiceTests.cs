using System.Collections;
using SecretariasApi.Services;

namespace SecretariasApi.Tests;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetFinanceiroSecretaria_Filters_By_Year_And_Month()
    {
        await using var db = TestDb.Create();
        var service = new DashboardService(db);

        var result = await service.GetFinanceiroSecretaria(1, ano: 2026, mes: 5);

        Assert.Equal(100m, ObjectAssert.Property<decimal>(result, "TotalDespesas"));
        Assert.Equal(150m, ObjectAssert.Property<decimal>(result, "TotalReceitas"));
        Assert.Equal(50m, ObjectAssert.Property<decimal>(result, "Saldo"));
    }

    [Fact]
    public async Task GetResumoSecretaria_Returns_Internal_Management_Kpis()
    {
        await using var db = TestDb.Create();
        var service = new DashboardService(db);

        var result = await service.GetResumoSecretaria(1);

        Assert.True(ObjectAssert.Property<bool>(result, "Encontrada"));
        Assert.Equal(1, ObjectAssert.Property<int>(result, "ColaboradoresAtivos"));
        Assert.Equal(1, ObjectAssert.Property<int>(result, "InstituicoesVinculadas"));
        Assert.Equal(150m, ObjectAssert.Property<decimal>(result, "TotalDespesas"));
        Assert.Equal(225m, ObjectAssert.Property<decimal>(result, "TotalReceitas"));
    }

    [Fact]
    public async Task GetAlertasSecretaria_Returns_Exceeded_Budget_Limit_And_Anomalies()
    {
        await using var db = TestDb.Create();
        var service = new DashboardService(db);

        var result = await service.GetAlertasSecretaria(1);

        var excedidos = ObjectAssert.Property<IEnumerable>(result, "OrcamentosExcedidos").Cast<object>().ToList();
        var limite = ObjectAssert.Property<IEnumerable>(result, "ProximosDoLimite").Cast<object>().ToList();
        var anomalias = ObjectAssert.Property<IEnumerable>(result, "UltimasAnomalias").Cast<object>().ToList();

        Assert.Single(excedidos);
        Assert.Single(limite);
        Assert.Single(anomalias);
    }

    [Fact]
    public async Task GetColaboradoresSecretaria_Returns_Operational_List_For_Secretary_Dashboard()
    {
        await using var db = TestDb.Create();
        var service = new DashboardService(db);

        var result = await service.GetColaboradoresSecretaria(1, ativo: true);
        var rows = Assert.IsAssignableFrom<IEnumerable>(result).Cast<object>().ToList();

        Assert.Single(rows);
        Assert.Equal((uint)1, ObjectAssert.Property<uint>(rows[0], "PessoaId"));
        Assert.Equal("Servidor Saude", ObjectAssert.Property<string>(rows[0], "Pessoa"));
        Assert.Equal("Analista", ObjectAssert.Property<string>(rows[0], "Cargo"));
    }

    [Fact]
    public async Task GetPessoaDetalhe_Returns_Roles_For_Person_Profile()
    {
        await using var db = TestDb.Create();
        var service = new DashboardService(db);

        var result = await service.GetPessoaDetalhe(1);

        Assert.NotNull(result);
        Assert.Equal("Servidor Saude", ObjectAssert.Property<string>(result!, "Nome"));
        Assert.NotNull(ObjectAssert.Property<object>(result!, "Colaborador"));
        Assert.Null(ObjectAssert.PropertyOrNull(result!, "Cidadao"));
    }

    [Fact]
    public async Task GetCidadaoDetalhe_Returns_Service_History_For_Citizen_Profile()
    {
        await using var db = TestDb.Create();
        var service = new DashboardService(db);

        var result = await service.GetCidadaoDetalhe(1);

        Assert.NotNull(result);
        Assert.Equal("ativo", ObjectAssert.Property<string>(result!, "Situacao"));
        Assert.Single(ObjectAssert.Property<IEnumerable>(result!, "AtendimentosSaude").Cast<object>());
        Assert.Single(ObjectAssert.Property<IEnumerable>(result!, "Matriculas").Cast<object>());
        Assert.Single(ObjectAssert.Property<IEnumerable>(result!, "Beneficios").Cast<object>());
    }
}
