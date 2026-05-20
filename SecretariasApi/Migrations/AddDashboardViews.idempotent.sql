START TRANSACTION;
DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

    CREATE OR REPLACE VIEW vw_dashboard_resumo_geral AS
    SELECT
        (SELECT COUNT(*) FROM secretarias WHERE ativo = TRUE) AS total_secretarias,
        (SELECT COUNT(*) FROM pessoas) AS total_pessoas,
        (SELECT COUNT(*) FROM colaboradores) AS total_colaboradores,
        (SELECT COUNT(*) FROM colaboradores WHERE ativo = TRUE) AS colaboradores_ativos,
        (SELECT COUNT(*) FROM cidadaos) AS total_cidadaos,
        (SELECT COUNT(*) FROM instituicoes WHERE ativo = TRUE) AS total_instituicoes,
        (SELECT COUNT(*) FROM contratos) AS total_contratos;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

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

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

    CREATE OR REPLACE VIEW vw_dashboard_pessoas AS
    SELECT
        (SELECT COUNT(*) FROM pessoas) AS total_pessoas,
        (SELECT COUNT(*) FROM colaboradores) AS total_colaboradores,
        (SELECT COUNT(*) FROM cidadaos) AS total_cidadaos;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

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

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

    CREATE OR REPLACE VIEW vw_cidadaos_por_situacao AS
    SELECT
        COALESCE(situacao, 'Sem situacao') AS situacao,
        COUNT(*) AS total
    FROM cidadaos
    GROUP BY COALESCE(situacao, 'Sem situacao');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

    CREATE OR REPLACE VIEW vw_dashboard_instituicoes AS
    SELECT
        COUNT(*) AS total_instituicoes,
        SUM(CASE WHEN ativo = TRUE THEN 1 ELSE 0 END) AS ativas
    FROM instituicoes;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

    CREATE OR REPLACE VIEW vw_instituicoes_por_tipo AS
    SELECT
        COALESCE(t.nome, 'Sem tipo') AS tipo,
        COUNT(i.id) AS total,
        SUM(CASE WHEN i.ativo = TRUE THEN 1 ELSE 0 END) AS ativas
    FROM instituicoes i
    LEFT JOIN tipos_instituicao t ON t.id = i.tipo_id
    GROUP BY COALESCE(t.nome, 'Sem tipo');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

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

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260516134746_AddDashboardViews') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260516134746_AddDashboardViews', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

