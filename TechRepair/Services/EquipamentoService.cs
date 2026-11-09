using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Regras de negocio da entidade Equipamento.</summary>
public sealed class EquipamentoService
{
    private readonly IEquipamentoRepository _equipamentos;
    private readonly IClienteRepository _clientes;
    private readonly IReparacaoRepository _reparacoes;

    public EquipamentoService(IEquipamentoRepository equipamentos, IClienteRepository clientes,
        IReparacaoRepository reparacoes)
    {
        _equipamentos = equipamentos;
        _clientes = clientes;
        _reparacoes = reparacoes;
    }

    /// <summary>Lista os equipamentos.</summary>
    public List<Equipamento> Listar(string? pesquisa = null, int? clienteId = null)
        => _equipamentos.Listar(pesquisa, clienteId);

    /// <summary>Obtem um equipamento.</summary>
    public Equipamento? Obter(int idEquipamento) => _equipamentos.ObterPorId(idEquipamento);

    /// <summary>Valida e grava um equipamento (novo ou existente).</summary>
    public ResultadoOperacao Guardar(Equipamento equipamento)
    {
        if (equipamento is null) return ResultadoOperacao.Falha("Nenhum equipamento foi fornecido.");

        equipamento.Marca = equipamento.Marca?.Trim() ?? string.Empty;
        equipamento.TipoEquipamento = equipamento.TipoEquipamento?.Trim() ?? string.Empty;
        equipamento.Modelo = TextoNormalizado(equipamento.Modelo);
        equipamento.NumeroSerie = TextoNormalizado(equipamento.NumeroSerie);
        equipamento.Descricao = TextoNormalizado(equipamento.Descricao);

        // A marca e o tipo são obrigatórios para que o equipamento possa ser identificado nas listagens.
        if (!Validadores.Obrigatorio(equipamento.Marca, "Marca", out string erro))
        {
            return ResultadoOperacao.Falha(erro);
        }
        if (!Validadores.Obrigatorio(equipamento.TipoEquipamento, "Tipo de equipamento", out erro))
        {
            return ResultadoOperacao.Falha(erro);
        }

        if (equipamento.IdCliente <= 0)
        {
            return ResultadoOperacao.Falha("E obrigatorio selecionar o cliente proprietario do equipamento.");
        }

        Cliente? cliente = _clientes.ObterPorId(equipamento.IdCliente);
        if (cliente is null)
        {
            return ResultadoOperacao.Falha("O cliente selecionado nao existe na base de dados.");
        }

        if (!string.IsNullOrWhiteSpace(equipamento.NumeroSerie) &&
            _equipamentos.NumeroSerieEmUso(equipamento.NumeroSerie, equipamento.IdEquipamento == 0
                ? null
                : equipamento.IdEquipamento))
        {
            return ResultadoOperacao.Falha(
                $"O numero de serie '{equipamento.NumeroSerie}' ja esta registado noutro equipamento.");
        }

        if (equipamento.IdEquipamento == 0)
        {
            // Registos novos recebem a data atual apenas quando não foi indicada uma data.
            if (equipamento.DataRegisto == default) equipamento.DataRegisto = DateTime.Today;
            int id = _equipamentos.Inserir(equipamento);
            return ResultadoOperacao.Ok(
                $"Equipamento '{equipamento.DescricaoCompleta}' registado com sucesso.", id);
        }

        Equipamento? existente = _equipamentos.ObterPorId(equipamento.IdEquipamento);
        if (existente is null)
        {
            return ResultadoOperacao.Falha("O equipamento que pretende alterar ja nao existe na base de dados.");
        }

        // Ao editar, preserva a data original quando o formulário não a fornece.
        if (equipamento.DataRegisto == default) equipamento.DataRegisto = existente.DataRegisto;
        _equipamentos.Atualizar(equipamento);
        return ResultadoOperacao.Ok(
            $"Equipamento '{equipamento.DescricaoCompleta}' atualizado com sucesso.", equipamento.IdEquipamento);
    }

    /// <summary>Elimina um equipamento que nao tenha reparacoes associadas.</summary>
    public ResultadoOperacao Eliminar(int idEquipamento)
    {
        Equipamento? equipamento = _equipamentos.ObterPorId(idEquipamento);
        if (equipamento is null)
        {
            return ResultadoOperacao.Falha("O equipamento ja nao existe na base de dados.");
        }

        int totalReparacoes = _equipamentos.ContarReparacoes(idEquipamento);
        // O histórico de reparações impede a remoção silenciosa do equipamento.
        if (totalReparacoes > 0)
        {
            return ResultadoOperacao.Falha(
                $"Nao e possivel eliminar o equipamento '{equipamento.DescricaoCompleta}' porque possui " +
                $"{totalReparacoes} reparacao(oes) no historico. O historico nao pode ser eliminado em silencio.");
        }

        _equipamentos.Eliminar(idEquipamento);
        return ResultadoOperacao.Ok($"Equipamento '{equipamento.DescricaoCompleta}' eliminado com sucesso.");
    }

    /// <summary>Historico de reparacoes de um equipamento.</summary>
    public List<Reparacao> Historico(int idEquipamento) => _reparacoes.ListarPorEquipamento(idEquipamento);

    private static string? TextoNormalizado(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
