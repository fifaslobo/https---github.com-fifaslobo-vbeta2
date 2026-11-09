using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Tecnico.</summary>
public interface ITecnicoRepository
{
    /// <summary>Lista todos os tecnicos, opcionalmente filtrados por nome/especialidade.</summary>
    List<Tecnico> Listar(string? pesquisa = null, bool? somenteAtivos = null);

    /// <summary>Obtem um tecnico pelo identificador (null se nao existir).</summary>
    Tecnico? ObterPorId(int idTecnico);

    /// <summary>Insere um novo tecnico e devolve o identificador gerado.</summary>
    int Inserir(Tecnico tecnico);

    /// <summary>Atualiza os dados de um tecnico existente.</summary>
    void Atualizar(Tecnico tecnico);

    /// <summary>Ativa ou desativa um tecnico.</summary>
    void DefinirAtivo(int idTecnico, bool ativo);

    /// <summary>Elimina um tecnico que nao tenha reparacoes atribuidas.</summary>
    void Eliminar(int idTecnico);

    /// <summary>Numero de reparacoes atribuidas ao tecnico.</summary>
    int ContarReparacoes(int idTecnico);
}
