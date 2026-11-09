using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Implementacao das operacoes de acesso a dados da entidade Equipamento.</summary>
public sealed class EquipamentoRepository : RepositorioBase, IEquipamentoRepository
{
    private const string SelectBase = @"
        SELECT e.IdEquipamento, e.IdCliente, e.TipoEquipamento, e.Marca, e.Modelo,
               e.NumeroSerie, e.Descricao, e.DataRegisto,
               c.Nome AS NomeCliente,
               (SELECT COUNT(*) FROM Reparacoes r WHERE r.IdEquipamento = e.IdEquipamento) AS TotalReparacoes
        FROM Equipamentos e
        INNER JOIN Clientes c ON c.IdCliente = e.IdCliente";

    public EquipamentoRepository(DatabaseContext contexto) : base(contexto) { }

    public List<Equipamento> Listar(string? pesquisa = null, int? clienteId = null)
    {
        string sql = SelectBase;
        var parametros = new List<(string, object?)>();
        var condicoes = new List<string>();

        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            condicoes.Add("(e.Marca LIKE @pesquisa OR e.Modelo LIKE @pesquisa" +
                          " OR e.NumeroSerie LIKE @pesquisa OR e.Descricao LIKE @pesquisa" +
                          " OR c.Nome LIKE @pesquisa OR e.TipoEquipamento LIKE @pesquisa)");
            parametros.Add(("@pesquisa", $"%{pesquisa.Trim()}%"));
        }

        if (clienteId.HasValue)
        {
            condicoes.Add("e.IdCliente = @clienteId");
            parametros.Add(("@clienteId", clienteId.Value));
        }

        if (condicoes.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", condicoes);
        }

        sql += " ORDER BY e.DataRegisto DESC, e.IdEquipamento DESC";

        return Consultar(sql, Mapear, parametros.ToArray());
    }

    public Equipamento? ObterPorId(int idEquipamento)
    {
        string sql = SelectBase + " WHERE e.IdEquipamento = @id";
        return ConsultarUm(sql, Mapear, ("@id", idEquipamento));
    }

    public int Inserir(Equipamento equipamento)
    {
        const string sql = @"
            INSERT INTO Equipamentos (IdCliente, TipoEquipamento, Marca, Modelo, NumeroSerie, Descricao, DataRegisto)
            VALUES (@idCliente, @tipo, @marca, @modelo, @serie, @descricao, @dataRegisto);
            SELECT last_insert_rowid();";

        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql,
            ("@idCliente", equipamento.IdCliente),
            ("@tipo", equipamento.TipoEquipamento),
            ("@marca", equipamento.Marca),
            ("@modelo", equipamento.Modelo),
            ("@serie", equipamento.NumeroSerie),
            ("@descricao", equipamento.Descricao),
            ("@dataRegisto", Formatacao.ParaBaseDados(equipamento.DataRegisto)));

        object? resultado = comando.ExecuteScalar();
        return Convert.ToInt32(resultado ?? 0);
    }

    public void Atualizar(Equipamento equipamento)
    {
        const string sql = @"
            UPDATE Equipamentos
               SET IdCliente = @idCliente, TipoEquipamento = @tipo, Marca = @marca, Modelo = @modelo,
                   NumeroSerie = @serie, Descricao = @descricao, DataRegisto = @dataRegisto
             WHERE IdEquipamento = @id";

        Executar(sql,
            ("@idCliente", equipamento.IdCliente),
            ("@tipo", equipamento.TipoEquipamento),
            ("@marca", equipamento.Marca),
            ("@modelo", equipamento.Modelo),
            ("@serie", equipamento.NumeroSerie),
            ("@descricao", equipamento.Descricao),
            ("@dataRegisto", Formatacao.ParaBaseDados(equipamento.DataRegisto)),
            ("@id", equipamento.IdEquipamento));
    }

    public void Eliminar(int idEquipamento)
    {
        const string sql = "DELETE FROM Equipamentos WHERE IdEquipamento = @id";
        Executar(sql, ("@id", idEquipamento));
    }

    public int ContarReparacoes(int idEquipamento)
    {
        const string sql = "SELECT COUNT(*) FROM Reparacoes WHERE IdEquipamento = @id";
        object? resultado = Escalar(sql, ("@id", idEquipamento));
        return Convert.ToInt32(resultado ?? 0);
    }

    public bool NumeroSerieEmUso(string numeroSerie, int? ignorarEquipamentoId = null)
    {
        if (string.IsNullOrWhiteSpace(numeroSerie)) return false;

        const string sql = @"
            SELECT COUNT(*) FROM Equipamentos
             WHERE NumeroSerie = @serie
               AND (@ignorar IS NULL OR IdEquipamento <> @ignorar)";

        object? resultado = Escalar(sql,
            ("@serie", numeroSerie.Trim()),
            ("@ignorar", ignorarEquipamentoId));
        return Convert.ToInt32(resultado ?? 0) > 0;
    }

    private static Equipamento Mapear(SqliteDataReader leitor) => new()
    {
        IdEquipamento = leitor.GetInt32(0),
        IdCliente = leitor.GetInt32(1),
        TipoEquipamento = TextoObrigatorio(leitor, 2),
        Marca = TextoObrigatorio(leitor, 3),
        Modelo = Texto(leitor, 4),
        NumeroSerie = Texto(leitor, 5),
        Descricao = Texto(leitor, 6),
        DataRegisto = Data(leitor, 7),
        NomeCliente = TextoObrigatorio(leitor, 8),
        TotalReparacoes = Convert.ToInt32(leitor.GetValue(9) ?? 0)
    };
}
