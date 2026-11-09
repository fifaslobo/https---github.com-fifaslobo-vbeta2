using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Regras de negocio da entidade Cliente.</summary>
public sealed class ClienteService
{
    private readonly IClienteRepository _clientes;
    private readonly IEquipamentoRepository _equipamentos;
    private readonly IReparacaoRepository _reparacoes;

    public ClienteService(IClienteRepository clientes, IEquipamentoRepository equipamentos,
        IReparacaoRepository reparacoes)
    {
        _clientes = clientes;
        _equipamentos = equipamentos;
        _reparacoes = reparacoes;
    }

    /// <summary>Lista os clientes, opcionalmente filtrados.</summary>
    public List<Cliente> Listar(string? pesquisa = null) => _clientes.Listar(pesquisa);

    /// <summary>Obtem um cliente.</summary>
    public Cliente? Obter(int idCliente) => _clientes.ObterPorId(idCliente);

    /// <summary>Valida e grava um cliente (novo ou existente).</summary>
    public ResultadoOperacao Guardar(Cliente cliente)
    {
        if (cliente is null) return ResultadoOperacao.Falha("Nenhum cliente foi fornecido.");

        cliente.Nome = cliente.Nome?.Trim() ?? string.Empty;
        cliente.Nif = TextoNormalizado(cliente.Nif);
        cliente.Telefone = TextoNormalizado(cliente.Telefone);
        cliente.Email = TextoNormalizado(cliente.Email);
        cliente.Morada = TextoNormalizado(cliente.Morada);

        // Valida primeiro os campos de identificação e contacto antes de consultar ou gravar dados.
        if (!Validadores.Obrigatorio(cliente.Nome, "Nome", out string erro)) return ResultadoOperacao.Falha(erro);
        if (cliente.Nome.Length > 120) return ResultadoOperacao.Falha("O nome do cliente nao pode exceder 120 caracteres.");
        if (!Validadores.Nif(cliente.Nif, "NIF", out erro)) return ResultadoOperacao.Falha(erro);
        if (!Validadores.Email(cliente.Email, "Email", out erro)) return ResultadoOperacao.Falha(erro);
        if (!Validadores.Telefone(cliente.Telefone, "Telefone", out erro)) return ResultadoOperacao.Falha(erro);

        if (cliente.IdCliente == 0)
        {
            // A data é atribuída apenas quando não veio preenchida por quem chamou o serviço.
            if (cliente.DataRegisto == default) cliente.DataRegisto = DateTime.Today;
            int id = _clientes.Inserir(cliente);
            return ResultadoOperacao.Ok($"Cliente '{cliente.Nome}' registado com sucesso.", id);
        }

        Cliente? existente = _clientes.ObterPorId(cliente.IdCliente);
        if (existente is null)
        {
            return ResultadoOperacao.Falha("O cliente que pretende alterar ja nao existe na base de dados.");
        }

        if (cliente.DataRegisto == default) cliente.DataRegisto = existente.DataRegisto;
        _clientes.Atualizar(cliente);
        return ResultadoOperacao.Ok($"Dados do cliente '{cliente.Nome}' atualizados com sucesso.", cliente.IdCliente);
    }

    /// <summary>
    /// Elimina um cliente. A operacao e recusada quando existem equipamentos
    /// ou reparacoes associados, de forma a nunca perder historico em silencio.
    /// </summary>
    public ResultadoOperacao Eliminar(int idCliente)
    {
        Cliente? cliente = _clientes.ObterPorId(idCliente);
        if (cliente is null)
        {
            return ResultadoOperacao.Falha("O cliente ja nao existe na base de dados.");
        }

        int totalEquipamentos = _clientes.ContarEquipamentos(idCliente);
        int totalReparacoes = _clientes.ContarReparacoes(idCliente);

        // Impede a eliminação enquanto houver registos dependentes que constituam histórico.
        if (totalEquipamentos > 0 || totalReparacoes > 0)
        {
            string detalhes = string.Empty;
            if (totalEquipamentos > 0)
            {
                detalhes += $"{totalEquipamentos} equipamento(s) registado(s)";
            }
            if (totalReparacoes > 0)
            {
                if (detalhes.Length > 0) detalhes += " e ";
                detalhes += $"{totalReparacoes} reparacao(oes) no historico";
            }

            return ResultadoOperacao.Falha(
                $"Nao e possivel eliminar o cliente '{cliente.Nome}' porque existem {detalhes} " +
                "associados. Elimine ou transfira primeiro esses registos para preservar o historico.");
        }

        _clientes.Eliminar(idCliente);
        return ResultadoOperacao.Ok($"Cliente '{cliente.Nome}' eliminado com sucesso.");
    }

    /// <summary>Constroi a ficha completa do cliente: dados, equipamentos e reparacoes.</summary>
    public ClienteDetalhe ObterFicha(int idCliente)
    {
        var ficha = new ClienteDetalhe
        {
            Cliente = _clientes.ObterPorId(idCliente) ?? new Cliente()
        };

        ficha.Equipamentos = _equipamentos.Listar(clienteId: idCliente);

        // Reúne o histórico de cada equipamento e calcula o valor a partir das intervenções devolvidas.
        foreach (Equipamento equipamento in ficha.Equipamentos)
        {
            List<Reparacao> doEquipamento = _reparacoes.ListarPorEquipamento(equipamento.IdEquipamento);
            ficha.Reparacoes.AddRange(doEquipamento);
        }

        ficha.ValorTotalReparacoes = ficha.Reparacoes.Sum(r => r.CustoTotal);
        return ficha;
    }

    private static string? TextoNormalizado(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
