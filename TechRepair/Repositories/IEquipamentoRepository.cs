using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Equipamento.</summary>
/// <remarks>Define o contrato de consulta e manutenção de equipamentos e de verificação das suas relações.</remarks>
public interface IEquipamentoRepository
{
    /// <summary>Lista equipamentos, opcionalmente filtrados por texto livre ou cliente.</summary>
    /// <param name="pesquisa">Texto opcional para restringir a pesquisa.</param>
    /// <param name="clienteId">Identificador opcional do cliente a que os equipamentos devem pertencer.</param>
    /// <returns>Equipamentos que satisfazem os critérios; lista vazia se não houver correspondências.</returns>
    List<Equipamento> Listar(string? pesquisa = null, int? clienteId = null);

    /// <summary>Obtem um equipamento pelo identificador (null se nao existir).</summary>
    /// <param name="idEquipamento">Identificador do equipamento a consultar.</param>
    /// <returns>O equipamento correspondente ou <see langword="null"/> quando não existe.</returns>
    Equipamento? ObterPorId(int idEquipamento);

    /// <summary>Insere um novo equipamento e devolve o identificador gerado.</summary>
    /// <param name="equipamento">Dados do equipamento a inserir.</param>
    /// <returns>Identificador atribuído ao novo registo.</returns>
    int Inserir(Equipamento equipamento);

    /// <summary>Atualiza os dados de um equipamento existente.</summary>
    /// <param name="equipamento">Dados actualizados, incluindo o identificador do registo.</param>
    void Atualizar(Equipamento equipamento);

    /// <summary>Elimina um equipamento sem historico de reparacoes.</summary>
    /// <param name="idEquipamento">Identificador do equipamento a eliminar.</param>
    void Eliminar(int idEquipamento);

    /// <summary>Numero de reparacoes registadas para o equipamento.</summary>
    /// <param name="idEquipamento">Identificador do equipamento cujas reparações serão contadas.</param>
    /// <returns>Número de reparações associadas ao equipamento.</returns>
    int ContarReparacoes(int idEquipamento);

    /// <summary>Indica se o numero de serie ja pertence a outro equipamento.</summary>
    /// <param name="numeroSerie">Número de série a verificar.</param>
    /// <param name="ignorarEquipamentoId">Identificador opcional a excluir da verificação, por exemplo durante uma actualização.</param>
    /// <returns><see langword="true"/> se o número de série estiver associado a outro equipamento.</returns>
    bool NumeroSerieEmUso(string numeroSerie, int? ignorarEquipamentoId = null);
}
