using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Implementacao das operacoes de acesso a dados da entidade Tecnico.</summary>
public sealed class TecnicoRepository : RepositorioBase, ITecnicoRepository
{
    // Acrescenta à ficha do técnico a contagem de ordens atualmente associadas.
    private const string SelectBase = @"
        SELECT t.IdTecnico, t.Nome, t.Telefone, t.Email, t.Especialidade, t.Ativo,
               (SELECT COUNT(*) FROM Reparacoes r WHERE r.IdTecnico = t.IdTecnico) AS TotalReparacoes
        FROM Tecnicos t";

    public TecnicoRepository(DatabaseContext contexto) : base(contexto) { }

    /// <summary>Filtra técnicos por texto e, quando indicado, pelo estado de atividade.</summary>
    public List<Tecnico> Listar(string? pesquisa = null, bool? somenteAtivos = null)
    {
        string sql = SelectBase;
        var parametros = new List<(string, object?)>();
        var condicoes = new List<string>();

        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            // A pesquisa abrange nome e contactos/especialidade; todos os critérios são parametrizados.
            condicoes.Add("(t.Nome LIKE @pesquisa OR t.Especialidade LIKE @pesquisa" +
                          " OR t.Email LIKE @pesquisa OR t.Telefone LIKE @pesquisa)");
            parametros.Add(("@pesquisa", $"%{pesquisa.Trim()}%"));
        }

        if (somenteAtivos.HasValue)
        {
            condicoes.Add("t.Ativo = @ativo");
            parametros.Add(("@ativo", somenteAtivos.Value ? 1 : 0));
        }

        if (condicoes.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", condicoes);
        }

        sql += " ORDER BY t.Ativo DESC, t.Nome COLLATE NOCASE";

        return Consultar(sql, Mapear, parametros.ToArray());
    }

    /// <summary>Obtém o técnico juntamente com a contagem das reparações atribuídas.</summary>
    public Tecnico? ObterPorId(int idTecnico)
    {
        string sql = SelectBase + " WHERE t.IdTecnico = @id";
        return ConsultarUm(sql, Mapear, ("@id", idTecnico));
    }

    /// <summary>Insere o técnico e devolve o identificador gerado.</summary>
    public int Inserir(Tecnico tecnico)
    {
        const string sql = @"
            INSERT INTO Tecnicos (Nome, Telefone, Email, Especialidade, Ativo)
            VALUES (@nome, @telefone, @email, @especialidade, @ativo);
            SELECT last_insert_rowid();";

        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql,
            ("@nome", tecnico.Nome),
            ("@telefone", tecnico.Telefone),
            ("@email", tecnico.Email),
            ("@especialidade", tecnico.Especialidade),
            ("@ativo", tecnico.Ativo ? 1 : 0));

        object? resultado = comando.ExecuteScalar();
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Atualiza os dados e o estado de atividade do técnico.</summary>
    public void Atualizar(Tecnico tecnico)
    {
        const string sql = @"
            UPDATE Tecnicos
               SET Nome = @nome, Telefone = @telefone, Email = @email,
                   Especialidade = @especialidade, Ativo = @ativo
             WHERE IdTecnico = @id";

        Executar(sql,
            ("@nome", tecnico.Nome),
            ("@telefone", tecnico.Telefone),
            ("@email", tecnico.Email),
            ("@especialidade", tecnico.Especialidade),
            ("@ativo", tecnico.Ativo ? 1 : 0),
            ("@id", tecnico.IdTecnico));
    }

    /// <summary>Altera apenas o estado de atividade, preservando as restantes associações.</summary>
    public void DefinirAtivo(int idTecnico, bool ativo)
    {
        const string sql = "UPDATE Tecnicos SET Ativo = @ativo WHERE IdTecnico = @id";
        Executar(sql, ("@ativo", ativo ? 1 : 0), ("@id", idTecnico));
    }

    /// <summary>Elimina o técnico indicado, sujeito às relações protegidas pela base de dados.</summary>
    public void Eliminar(int idTecnico)
    {
        const string sql = "DELETE FROM Tecnicos WHERE IdTecnico = @id";
        Executar(sql, ("@id", idTecnico));
    }

    /// <summary>Conta as reparações que mantêm uma atribuição a este técnico.</summary>
    public int ContarReparacoes(int idTecnico)
    {
        const string sql = "SELECT COUNT(*) FROM Reparacoes WHERE IdTecnico = @id";
        object? resultado = Escalar(sql, ("@id", idTecnico));
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Converte as colunas da consulta comum para o modelo de técnico.</summary>
    private static Tecnico Mapear(SqliteDataReader leitor) => new()
    {
        IdTecnico = leitor.GetInt32(0),
        Nome = TextoObrigatorio(leitor, 1),
        Telefone = Texto(leitor, 2),
        Email = Texto(leitor, 3),
        Especialidade = Texto(leitor, 4),
        Ativo = Convert.ToInt32(leitor.GetValue(5) ?? 0) == 1,
        TotalReparacoes = Convert.ToInt32(leitor.GetValue(6) ?? 0)
    };
}
