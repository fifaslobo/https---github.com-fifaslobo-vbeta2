using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Reparacao.</summary>
public interface IReparacaoRepository
{
    /// <summary>Lista reparacoes aplicando os filtros indicados.</summary>
    List<Reparacao> Listar(FiltroReparacao? filtro = null);

    /// <summary>Obtem uma reparacao pelo identificador (null se nao existir).</summary>
    Reparacao? ObterPorId(int idReparacao);

    /// <summary>Insere uma nova reparacao e devolve o identificador gerado.</summary>
    int Inserir(Reparacao reparacao);

    /// <summary>Atualiza uma reparacao existente.</summary>
    void Atualizar(Reparacao reparacao);

    /// <summary>Atualiza apenas o estado e a data de conclusao.</summary>
    void AtualizarEstado(int idReparacao, EstadoReparacao estado, DateTime? dataConclusao);

    /// <summary>Atribui (ou remove) o tecnico responsavel de uma reparacao.</summary>
    void AtribuirTecnico(int idReparacao, int? idTecnico);

    /// <summary>Elimina uma reparacao (as intervencoes associados sao removidas em cascata).</summary>
    void Eliminar(int idReparacao);

    /// <summary>Lista as reparacoes de um equipamento especifico (historico).</summary>
    List<Reparacao> ListarPorEquipamento(int idEquipamento);
}
