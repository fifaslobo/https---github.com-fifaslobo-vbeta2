using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Consultas, filtros e exportacao de resultados.</summary>
public sealed class RelatorioService
{
    private readonly IRelatorioRepository _relatorios;
    private readonly IReparacaoRepository _reparacoes;

    public RelatorioService(IRelatorioRepository relatorios, IReparacaoRepository reparacoes)
    {
        _relatorios = relatorios;
        _reparacoes = reparacoes;
    }

    /// <summary>Executa uma pesquisa de reparacoes com os filtros indicados.</summary>
    public List<Reparacao> Pesquisar(FiltroReparacao filtro) => _reparacoes.Listar(filtro);

    /// <summary>Contagem de reparacoes por estado.</summary>
    public List<ContagemPorEstado> ContagemPorEstado() => _relatorios.ListarContagemPorEstado();

    /// <summary>Valor total e numero de reparacoes por tecnico.</summary>
    public List<(int IdTecnico, string Nome, int Reparacoes, decimal Valor)> ValorPorTecnico()
        => _relatorios.ListarValorPorTecnico();

    /// <summary>Valor total e numero de reparacoes por cliente.</summary>
    public List<(int IdCliente, string Nome, int Equipamentos, int Reparacoes, decimal Valor)> ValorPorCliente()
        => _relatorios.ListarValorPorCliente();

    /// <summary>Valor total das reparacoes no intervalo de datas.</summary>
    public decimal ValorTotal(DateTime? dataDe, DateTime? dataAte) => _relatorios.CalcularValorTotal(dataDe, dataAte);

    /// <summary>Exporta as reparacoes filtradas para um ficheiro CSV compativel com o Excel.</summary>
    public void ExportarReparacoesCsv(string caminhoFicheiro, List<Reparacao> reparacoes)
    {
        var cabecalhos = new[]
        {
            "Nº Reparação", "Cliente", "Equipamento", "Nº Série", "Data Entrada",
            "Data Conclusão", "Estado", "Técnico", "Avaria", "Nº Intervenções", "Valor Total (EUR)"
        };

        var linhas = new List<string[]>(reparacoes.Count);
        // Cada linha segue a mesma ordem dos cabeçalhos e formata datas e valores para exportação.
        foreach (Reparacao reparacao in reparacoes)
        {
            linhas.Add(new[]
            {
                reparacao.Numero,
                reparacao.NomeCliente,
                reparacao.EquipamentoDescricao,
                reparacao.NumeroSerie ?? string.Empty,
                Formatacao.Data(reparacao.DataEntrada),
                Formatacao.Data(reparacao.DataConclusao),
                reparacao.EstadoTexto,
                reparacao.TecnicoTexto,
                reparacao.DescricaoAvaria,
                reparacao.TotalIntervencoes.ToString(),
                reparacao.CustoTotal.ToString("0.00", Formatacao.Cultura)
            });
        }

        CsvExporter.Exportar(caminhoFicheiro, cabecalhos, linhas);
    }

    /// <summary>Exporta a contagem por estado para CSV.</summary>
    public void ExportarContagemPorEstadoCsv(string caminhoFicheiro, List<ContagemPorEstado> contagens)
    {
        var cabecalhos = new[] { "Estado", "Nº Reparações", "Valor Total (EUR)" };

        var linhas = new List<string[]>(contagens.Count);
        // Converte cada agregado numa linha simples antes de delegar a escrita CSV.
        foreach (ContagemPorEstado contagem in contagens)
        {
            linhas.Add(new[]
            {
                contagem.EstadoTexto,
                contagem.Quantidade.ToString(),
                contagem.ValorTotal.ToString("0.00", Formatacao.Cultura)
            });
        }

        CsvExporter.Exportar(caminhoFicheiro, cabecalhos, linhas);
    }
}
