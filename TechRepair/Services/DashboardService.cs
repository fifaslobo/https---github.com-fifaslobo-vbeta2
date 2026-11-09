using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Servico do painel inicial.</summary>
public sealed class DashboardService
{
    private readonly IDashboardRepository _dashboard;

    public DashboardService(IDashboardRepository dashboard)
    {
        _dashboard = dashboard;
    }

    /// <summary>Obtem os indicadores calculados a partir da base de dados.</summary>
    public IndicadoresPainel ObterIndicadores() => _dashboard.ObterIndicadores();

    /// <summary>Obtem as reparacoes mais recentes.</summary>
    public List<Reparacao> ObterReparacoesRecentes(int quantidade = 8) => _dashboard.ObterReparacoesRecentes(quantidade);
}
