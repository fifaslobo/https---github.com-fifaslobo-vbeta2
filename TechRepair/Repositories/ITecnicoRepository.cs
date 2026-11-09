using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Tecnico.</summary>
/// <remarks>Define o contrato para consultar e manter técnicos e verificar as reparações que lhes estão atribuídas.</remarks>
public interface ITecnicoRepository
{
    /// <summary>Lista todos os tecnicos, opcionalmente filtrados por nome/especialidade.</summary>
    /// <param name="pesquisa">Texto opcional para pesquisar por nome ou especialidade.</param>
    /// <param name="somenteAtivos">Quando indicado, restringe os resultados a técnicos activos ou inactivos.</param>
    /// <returns>Técnicos que correspondem aos critérios; lista vazia quando não existem correspondências.</returns>
    List<Tecnico> Listar(string? pesquisa = null, bool? somenteAtivos = null);

    /// <summary>Obtem um tecnico pelo identificador (null se nao existir).</summary>
    /// <param name="idTecnico">Identificador do técnico a consultar.</param>
    /// <returns>O técnico correspondente ou <see langword="null"/> quando não existe.</returns>
    Tecnico? ObterPorId(int idTecnico);

    /// <summary>Insere um novo tecnico e devolve o identificador gerado.</summary>
    /// <param name="tecnico">Dados do técnico a inserir.</param>
    /// <returns>Identificador atribuído ao novo registo.</returns>
    int Inserir(Tecnico tecnico);

    /// <summary>Atualiza os dados de um tecnico existente.</summary>
    /// <param name="tecnico">Dados actualizados, incluindo o identificador do registo.</param>
    void Atualizar(Tecnico tecnico);

    /// <summary>Ativa ou desativa um tecnico.</summary>
    /// <param name="idTecnico">Identificador do técnico a alterar.</param>
    /// <param name="ativo">Indica se o técnico deve ficar activo.</param>
    void DefinirAtivo(int idTecnico, bool ativo);

    /// <summary>Elimina um tecnico que nao tenha reparacoes atribuidas.</summary>
    /// <param name="idTecnico">Identificador do técnico a eliminar.</param>
    void Eliminar(int idTecnico);

    /// <summary>Numero de reparacoes atribuidas ao tecnico.</summary>
    /// <param name="idTecnico">Identificador do técnico cujas reparações serão contadas.</param>
    /// <returns>Número de reparações atribuídas ao técnico.</returns>
    int ContarReparacoes(int idTecnico);
}
