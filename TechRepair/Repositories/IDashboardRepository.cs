using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Consultas de apoio ao painel inicial.</summary>
/// <remarks>Define as consultas agregadas necessárias para apresentar indicadores e reparações recentes no painel.</remarks>
public interface IDashboardRepository
{
    /// <summary>Calcula os indicadores do painel a partir dos dados reais da base de dados.</summary>
    /// <returns>Conjunto de indicadores do painel calculados a partir dos dados persistidos.</returns>
    IndicadoresPainel ObterIndicadores();

    /// <summary>Lista as reparacoes mais recentes.</summary>
    /// <param name="quantidade">Número máximo de reparações a devolver.</param>
    /// <returns>Até à quantidade pedida de reparações recentes, ou uma lista vazia se não houver registos.</returns>
    List<Reparacao> ObterReparacoesRecentes(int quantidade);
}
