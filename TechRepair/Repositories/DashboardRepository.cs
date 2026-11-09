using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Consultas agregadas para o painel inicial.</summary>
public sealed class DashboardRepository : RepositorioBase, IDashboardRepository
{
    public DashboardRepository(DatabaseContext contexto) : base(contexto) { }

    public IndicadoresPainel ObterIndicadores()
    {
        // Calcula contagens independentes por entidade e por grupo de estados operacionais.
        var indicadores = new IndicadoresPainel
        {
            TotalClientes = Contar("SELECT COUNT(*) FROM Clientes"),
            TotalEquipamentos = Contar("SELECT COUNT(*) FROM Equipamentos"),
            TotalTecnicos = Contar("SELECT COUNT(*) FROM Tecnicos"),
            TecnicosAtivos = Contar("SELECT COUNT(*) FROM Tecnicos WHERE Ativo = 1"),
            TotalReparacoes = Contar("SELECT COUNT(*) FROM Reparacoes"),
            ReparacoesEmCurso = Contar(
                "SELECT COUNT(*) FROM Reparacoes WHERE Estado IN ('A aguardar diagnóstico', 'Em reparação')"),
            ReparacoesAguardarPecas = Contar(
                "SELECT COUNT(*) FROM Reparacoes WHERE Estado = 'A aguardar peças'"),
            ReparacoesConcluidas = Contar(
                "SELECT COUNT(*) FROM Reparacoes WHERE Estado = 'Concluída'"),
            ReparacoesEntregues = Contar(
                "SELECT COUNT(*) FROM Reparacoes WHERE Estado = 'Entregue ao cliente'")
        };

        // Os custos são somados a partir das intervenções, a única origem dos valores faturáveis.
        indicadores.ValorTotalReparacoes = ParaDecimal(Escalar(
            "SELECT COALESCE(SUM(CustoPecas + CustoMaoObra), 0) FROM Intervencoes"));

        indicadores.ValorEmCurso = ParaDecimal(Escalar(@"
            SELECT COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0)
              FROM Intervencoes i
              INNER JOIN Reparacoes r ON r.IdReparacao = i.IdReparacao
             WHERE r.Estado IN ('A aguardar diagnóstico', 'Em reparação', 'A aguardar peças')"));

        return indicadores;
    }

    public List<Reparacao> ObterReparacoesRecentes(int quantidade)
    {
        // Um limite não positivo usa o valor predefinido para evitar uma listagem vazia acidental.
        if (quantidade <= 0) quantidade = 5;

        const string sql = @"
            SELECT r.IdReparacao, r.IdEquipamento, r.IdTecnico, r.DataEntrada, r.DataConclusao,
                   r.DescricaoAvaria, r.Diagnostico, r.Estado, r.Observacoes,
                   c.Nome AS NomeCliente,
                   e.Marca || CASE WHEN e.Modelo IS NOT NULL AND e.Modelo <> ''
                                   THEN ' ' || e.Modelo ELSE '' END || ' (' || e.TipoEquipamento || ')'
                       AS EquipamentoDescricao,
                   e.NumeroSerie,
                   t.Nome AS NomeTecnico,
                   COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS CustoTotal,
                   COUNT(i.IdIntervencao) AS TotalIntervencoes
              FROM Reparacoes r
              INNER JOIN Equipamentos e ON e.IdEquipamento = r.IdEquipamento
              INNER JOIN Clientes c ON c.IdCliente = e.IdCliente
              LEFT JOIN Tecnicos t ON t.IdTecnico = r.IdTecnico
              LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao
             GROUP BY r.IdReparacao
             ORDER BY r.DataEntrada DESC, r.IdReparacao DESC
             LIMIT @limite";

        return Consultar(sql, Mapear, ("@limite", quantidade));
    }

    /// <summary>Executa uma consulta de contagem e converte o resultado para inteiro.</summary>
    private int Contar(string sql)
    {
        object? resultado = Escalar(sql);
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Converte a projeção da consulta de reparações recentes no modelo de domínio.</summary>
    private static Reparacao Mapear(SqliteDataReader leitor) => new()
    {
        IdReparacao = leitor.GetInt32(0),
        IdEquipamento = leitor.GetInt32(1),
        IdTecnico = leitor.IsDBNull(2) ? null : leitor.GetInt32(2),
        DataEntrada = Data(leitor, 3),
        DataConclusao = DataOpcional(leitor, 4),
        DescricaoAvaria = TextoObrigatorio(leitor, 5),
        Diagnostico = Texto(leitor, 6),
        Estado = EstadoReparacaoHelper.FromTexto(leitor.GetString(7)),
        Observacoes = Texto(leitor, 8),
        NomeCliente = TextoObrigatorio(leitor, 9),
        EquipamentoDescricao = TextoObrigatorio(leitor, 10),
        NumeroSerie = Texto(leitor, 11),
        NomeTecnico = Texto(leitor, 12),
        CustoTotal = ParaDecimal(leitor.GetValue(13)),
        TotalIntervencoes = Convert.ToInt32(leitor.GetValue(14) ?? 0)
    };
}
