using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Equipamento.</summary>
public interface IEquipamentoRepository
{
    /// <summary>Lista equipamentos, opcionalmente filtrados por texto livre ou cliente.</summary>
    List<Equipamento> Listar(string? pesquisa = null, int? clienteId = null);

    /// <summary>Obtem um equipamento pelo identificador (null se nao existir).</summary>
    Equipamento? ObterPorId(int idEquipamento);

    /// <summary>Insere um novo equipamento e devolve o identificador gerado.</summary>
    int Inserir(Equipamento equipamento);

    /// <summary>Atualiza os dados de um equipamento existente.</summary>
    void Atualizar(Equipamento equipamento);

    /// <summary>Elimina um equipamento sem historico de reparacoes.</summary>
    void Eliminar(int idEquipamento);

    /// <summary>Numero de reparacoes registadas para o equipamento.</summary>
    int ContarReparacoes(int idEquipamento);

    /// <summary>Indica se o numero de serie ja pertence a outro equipamento.</summary>
    bool NumeroSerieEmUso(string numeroSerie, int? ignorarEquipamentoId = null);
}
