using System.Data;
using Microsoft.EntityFrameworkCore;

namespace SecretariasApi.Infrastructure;

public static class AppDatabaseInitializer
{
    private const string InitialSchemaMigration = "20260516134725_InitialSchema";
    private const string DashboardViewsMigration = "20260516134746_AddDashboardViews";

    public static void Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("AppDatabaseInitializer");

        var provider = db.Database.ProviderName ?? string.Empty;
        if (!provider.Contains("MySql", StringComparison.OrdinalIgnoreCase))
            return;

        db.Database.OpenConnection();
        try
        {
            EnsureMigrationsHistoryTable(db);

            if (!BaseTableExists(db, "secretarias"))
            {
                db.Database.CloseConnection();
                db.Database.Migrate();
                return;
            }

            EnsureMigrationRecorded(db, InitialSchemaMigration);

            if (DashboardViewsAreMissing(db))
            {
                logger.LogWarning("Dashboard views were missing in the database. Recreating required views.");
                EnsureDashboardViews(db);
                EnsureMigrationRecorded(db, DashboardViewsMigration);
            }
        }
        finally
        {
            db.Database.CloseConnection();
        }
    }

    private static void EnsureMigrationsHistoryTable(AppDbContext db)
    {
        db.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
                `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
                `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
                CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
            ) CHARACTER SET=utf8mb4;
            """);
    }

    private static void EnsureMigrationRecorded(AppDbContext db, string migrationId)
    {
        db.Database.ExecuteSqlRaw(
            "INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES ({0}, '9.0.0');",
            migrationId);
    }

    private static bool DashboardViewsAreMissing(AppDbContext db)
        => !ViewExists(db, "vw_dashboard_resumo_geral")
        || !ViewExists(db, "vw_financeiro_por_secretaria")
        || !ViewExists(db, "vw_dashboard_pessoas")
        || !ViewExists(db, "vw_colaboradores_por_secretaria")
        || !ViewExists(db, "vw_cidadaos_por_situacao")
        || !ViewExists(db, "vw_dashboard_instituicoes")
        || !ViewExists(db, "vw_instituicoes_por_tipo")
        || !ViewExists(db, "vw_alertas_orcamento");

    private static bool BaseTableExists(AppDbContext db, string tableName)
        => ObjectExists(db, tableName, "BASE TABLE");

    private static bool ViewExists(AppDbContext db, string viewName)
        => ObjectExists(db, viewName, "VIEW");

    private static bool ObjectExists(AppDbContext db, string objectName, string tableType)
    {
        using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = @objectName
              AND TABLE_TYPE = @tableType;
            """;

        var objectParam = command.CreateParameter();
        objectParam.ParameterName = "@objectName";
        objectParam.Value = objectName;
        objectParam.DbType = DbType.String;
        command.Parameters.Add(objectParam);

        var typeParam = command.CreateParameter();
        typeParam.ParameterName = "@tableType";
        typeParam.Value = tableType;
        typeParam.DbType = DbType.String;
        command.Parameters.Add(typeParam);

        var result = command.ExecuteScalar();
        return Convert.ToInt32(result) > 0;
    }

    private static void EnsureDashboardViews(AppDbContext db)
    {
        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_dashboard_resumo_geral AS
            SELECT
                (SELECT COUNT(*) FROM secretarias WHERE ativo = TRUE) AS total_secretarias,
                (SELECT COUNT(*) FROM pessoas) AS total_pessoas,
                (SELECT COUNT(*) FROM colaboradores) AS total_colaboradores,
                (SELECT COUNT(*) FROM colaboradores WHERE ativo = TRUE) AS colaboradores_ativos,
                (SELECT COUNT(*) FROM cidadaos) AS total_cidadaos,
                (SELECT COUNT(*) FROM instituicoes WHERE ativo = TRUE) AS total_instituicoes,
                (SELECT COUNT(*) FROM contratos) AS total_contratos;
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_financeiro_por_secretaria AS
            SELECT
                s.id AS secretaria_id,
                s.nome AS secretaria,
                COALESCE(d.total_despesas, 0) AS total_despesas,
                COALESCE(r.total_receitas, 0) AS total_receitas,
                COALESCE(r.total_receitas, 0) - COALESCE(d.total_despesas, 0) AS saldo
            FROM secretarias s
            LEFT JOIN (
                SELECT secretaria_id, SUM(valor) AS total_despesas
                FROM despesas
                GROUP BY secretaria_id
            ) d ON d.secretaria_id = s.id
            LEFT JOIN (
                SELECT secretaria_id, SUM(valor) AS total_receitas
                FROM receitas
                GROUP BY secretaria_id
            ) r ON r.secretaria_id = s.id;
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_dashboard_pessoas AS
            SELECT
                (SELECT COUNT(*) FROM pessoas) AS total_pessoas,
                (SELECT COUNT(*) FROM colaboradores) AS total_colaboradores,
                (SELECT COUNT(*) FROM cidadaos) AS total_cidadaos;
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_colaboradores_por_secretaria AS
            SELECT
                s.id AS secretaria_id,
                s.nome AS secretaria,
                COUNT(c.id) AS total,
                SUM(CASE WHEN c.ativo = TRUE THEN 1 ELSE 0 END) AS ativos,
                SUM(CASE WHEN c.ativo = FALSE THEN 1 ELSE 0 END) AS inativos
            FROM secretarias s
            LEFT JOIN colaboradores c ON c.secretaria_id = s.id
            GROUP BY s.id, s.nome;
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_cidadaos_por_situacao AS
            SELECT
                COALESCE(situacao, 'Sem situacao') AS situacao,
                COUNT(*) AS total
            FROM cidadaos
            GROUP BY COALESCE(situacao, 'Sem situacao');
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_dashboard_instituicoes AS
            SELECT
                COUNT(*) AS total_instituicoes,
                SUM(CASE WHEN ativo = TRUE THEN 1 ELSE 0 END) AS ativas
            FROM instituicoes;
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_instituicoes_por_tipo AS
            SELECT
                COALESCE(t.nome, 'Sem tipo') AS tipo,
                COUNT(i.id) AS total,
                SUM(CASE WHEN i.ativo = TRUE THEN 1 ELSE 0 END) AS ativas
            FROM instituicoes i
            LEFT JOIN tipos_instituicao t ON t.id = i.tipo_id
            GROUP BY COALESCE(t.nome, 'Sem tipo');
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE OR REPLACE VIEW vw_alertas_orcamento AS
            SELECT
                o.secretaria_id,
                s.nome AS secretaria,
                o.ano,
                o.valor_aprovado,
                o.valor_executado,
                o.valor_executado - o.valor_aprovado AS excedente,
                ROUND((o.valor_executado / NULLIF(o.valor_aprovado, 0)) * 100, 1) AS percentual_usado,
                CASE
                    WHEN o.valor_executado > o.valor_aprovado THEN 'excedido'
                    WHEN o.valor_aprovado > 0
                         AND o.valor_executado <= o.valor_aprovado
                         AND (o.valor_executado / o.valor_aprovado) >= 0.85 THEN 'proximo_limite'
                    ELSE 'normal'
                END AS tipo_alerta
            FROM orcamentos o
            JOIN secretarias s ON s.id = o.secretaria_id;
            """);
    }
}
