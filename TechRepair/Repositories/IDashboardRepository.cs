using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Consultas de apoio ao painel inicial.</summary>
public interface IDashboardRepository
{
    /// <summary>Calcula os indicadores do painel a partir dos dados reais da base de dados.</summary>
    IndicadoresPainel ObterIndicadores();

    /// <summary>Lista as reparacoes mais recentes.</summary>
    List<Reparacao> ObterReparacoesRecentes(int quantidade);
}
