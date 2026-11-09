using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Intervencao.</summary>
public interface IIntervencaoRepository
{
    /// <summary>Lista todas as intervencoes de uma reparacao.</summary>
    List<Intervencao> ListarPorReparacao(int idReparacao);

    /// <summary>Obtem uma intervencao pelo identificador (null se nao existir).</summary>
    Intervencao? ObterPorId(int idIntervencao);

    /// <summary>Insere uma nova intervencao e devolve o identificador gerado.</summary>
    int Inserir(Intervencao intervencao);

    /// <summary>Atualiza uma intervencao existente.</summary>
    void Atualizar(Intervencao intervencao);

    /// <summary>Elimina uma intervencao.</summary>
    void Eliminar(int idIntervencao);

    /// <summary>Calcula o custo total da reparacao a partir das intervencoes gravadas.</summary>
    decimal CalcularTotalReparacao(int idReparacao);
}
