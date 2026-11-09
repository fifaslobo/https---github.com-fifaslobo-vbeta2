using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Operacoes de acesso a dados da entidade Cliente.</summary>
public interface IClienteRepository
{
    /// <summary>Lista todos os clientes, opcionalmente filtrados por texto livre.</summary>
    List<Cliente> Listar(string? pesquisa = null);

    /// <summary>Obtem um cliente pelo identificador (null se nao existir).</summary>
    Cliente? ObterPorId(int idCliente);

    /// <summary>Insere um novo cliente e devolve o identificador gerado.</summary>
    int Inserir(Cliente cliente);

    /// <summary>Atualiza os dados de um cliente existente.</summary>
    void Atualizar(Cliente cliente);

    /// <summary>Elimina um cliente. A base de dados bloqueia se existirem dependencias.</summary>
    void Eliminar(int idCliente);

    /// <summary>Numero de equipamentos registados para o cliente.</summary>
    int ContarEquipamentos(int idCliente);

    /// <summary>Numero de reparacoes (diretas ou atraves de equipamentos) do cliente.</summary>
    int ContarReparacoes(int idCliente);
}
