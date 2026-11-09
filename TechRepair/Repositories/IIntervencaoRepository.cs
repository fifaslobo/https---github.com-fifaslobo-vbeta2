using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Intervencao.</summary>
/// <remarks>Define o contrato para manter as intervenções realizadas no âmbito das reparações e consultar os respectivos custos.</remarks>
public interface IIntervencaoRepository
{
    /// <summary>Lista todas as intervencoes de uma reparacao.</summary>
    /// <param name="idReparacao">Identificador da reparação cujas intervenções serão listadas.</param>
    /// <returns>Intervenções da reparação; lista vazia quando não existem.</returns>
    List<Intervencao> ListarPorReparacao(int idReparacao);

    /// <summary>Obtem uma intervencao pelo identificador (null se nao existir).</summary>
    /// <param name="idIntervencao">Identificador da intervenção a consultar.</param>
    /// <returns>A intervenção correspondente ou <see langword="null"/> quando não existe.</returns>
    Intervencao? ObterPorId(int idIntervencao);

    /// <summary>Insere uma nova intervencao e devolve o identificador gerado.</summary>
    /// <param name="intervencao">Dados da intervenção a inserir.</param>
    /// <returns>Identificador atribuído ao novo registo.</returns>
    int Inserir(Intervencao intervencao);

    /// <summary>Atualiza uma intervencao existente.</summary>
    /// <param name="intervencao">Dados actualizados, incluindo o identificador do registo.</param>
    void Atualizar(Intervencao intervencao);

    /// <summary>Elimina uma intervencao.</summary>
    /// <param name="idIntervencao">Identificador da intervenção a eliminar.</param>
    void Eliminar(int idIntervencao);

    /// <summary>Calcula o custo total da reparacao a partir das intervencoes gravadas.</summary>
    /// <param name="idReparacao">Identificador da reparação a contabilizar.</param>
    /// <returns>Soma dos custos das intervenções associadas à reparação.</returns>
    decimal CalcularTotalReparacao(int idReparacao);
}
