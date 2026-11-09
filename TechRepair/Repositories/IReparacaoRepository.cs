using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Reparacao.</summary>
/// <remarks>Define o contrato para pesquisar e manter reparações, incluindo o seu estado, atribuição técnica e histórico por equipamento.</remarks>
public interface IReparacaoRepository
{
    /// <summary>Lista reparacoes aplicando os filtros indicados.</summary>
    /// <param name="filtro">Critérios opcionais combináveis para restringir a lista; <see langword="null"/> significa sem filtros.</param>
    /// <returns>Reparações correspondentes aos critérios; lista vazia quando não existem correspondências.</returns>
    List<Reparacao> Listar(FiltroReparacao? filtro = null);

    /// <summary>Obtem uma reparacao pelo identificador (null se nao existir).</summary>
    /// <param name="idReparacao">Identificador da reparação a consultar.</param>
    /// <returns>A reparação correspondente ou <see langword="null"/> quando não existe.</returns>
    Reparacao? ObterPorId(int idReparacao);

    /// <summary>Insere uma nova reparacao e devolve o identificador gerado.</summary>
    /// <param name="reparacao">Dados da reparação a inserir.</param>
    /// <returns>Identificador atribuído ao novo registo.</returns>
    int Inserir(Reparacao reparacao);

    /// <summary>Atualiza uma reparacao existente.</summary>
    /// <param name="reparacao">Dados actualizados, incluindo o identificador do registo.</param>
    void Atualizar(Reparacao reparacao);

    /// <summary>Atualiza apenas o estado e a data de conclusao.</summary>
    /// <param name="idReparacao">Identificador da reparação a alterar.</param>
    /// <param name="estado">Novo estado da reparação.</param>
    /// <param name="dataConclusao">Data de conclusão, ou <see langword="null"/> se ainda não estiver concluída.</param>
    void AtualizarEstado(int idReparacao, EstadoReparacao estado, DateTime? dataConclusao);

    /// <summary>Atribui (ou remove) o tecnico responsavel de uma reparacao.</summary>
    /// <param name="idReparacao">Identificador da reparação a actualizar.</param>
    /// <param name="idTecnico">Identificador do técnico responsável, ou <see langword="null"/> para remover a atribuição.</param>
    void AtribuirTecnico(int idReparacao, int? idTecnico);

    /// <summary>Elimina uma reparacao (as intervencoes associados sao removidas em cascata).</summary>
    /// <param name="idReparacao">Identificador da reparação a eliminar.</param>
    void Eliminar(int idReparacao);

    /// <summary>Lista as reparacoes de um equipamento especifico (historico).</summary>
    /// <param name="idEquipamento">Identificador do equipamento cujo histórico será consultado.</param>
    /// <returns>Reparações associadas ao equipamento; lista vazia quando não existem.</returns>
    List<Reparacao> ListarPorEquipamento(int idEquipamento);
}
