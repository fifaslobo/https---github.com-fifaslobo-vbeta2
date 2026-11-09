using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Cliente.</summary>
/// <remarks>Define o contrato para consultar e manter clientes, bem como para obter contagens associadas.</remarks>
public interface IClienteRepository
{
    /// <summary>Lista todos os clientes, opcionalmente filtrados por texto livre.</summary>
    /// <param name="pesquisa">Texto opcional usado para restringir os resultados.</param>
    /// <returns>Clientes encontrados; uma lista vazia quando não existem correspondências.</returns>
    List<Cliente> Listar(string? pesquisa = null);

    /// <summary>Obtem um cliente pelo identificador (null se nao existir).</summary>
    /// <param name="idCliente">Identificador do cliente a consultar.</param>
    /// <returns>O cliente correspondente ou <see langword="null"/> quando não existe.</returns>
    Cliente? ObterPorId(int idCliente);

    /// <summary>Insere um novo cliente e devolve o identificador gerado.</summary>
    /// <param name="cliente">Dados do cliente a inserir.</param>
    /// <returns>Identificador atribuído ao novo registo.</returns>
    int Inserir(Cliente cliente);

    /// <summary>Atualiza os dados de um cliente existente.</summary>
    /// <param name="cliente">Dados actualizados, incluindo o identificador do registo.</param>
    void Atualizar(Cliente cliente);

    /// <summary>Elimina um cliente. A base de dados bloqueia se existirem dependencias.</summary>
    /// <param name="idCliente">Identificador do cliente a eliminar.</param>
    void Eliminar(int idCliente);

    /// <summary>Numero de equipamentos registados para o cliente.</summary>
    /// <param name="idCliente">Identificador do cliente cujos equipamentos serão contados.</param>
    /// <returns>Número de equipamentos associados ao cliente.</returns>
    int ContarEquipamentos(int idCliente);

    /// <summary>Numero de reparacoes (diretas ou atraves de equipamentos) do cliente.</summary>
    /// <param name="idCliente">Identificador do cliente cujas reparações serão contadas.</param>
    /// <returns>Número de reparações associadas directa ou indirectamente ao cliente.</returns>
    int ContarReparacoes(int idCliente);
}
