using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Implementacao das operacoes de acesso a dados da entidade Intervencao.</summary>
public sealed class IntervencaoRepository : RepositorioBase, IIntervencaoRepository
{
    // Projeção comum usada pelas consultas de intervenções.
    private const string SelectBase = @"
        SELECT i.IdIntervencao, i.IdReparacao, i.DataIntervencao, i.DescricaoTrabalho,
               i.PecasUtilizadas, i.TempoTrabalhoHoras, i.CustoPecas, i.CustoMaoObra, i.Observacoes
        FROM Intervencoes i";

    public IntervencaoRepository(DatabaseContext contexto) : base(contexto) { }

    /// <summary>Lista as intervenções de uma ordem pela data e pelo identificador.</summary>
    public List<Intervencao> ListarPorReparacao(int idReparacao)
    {
        string sql = SelectBase + " WHERE i.IdReparacao = @id ORDER BY i.DataIntervencao, i.IdIntervencao";
        return Consultar(sql, Mapear, ("@id", idReparacao));
    }

    /// <summary>Obtém uma intervenção pelo identificador.</summary>
    public Intervencao? ObterPorId(int idIntervencao)
    {
        string sql = SelectBase + " WHERE i.IdIntervencao = @id";
        return ConsultarUm(sql, Mapear, ("@id", idIntervencao));
    }

    /// <summary>Insere a intervenção e devolve o identificador gerado.</summary>
    public int Inserir(Intervencao intervencao)
    {
        const string sql = @"
            INSERT INTO Intervencoes (IdReparacao, DataIntervencao, DescricaoTrabalho,
                                      PecasUtilizadas, TempoTrabalhoHoras, CustoPecas, CustoMaoObra, Observacoes)
            VALUES (@idReparacao, @data, @descricao, @pecas, @tempo, @custoPecas, @custoMaoObra, @observacoes);
            SELECT last_insert_rowid();";

        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql,
            ("@idReparacao", intervencao.IdReparacao),
            ("@data", Formatacao.ParaBaseDados(intervencao.DataIntervencao)),
            ("@descricao", intervencao.DescricaoTrabalho),
            ("@pecas", intervencao.PecasUtilizadas),
            ("@tempo", intervencao.TempoTrabalhoHoras),
            ("@custoPecas", (double)intervencao.CustoPecas),
            ("@custoMaoObra", (double)intervencao.CustoMaoObra),
            ("@observacoes", intervencao.Observacoes));

        object? resultado = comando.ExecuteScalar();
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Atualiza os dados da intervenção sem alterar a reparação a que pertence.</summary>
    public void Atualizar(Intervencao intervencao)
    {
        const string sql = @"
            UPDATE Intervencoes
               SET DataIntervencao = @data, DescricaoTrabalho = @descricao, PecasUtilizadas = @pecas,
                   TempoTrabalhoHoras = @tempo, CustoPecas = @custoPecas,
                   CustoMaoObra = @custoMaoObra, Observacoes = @observacoes
             WHERE IdIntervencao = @id";

        Executar(sql,
            ("@data", Formatacao.ParaBaseDados(intervencao.DataIntervencao)),
            ("@descricao", intervencao.DescricaoTrabalho),
            ("@pecas", intervencao.PecasUtilizadas),
            ("@tempo", intervencao.TempoTrabalhoHoras),
            ("@custoPecas", (double)intervencao.CustoPecas),
            ("@custoMaoObra", (double)intervencao.CustoMaoObra),
            ("@observacoes", intervencao.Observacoes),
            ("@id", intervencao.IdIntervencao));
    }

    /// <summary>Elimina a intervenção indicada.</summary>
    public void Eliminar(int idIntervencao)
    {
        const string sql = "DELETE FROM Intervencoes WHERE IdIntervencao = @id";
        Executar(sql, ("@id", idIntervencao));
    }

    /// <summary>Soma peças e mão de obra, devolvendo zero quando não há intervenções.</summary>
    public decimal CalcularTotalReparacao(int idReparacao)
    {
        const string sql = @"
            SELECT COALESCE(SUM(CustoPecas + CustoMaoObra), 0)
              FROM Intervencoes
             WHERE IdReparacao = @id";

        return ParaDecimal(Escalar(sql, ("@id", idReparacao)));
    }

    /// <summary>Mapeia as colunas de SelectBase para uma intervenção.</summary>
    private static Intervencao Mapear(SqliteDataReader leitor) => new()
    {
        IdIntervencao = leitor.GetInt32(0),
        IdReparacao = leitor.GetInt32(1),
        DataIntervencao = Data(leitor, 2),
        DescricaoTrabalho = TextoObrigatorio(leitor, 3),
        PecasUtilizadas = Texto(leitor, 4),
        TempoTrabalhoHoras = ParaDouble(leitor.GetValue(5)),
        CustoPecas = ParaDecimal(leitor.GetValue(6)),
        CustoMaoObra = ParaDecimal(leitor.GetValue(7)),
        Observacoes = Texto(leitor, 8)
    };
}
