using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;

namespace SecretariasApi.Tests;

internal static class TestDb
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        Seed(db);
        return db;
    }

    private static void Seed(AppDbContext db)
    {
        db.Secretarias.AddRange(
            new Secretaria { Id = 1, Nome = "Saude", Codigo = "SAU", Responsavel = "Ana", Ativo = true },
            new Secretaria { Id = 2, Nome = "Educacao", Codigo = "EDU", Responsavel = "Bruno", Ativo = true });

        db.Categorias.AddRange(
            new Categoria { Id = 1, Nome = "Material", Tipo = "despesa" },
            new Categoria { Id = 2, Nome = "Servicos", Tipo = "despesa" });

        db.Enderecos.Add(new Endereco
        {
            Id = 1,
            Logradouro = "Rua Central",
            Cidade = "Cidade Teste",
            Estado = "SP"
        });

        db.Pessoas.AddRange(
            new Pessoa { Id = 1, Nome = "Servidor Saude", Cpf = "111", TipoPessoa = "colaborador", EnderecoId = 1 },
            new Pessoa { Id = 2, Nome = "Cidadao Um", Cpf = "222", TipoPessoa = "cidadao", EnderecoId = 1 });

        db.Colaboradores.Add(new Colaborador
        {
            Id = 1,
            PessoaId = 1,
            SecretariaId = 1,
            Cargo = "Analista",
            Ativo = true
        });

        db.Cidadaos.Add(new Cidadao
        {
            Id = 1,
            PessoaId = 2,
            Nis = "123",
            SusNumero = "456",
            Situacao = "ativo"
        });

        db.TiposInstituicao.Add(new TipoInstituicao { Id = 1, Nome = "Fornecedor" });
        db.Instituicoes.Add(new Instituicao
        {
            Id = 1,
            Nome = "Fornecedor A",
            Cnpj = "00.000.000/0001-00",
            TipoId = 1,
            EnderecoId = 1,
            Ativo = true
        });
        db.InstituicoesSecretarias.Add(new InstituicaoSecretaria
        {
            Id = 1,
            InstituicaoId = 1,
            SecretariaId = 1,
            TipoRelacao = "contratada",
            Ativo = true
        });

        db.Despesas.AddRange(
            new Despesa
            {
                Id = 1,
                SecretariaId = 1,
                Data = new DateOnly(2026, 5, 10),
                Valor = 100m,
                CategoriaId = 1,
                InstituicaoId = 1,
                Descricao = "Despesa maio"
            },
            new Despesa
            {
                Id = 2,
                SecretariaId = 1,
                Data = new DateOnly(2026, 4, 10),
                Valor = 50m,
                CategoriaId = 2,
                Descricao = "Despesa abril"
            },
            new Despesa
            {
                Id = 3,
                SecretariaId = 2,
                Data = new DateOnly(2026, 5, 10),
                Valor = 300m,
                CategoriaId = 1
            });

        db.Receitas.AddRange(
            new Receita
            {
                Id = 1,
                SecretariaId = 1,
                Data = new DateOnly(2026, 5, 1),
                Valor = 150m,
                Fonte = "Tesouro"
            },
            new Receita
            {
                Id = 2,
                SecretariaId = 1,
                Data = new DateOnly(2026, 4, 1),
                Valor = 75m,
                Fonte = "Convenio"
            });

        db.Orcamentos.AddRange(
            new Orcamento { Id = 1, SecretariaId = 1, Ano = 2026, ValorAprovado = 100m, ValorExecutado = 120m },
            new Orcamento { Id = 2, SecretariaId = 1, Ano = 2025, ValorAprovado = 200m, ValorExecutado = 180m },
            new Orcamento { Id = 3, SecretariaId = 2, Ano = 2026, ValorAprovado = 500m, ValorExecutado = 300m });

        db.Contratos.Add(new Contrato
        {
            Id = 1,
            SecretariaId = 1,
            InstituicaoId = 1,
            ValorTotal = 1000m,
            DataInicio = new DateOnly(2026, 1, 1),
            Objeto = "Contrato teste"
        });

        db.GastosMensais.AddRange(
            new GastoMensal { SecretariaId = 1, Ano = 2026, Mes = 5, TotalGasto = 100m },
            new GastoMensal { SecretariaId = 2, Ano = 2026, Mes = 5, TotalGasto = 300m },
            new GastoMensal { SecretariaId = 1, Ano = 2025, Mes = 5, TotalGasto = 80m });

        db.AnomaliasGastos.Add(new AnomaliaGasto
        {
            Id = 1,
            SecretariaId = 1,
            Data = new DateOnly(2026, 5, 12),
            Valor = 999m,
            Motivo = "Valor fora do padrao"
        });

        db.AtendimentosSaude.Add(new AtendimentoSaude
        {
            Id = 1,
            CidadaoId = 1,
            Unidade = "UBS Central",
            Data = new DateOnly(2026, 5, 13),
            TipoAtendimento = "Consulta"
        });

        db.Matriculas.Add(new Matricula
        {
            Id = 1,
            CidadaoId = 1,
            Escola = "Escola Municipal",
            Serie = "1 ano",
            Ano = 2026
        });

        db.Beneficios.Add(new Beneficio
        {
            Id = 1,
            CidadaoId = 1,
            Tipo = "Auxilio",
            Valor = 200m,
            DataInicio = new DateOnly(2026, 1, 1)
        });

        db.SaveChanges();
    }
}
