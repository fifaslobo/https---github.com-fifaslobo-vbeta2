using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Implementacao das operacoes de acesso a dados da entidade Cliente.</summary>
public sealed class ClienteRepository : RepositorioBase, IClienteRepository
{
    private const string SelectBase = @"
        SELECT c.IdCliente, c.Nome, c.NIF, c.Telefone, c.Email, c.Morada, c.DataRegisto,
               (SELECT COUNT(*) FROM Equipamentos e WHERE e.IdCliente = c.IdCliente) AS TotalEquipamentos,
               (SELECT COUNT(*) FROM Reparacoes r
                   INNER JOIN Equipamentos e2 ON e2.IdEquipamento = r.IdEquipamento
                   WHERE e2.IdCliente = c.IdCliente) AS TotalReparacoes
        FROM Clientes c";

    public ClienteRepository(DatabaseContext contexto) : base(contexto) { }

    public List<Cliente> Listar(string? pesquisa = null)
    {
        string sql = SelectBase;
        var parametros = new List<(string, object?)>();

        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            sql += " WHERE c.Nome LIKE @pesquisa OR c.NIF LIKE @pesquisa" +
                   " OR c.Telefone LIKE @pesquisa OR c.Email LIKE @pesquisa OR c.Morada LIKE @pesquisa";
            parametros.Add(("@pesquisa", $"%{pesquisa.Trim()}%"));
        }

        sql += " ORDER BY c.Nome COLLATE NOCASE";

        return Consultar(sql, Mapear, parametros.ToArray());
    }

    public Cliente? ObterPorId(int idCliente)
    {
        string sql = SelectBase + " WHERE c.IdCliente = @id";
        return ConsultarUm(sql, Mapear, ("@id", idCliente));
    }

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

    public void Eliminar(int idCliente)
    {
        const string sql = "DELETE FROM Clientes WHERE IdCliente = @id";
        Executar(sql, ("@id", idCliente));
    }

    public int ContarEquipamentos(int idCliente)
    {
        const string sql = "SELECT COUNT(*) FROM Equipamentos WHERE IdCliente = @id";
        object? resultado = Escalar(sql, ("@id", idCliente));
        return Convert.ToInt32(resultado ?? 0);
    }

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
