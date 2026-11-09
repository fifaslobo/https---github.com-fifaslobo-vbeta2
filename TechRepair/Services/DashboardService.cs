using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Servico do painel inicial.</summary>
/// <remarks>Coordena o acesso aos dados do painel através do repositório, mantendo a camada de apresentação independente da persistência.</remarks>
public sealed class DashboardService
{
    private readonly IDashboardRepository _dashboard;

    /// <summary>Cria o serviço do painel com o repositório responsável pelas consultas.</summary>
    /// <param name="dashboard">Repositório que fornece indicadores e reparações recentes.</param>
    public DashboardService(IDashboardRepository dashboard)
    {
        _dashboard = dashboard;
    }

    /// <summary>Obtem os indicadores calculados a partir da base de dados.</summary>
    /// <returns>Indicadores actuais do painel fornecidos pelo repositório.</returns>
    public IndicadoresPainel ObterIndicadores() => _dashboard.ObterIndicadores();

    /// <summary>Obtem as reparacoes mais recentes.</summary>
    /// <param name="quantidade">Número máximo de reparações a obter; por omissão, são pedidas oito.</param>
    /// <returns>Reparações recentes fornecidas pelo repositório, até ao limite pedido.</returns>
    public List<Reparacao> ObterReparacoesRecentes(int quantidade = 8) => _dashboard.ObterReparacoesRecentes(quantidade);
}
