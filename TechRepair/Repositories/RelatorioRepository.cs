using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Implementacao das consultas agregadas do modulo de relatorios.</summary>
public sealed class RelatorioRepository : RepositorioBase, IRelatorioRepository
{
    public RelatorioRepository(DatabaseContext contexto) : base(contexto) { }

    /// <summary>Agrega quantidade e custos por estado e inclui também estados sem registos.</summary>
    public List<ContagemPorEstado> ListarContagemPorEstado()
    {
        const string sql = @"
            SELECT r.Estado AS Estado,
                   COUNT(DISTINCT r.IdReparacao) AS Quantidade,
                   COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS ValorTotal
              FROM Reparacoes r
              LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao
             GROUP BY r.Estado";

        List<(string Estado, int Quantidade, decimal Valor)> linhas = Consultar(sql, leitor => (
            TextoObrigatorio(leitor, 0),
            Convert.ToInt32(leitor.GetValue(1) ?? 0),
            ParaDecimal(leitor.GetValue(2))));

        var resultado = new List<ContagemPorEstado>();

        // DISTINCT evita contar a mesma reparação várias vezes por existir mais do que uma intervenção.
        // Garante que todos os estados obrigatorios aparecem, mesmo sem dados.
        foreach ((EstadoReparacao estado, string texto) in EstadoReparacaoHelper.Todos)
        {
            var linha = linhas.FirstOrDefault(x => EstadoReparacaoHelper.Normalizar(x.Estado) ==
                                                  EstadoReparacaoHelper.Normalizar(texto));
            resultado.Add(new ContagemPorEstado
            {
                Estado = estado,
                EstadoTexto = texto,
                Quantidade = linha.Quantidade,
                ValorTotal = linha.Valor
            });
        }

        return resultado;
    }

    /// <summary>Agrega quantidade e custo das reparações atribuídas a cada técnico.</summary>
    public List<(int IdTecnico, string Nome, int Reparacoes, decimal Valor)> ListarValorPorTecnico()
    {
        const string sql = @"
            SELECT t.IdTecnico, t.Nome,
                   COUNT(DISTINCT r.IdReparacao) AS TotalReparacoes,
                   COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS ValorTotal
              FROM Tecnicos t
              LEFT JOIN Reparacoes r ON r.IdTecnico = t.IdTecnico
              LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao
             GROUP BY t.IdTecnico
             ORDER BY ValorTotal DESC, t.Nome COLLATE NOCASE";

        return Consultar(sql, leitor => (
            leitor.GetInt32(0),
            TextoObrigatorio(leitor, 1),
            Convert.ToInt32(leitor.GetValue(2) ?? 0),
            ParaDecimal(leitor.GetValue(3))));
    }

    /// <summary>Agrega equipamentos, reparações e custos por cliente.</summary>
    public List<(int IdCliente, string Nome, int Equipamentos, int Reparacoes, decimal Valor)> ListarValorPorCliente()
    {
        const string sql = @"
            SELECT c.IdCliente, c.Nome,
                   (SELECT COUNT(*) FROM Equipamentos e WHERE e.IdCliente = c.IdCliente) AS TotalEquipamentos,
                   COUNT(DISTINCT r.IdReparacao) AS TotalReparacoes,
                   COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS ValorTotal
              FROM Clientes c
              LEFT JOIN Equipamentos e ON e.IdCliente = c.IdCliente
              LEFT JOIN Reparacoes r ON r.IdEquipamento = e.IdEquipamento
              LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao
             GROUP BY c.IdCliente
             ORDER BY ValorTotal DESC, c.Nome COLLATE NOCASE";

        return Consultar(sql, leitor => (
            leitor.GetInt32(0),
            TextoObrigatorio(leitor, 1),
            Convert.ToInt32(leitor.GetValue(2) ?? 0),
            Convert.ToInt32(leitor.GetValue(3) ?? 0),
            ParaDecimal(leitor.GetValue(4))));
    }

    /// <summary>Soma os custos das intervenções das reparações dentro dos limites de data indicados.</summary>
    public decimal CalcularValorTotal(DateTime? dataDe, DateTime? dataAte)
    {
        const string sql = @"
            SELECT COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0)
              FROM Intervencoes i
              INNER JOIN Reparacoes r ON r.IdReparacao = i.IdReparacao
             WHERE (@dataDe IS NULL OR date(r.DataEntrada) >= @dataDe)
               AND (@dataAte IS NULL OR date(r.DataEntrada) <= @dataAte)";

        return ParaDecimal(Escalar(sql,
            ("@dataDe", dataDe.HasValue ? Formatacao.ParaBaseDados(dataDe.Value) : null),
            ("@dataAte", dataAte.HasValue ? Formatacao.ParaBaseDados(dataAte.Value) : null)));
    }
}
