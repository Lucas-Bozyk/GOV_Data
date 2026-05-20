using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecretariasApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "enderecos",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    logradouro = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    numero = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bairro = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cidade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    estado = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cep = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enderecos", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "logs_acesso",
                columns: table => new
                {
                    id = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    usuario = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    acao = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tabela = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_logs_acesso", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "secretarias",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    codigo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    responsavel = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_secretarias", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tipos_instituicao",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descricao = table.Column<string>(type: "TEXT", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipos_instituicao", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pessoas",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cpf = table.Column<string>(type: "varchar(14)", maxLength: 14, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_nascimento = table.Column<DateOnly>(type: "date", nullable: true),
                    sexo = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_id = table.Column<uint>(type: "int unsigned", nullable: true),
                    tipo_pessoa = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pessoas", x => x.id);
                    table.ForeignKey(
                        name: "FK_pessoas_enderecos_endereco_id",
                        column: x => x.endereco_id,
                        principalTable: "enderecos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "anomalias_gastos",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    valor = table.Column<decimal>(type: "decimal(14,2)", nullable: false),
                    motivo = table.Column<string>(type: "TEXT", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anomalias_gastos", x => x.id);
                    table.ForeignKey(
                        name: "FK_anomalias_gastos_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "gastos_mensais",
                columns: table => new
                {
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    ano = table.Column<short>(type: "smallint", nullable: false),
                    mes = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    total_gasto = table.Column<decimal>(type: "decimal(16,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gastos_mensais", x => new { x.secretaria_id, x.ano, x.mes });
                    table.ForeignKey(
                        name: "FK_gastos_mensais_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "orcamentos",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    ano = table.Column<short>(type: "smallint", nullable: false),
                    valor_aprovado = table.Column<decimal>(type: "decimal(16,2)", nullable: false),
                    valor_executado = table.Column<decimal>(type: "decimal(16,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orcamentos", x => x.id);
                    table.ForeignKey(
                        name: "FK_orcamentos_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "receitas",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    valor = table.Column<decimal>(type: "decimal(14,2)", nullable: false),
                    fonte = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descricao = table.Column<string>(type: "TEXT", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_receitas", x => x.id);
                    table.ForeignKey(
                        name: "FK_receitas_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instituicoes",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    razao_social = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cnpj = table.Column<string>(type: "varchar(18)", maxLength: 18, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipo_id = table.Column<uint>(type: "int unsigned", nullable: true),
                    telefone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_id = table.Column<uint>(type: "int unsigned", nullable: true),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_cadastro = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instituicoes", x => x.id);
                    table.ForeignKey(
                        name: "FK_instituicoes_enderecos_endereco_id",
                        column: x => x.endereco_id,
                        principalTable: "enderecos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_instituicoes_tipos_instituicao_tipo_id",
                        column: x => x.tipo_id,
                        principalTable: "tipos_instituicao",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cidadaos",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pessoa_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    nis = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    sus_numero = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    situacao = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cidadaos", x => x.id);
                    table.ForeignKey(
                        name: "FK_cidadaos_pessoas_pessoa_id",
                        column: x => x.pessoa_id,
                        principalTable: "pessoas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "colaboradores",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pessoa_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    cargo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipo_vinculo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_admissao = table.Column<DateOnly>(type: "date", nullable: true),
                    salario = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_colaboradores", x => x.id);
                    table.ForeignKey(
                        name: "FK_colaboradores_pessoas_pessoa_id",
                        column: x => x.pessoa_id,
                        principalTable: "pessoas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_colaboradores_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "contratos",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    instituicao_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    valor_total = table.Column<decimal>(type: "decimal(16,2)", nullable: false),
                    data_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    data_fim = table.Column<DateOnly>(type: "date", nullable: true),
                    objeto = table.Column<string>(type: "TEXT", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contratos", x => x.id);
                    table.ForeignKey(
                        name: "FK_contratos_instituicoes_instituicao_id",
                        column: x => x.instituicao_id,
                        principalTable: "instituicoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contratos_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "despesas",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    valor = table.Column<decimal>(type: "decimal(14,2)", nullable: false),
                    categoria_id = table.Column<uint>(type: "int unsigned", nullable: true),
                    instituicao_id = table.Column<uint>(type: "int unsigned", nullable: true),
                    descricao = table.Column<string>(type: "TEXT", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    empenho_numero = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_despesas", x => x.id);
                    table.ForeignKey(
                        name: "FK_despesas_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_despesas_instituicoes_instituicao_id",
                        column: x => x.instituicao_id,
                        principalTable: "instituicoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_despesas_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "instituicoes_secretarias",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    instituicao_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    secretaria_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    tipo_relacao = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instituicoes_secretarias", x => x.id);
                    table.ForeignKey(
                        name: "FK_instituicoes_secretarias_instituicoes_instituicao_id",
                        column: x => x.instituicao_id,
                        principalTable: "instituicoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_instituicoes_secretarias_secretarias_secretaria_id",
                        column: x => x.secretaria_id,
                        principalTable: "secretarias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "atendimentos_saude",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cidadao_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    unidade = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    tipo_atendimento = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    profissional = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_atendimentos_saude", x => x.id);
                    table.ForeignKey(
                        name: "FK_atendimentos_saude_cidadaos_cidadao_id",
                        column: x => x.cidadao_id,
                        principalTable: "cidadaos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "beneficios",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cidadao_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    tipo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valor = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    data_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    data_fim = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_beneficios", x => x.id);
                    table.ForeignKey(
                        name: "FK_beneficios_cidadaos_cidadao_id",
                        column: x => x.cidadao_id,
                        principalTable: "cidadaos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "matriculas",
                columns: table => new
                {
                    id = table.Column<uint>(type: "int unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cidadao_id = table.Column<uint>(type: "int unsigned", nullable: false),
                    escola = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    serie = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ano = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_matriculas", x => x.id);
                    table.ForeignKey(
                        name: "FK_matriculas_cidadaos_cidadao_id",
                        column: x => x.cidadao_id,
                        principalTable: "cidadaos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_anomalias_secretaria_data",
                table: "anomalias_gastos",
                columns: new[] { "secretaria_id", "data" });

            migrationBuilder.CreateIndex(
                name: "ix_atendimentos_cidadao_data",
                table: "atendimentos_saude",
                columns: new[] { "cidadao_id", "data" });

            migrationBuilder.CreateIndex(
                name: "ix_beneficios_cidadao_data_inicio",
                table: "beneficios",
                columns: new[] { "cidadao_id", "data_inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_beneficios_data_fim",
                table: "beneficios",
                column: "data_fim");

            migrationBuilder.CreateIndex(
                name: "IX_cidadaos_nis",
                table: "cidadaos",
                column: "nis",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cidadaos_pessoa_id",
                table: "cidadaos",
                column: "pessoa_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cidadaos_situacao",
                table: "cidadaos",
                column: "situacao");

            migrationBuilder.CreateIndex(
                name: "IX_cidadaos_sus_numero",
                table: "cidadaos",
                column: "sus_numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_colaboradores_pessoa_id",
                table: "colaboradores",
                column: "pessoa_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_colaboradores_secretaria_ativo",
                table: "colaboradores",
                columns: new[] { "secretaria_id", "ativo" });

            migrationBuilder.CreateIndex(
                name: "ix_contratos_instituicao",
                table: "contratos",
                column: "instituicao_id");

            migrationBuilder.CreateIndex(
                name: "ix_contratos_secretaria_data_inicio",
                table: "contratos",
                columns: new[] { "secretaria_id", "data_inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_despesas_categoria",
                table: "despesas",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "ix_despesas_instituicao",
                table: "despesas",
                column: "instituicao_id");

            migrationBuilder.CreateIndex(
                name: "ix_despesas_secretaria_data",
                table: "despesas",
                columns: new[] { "secretaria_id", "data" });

            migrationBuilder.CreateIndex(
                name: "ix_gastos_mensais_ano_mes",
                table: "gastos_mensais",
                columns: new[] { "ano", "mes" });

            migrationBuilder.CreateIndex(
                name: "IX_instituicoes_cnpj",
                table: "instituicoes",
                column: "cnpj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_instituicoes_endereco_id",
                table: "instituicoes",
                column: "endereco_id");

            migrationBuilder.CreateIndex(
                name: "IX_instituicoes_tipo_id",
                table: "instituicoes",
                column: "tipo_id");

            migrationBuilder.CreateIndex(
                name: "ix_inst_sec_secretaria_ativo",
                table: "instituicoes_secretarias",
                columns: new[] { "secretaria_id", "ativo" });

            migrationBuilder.CreateIndex(
                name: "uq_inst_sec",
                table: "instituicoes_secretarias",
                columns: new[] { "instituicao_id", "secretaria_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_matriculas_cidadao_ano",
                table: "matriculas",
                columns: new[] { "cidadao_id", "ano" });

            migrationBuilder.CreateIndex(
                name: "uq_orc_sec_ano",
                table: "orcamentos",
                columns: new[] { "secretaria_id", "ano" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pessoas_cpf",
                table: "pessoas",
                column: "cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pessoas_endereco_id",
                table: "pessoas",
                column: "endereco_id");

            migrationBuilder.CreateIndex(
                name: "ix_receitas_secretaria_data",
                table: "receitas",
                columns: new[] { "secretaria_id", "data" });

            migrationBuilder.CreateIndex(
                name: "IX_secretarias_codigo",
                table: "secretarias",
                column: "codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "anomalias_gastos");

            migrationBuilder.DropTable(
                name: "atendimentos_saude");

            migrationBuilder.DropTable(
                name: "beneficios");

            migrationBuilder.DropTable(
                name: "colaboradores");

            migrationBuilder.DropTable(
                name: "contratos");

            migrationBuilder.DropTable(
                name: "despesas");

            migrationBuilder.DropTable(
                name: "gastos_mensais");

            migrationBuilder.DropTable(
                name: "instituicoes_secretarias");

            migrationBuilder.DropTable(
                name: "logs_acesso");

            migrationBuilder.DropTable(
                name: "matriculas");

            migrationBuilder.DropTable(
                name: "orcamentos");

            migrationBuilder.DropTable(
                name: "receitas");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "instituicoes");

            migrationBuilder.DropTable(
                name: "cidadaos");

            migrationBuilder.DropTable(
                name: "secretarias");

            migrationBuilder.DropTable(
                name: "tipos_instituicao");

            migrationBuilder.DropTable(
                name: "pessoas");

            migrationBuilder.DropTable(
                name: "enderecos");
        }
    }
}
