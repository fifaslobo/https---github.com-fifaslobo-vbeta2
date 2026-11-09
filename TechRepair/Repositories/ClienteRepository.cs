using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Implementacao das operacoes de acesso a dados da entidade Cliente.</summary>
public sealed class ClienteRepository : RepositorioBase, IClienteRepository
{
    // As subconsultas acrescentam os totais dependentes sem multiplicar linhas do cliente.
    private const string SelectBase = @"
        SELECT c.IdCliente, c.Nome, c.NIF, c.Telefone, c.Email, c.Morada, c.DataRegisto,
               (SELECT COUNT(*) FROM Equipamentos e WHERE e.IdCliente = c.IdCliente) AS TotalEquipamentos,
               (SELECT COUNT(*) FROM Reparacoes r
                   INNER JOIN Equipamentos e2 ON e2.IdEquipamento = r.IdEquipamento
                   WHERE e2.IdCliente = c.IdCliente) AS TotalReparacoes
        FROM Clientes c";

    public ClienteRepository(DatabaseContext contexto) : base(contexto) { }

    /// <summary>Pesquisa os campos de contacto e devolve os clientes por ordem de nome.</summary>
    public List<Cliente> Listar(string? pesquisa = null)
    {
        string sql = SelectBase;
        var parametros = new List<(string, object?)>();

        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            // O mesmo parâmetro é aplicado aos campos pesquisáveis, sem concatenar texto na instrução SQL.
            sql += " WHERE c.Nome LIKE @pesquisa OR c.NIF LIKE @pesquisa" +
                   " OR c.Telefone LIKE @pesquisa OR c.Email LIKE @pesquisa OR c.Morada LIKE @pesquisa";
            parametros.Add(("@pesquisa", $"%{pesquisa.Trim()}%"));
        }

        sql += " ORDER BY c.Nome COLLATE NOCASE";

        return Consultar(sql, Mapear, parametros.ToArray());
    }

    /// <summary>Obtém o cliente e os totais associados através da consulta comum.</summary>
    public Cliente? ObterPorId(int idCliente)
    {
        string sql = SelectBase + " WHERE c.IdCliente = @id";
        return ConsultarUm(sql, Mapear, ("@id", idCliente));
    }

    /// <summary>Insere os dados do cliente e devolve o identificador gerado pelo SQLite.</summary>
    public int Inserir(Cliente cliente)
    {
        const string sql = @"
            INSERT INTO Clientes (Nome, NIF, Telefone, Email, Morada, DataRegisto)
            VALUES (@nome, @nif, @telefone, @email, @morada, @dataRegisto);
            SELECT last_insert_rowid();";

        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql,
            ("@nome", cliente.Nome),
            ("@nif", cliente.Nif),
            ("@telefone", cliente.Telefone),
            ("@email", cliente.Email),
            ("@morada", cliente.Morada),
            ("@dataRegisto", Formatacao.ParaBaseDados(cliente.DataRegisto)));

        object? resultado = comando.ExecuteScalar();
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Atualiza os campos persistidos do cliente identificado.</summary>
    public void Atualizar(Cliente cliente)
    {
        const string sql = @"
            UPDATE Clientes
               SET Nome = @nome, NIF = @nif, Telefone = @telefone, Email = @email,
                   Morada = @morada, DataRegisto = @dataRegisto
             WHERE IdCliente = @id";

        Executar(sql,
            ("@nome", cliente.Nome),
            ("@nif", cliente.Nif),
            ("@telefone", cliente.Telefone),
            ("@email", cliente.Email),
            ("@morada", cliente.Morada),
            ("@dataRegisto", Formatacao.ParaBaseDados(cliente.DataRegisto)),
            ("@id", cliente.IdCliente));
    }

    /// <summary>Solicita a eliminação; as restrições da base de dados protegem registos dependentes.</summary>
    public void Eliminar(int idCliente)
    {
        const string sql = "DELETE FROM Clientes WHERE IdCliente = @id";
        Executar(sql, ("@id", idCliente));
    }

    /// <summary>Conta os equipamentos que pertencem ao cliente.</summary>
    public int ContarEquipamentos(int idCliente)
    {
        const string sql = "SELECT COUNT(*) FROM Equipamentos WHERE IdCliente = @id";
        object? resultado = Escalar(sql, ("@id", idCliente));
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Conta as reparações do cliente através da relação com os equipamentos.</summary>
    public int ContarReparacoes(int idCliente)
    {
        const string sql = @"
            SELECT COUNT(*)
              FROM Reparacoes r
              INNER JOIN Equipamentos e ON e.IdEquipamento = r.IdEquipamento
             WHERE e.IdCliente = @id";
        object? resultado = Escalar(sql, ("@id", idCliente));
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Mapeia as colunas de SelectBase para os dados do cliente e os respetivos totais.</summary>
    private static Cliente Mapear(SqliteDataReader leitor) => new()
    {
        IdCliente = leitor.GetInt32(0),
        Nome = TextoObrigatorio(leitor, 1),
        Nif = Texto(leitor, 2),
        Telefone = Texto(leitor, 3),
        Email = Texto(leitor, 4),
        Morada = Texto(leitor, 5),
        DataRegisto = Data(leitor, 6),
        TotalEquipamentos = Convert.ToInt32(leitor.GetValue(7) ?? 0),
        TotalReparacoes = Convert.ToInt32(leitor.GetValue(8) ?? 0)
    };
}
