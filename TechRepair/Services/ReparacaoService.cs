using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Regras de negocio da entidade Reparacao, incluindo o fluxo de estados.</summary>
public sealed class ReparacaoService
{
    private readonly IReparacaoRepository _reparacoes;
    private readonly IEquipamentoRepository _equipamentos;
    private readonly ITecnicoRepository _tecnicos;

    public ReparacaoService(IReparacaoRepository reparacoes, IEquipamentoRepository equipamentos,
        ITecnicoRepository tecnicos)
    {
        _reparacoes = reparacoes;
        _equipamentos = equipamentos;
        _tecnicos = tecnicos;
    }

    /// <summary>Lista as reparacoes aplicando os filtros indicados.</summary>
    public List<Reparacao> Listar(FiltroReparacao? filtro = null) => _reparacoes.Listar(filtro);

    /// <summary>Obtem uma reparacao.</summary>
    public Reparacao? Obter(int idReparacao) => _reparacoes.ObterPorId(idReparacao);

    /// <summary>Valida e grava uma reparacao (nova ou existente).</summary>
    public ResultadoOperacao Guardar(Reparacao reparacao)
    {
        if (reparacao is null) return ResultadoOperacao.Falha("Nenhuma reparacao foi fornecida.");

        reparacao.DescricaoAvaria = reparacao.DescricaoAvaria?.Trim() ?? string.Empty;
        reparacao.Diagnostico = TextoNormalizado(reparacao.Diagnostico);
        reparacao.Observacoes = TextoNormalizado(reparacao.Observacoes);

        // A avaria é indispensável; o equipamento tem de existir para evitar ordens sem proprietário.
        if (!Validadores.Obrigatorio(reparacao.DescricaoAvaria, "Descricao da avaria", out string erro))
        {
            return ResultadoOperacao.Falha(erro);
        }
        if (reparacao.IdEquipamento <= 0)
        {
            return ResultadoOperacao.Falha("E obrigatorio selecionar o equipamento a reparar.");
        }

        Equipamento? equipamento = _equipamentos.ObterPorId(reparacao.IdEquipamento);
        if (equipamento is null)
        {
            return ResultadoOperacao.Falha("O equipamento selecionado nao existe na base de dados.");
        }

        // Valida o formato/intervalo e rejeita separadamente uma data de entrada futura.
        if (!Validadores.DataValida(reparacao.DataEntrada, "Data de entrada", out erro))
        {
            return ResultadoOperacao.Falha(erro);
        }
        if (!Validadores.DataValida(reparacao.DataEntrada, "Data de entrada", out erro, permitirFuturo: false))
        {
            return ResultadoOperacao.Falha(erro);
        }

        if (reparacao.IdTecnico.HasValue)
        {
            // Um técnico inativo pode manter uma atribuição existente, mas não receber uma nova ordem.
            Tecnico? tecnico = _tecnicos.ObterPorId(reparacao.IdTecnico.Value);
            if (tecnico is null)
            {
                return ResultadoOperacao.Falha("O tecnico selecionado nao existe na base de dados.");
            }
            if (!tecnico.Ativo && reparacao.IdReparacao == 0)
            {
                return ResultadoOperacao.Falha(
                    $"O tecnico '{tecnico.Nome}' esta inativo e nao pode receber novas atribuicoes.");
            }
        }

        if (reparacao.IdReparacao == 0)
        {
            // A criação normaliza a data e mantém a conclusão alinhada com o estado inicial.
            reparacao.DataEntrada = reparacao.DataEntrada.Date;
            if (EstadoReparacaoHelper.EstaFinalizada(reparacao.Estado))
            {
                reparacao.DataConclusao = DateTime.Today;
            }
            else
            {
                reparacao.DataConclusao = null;
            }

            int id = _reparacoes.Inserir(reparacao);
            return ResultadoOperacao.Ok($"Reparacao {reparacao.Numero} aberta com sucesso.", id);
        }

        Reparacao? existente = _reparacoes.ObterPorId(reparacao.IdReparacao);
        if (existente is null)
        {
            return ResultadoOperacao.Falha("A reparacao que pretende alterar ja nao existe na base de dados.");
        }

        reparacao.DataEntrada = reparacao.DataEntrada.Date;

        // A data de conclusao mantem-se coerente com o estado escolhido.
        if (EstadoReparacaoHelper.EstaFinalizada(reparacao.Estado))
        {
            // Mantém uma conclusão já registada; caso contrário, usa a data atual.
            reparacao.DataConclusao ??= existente.DataConclusao ?? DateTime.Today;
        }
        else
        {
            reparacao.DataConclusao = null;
        }

        if (!Validadores.DataPosterior(reparacao.DataEntrada, reparacao.DataConclusao, "Data de conclusao", out erro))
        {
            return ResultadoOperacao.Falha(erro);
        }

        _reparacoes.Atualizar(reparacao);
        return ResultadoOperacao.Ok($"Reparacao {reparacao.Numero} atualizada com sucesso.", reparacao.IdReparacao);
    }

    /// <summary>
    /// Altera o estado de uma reparacao, mantendo coerente a data de conclusao.
    /// A operacao e executada dentro de uma transacao.
    /// </summary>
    public ResultadoOperacao AlterarEstado(int idReparacao, EstadoReparacao novoEstado)
    {
        Reparacao? reparacao = _reparacoes.ObterPorId(idReparacao);
        if (reparacao is null)
        {
            return ResultadoOperacao.Falha("A reparacao ja nao existe na base de dados.");
        }

        if (reparacao.Estado == novoEstado)
        {
            return ResultadoOperacao.Ok($"A reparacao {reparacao.Numero} ja se encontra no estado '{novoEstado}'.");
        }

        DateTime? dataConclusao;
        if (EstadoReparacaoHelper.EstaFinalizada(novoEstado))
        {
            // Ao entrar num estado final, a data de conclusao passa a ser a data de hoje.
            dataConclusao = DateTime.Today;
        }
        else
        {
            // Ao sair de um estado final, a data de conclusao deixa de ser valida.
            dataConclusao = null;
        }

        if (!Validadores.DataPosterior(reparacao.DataEntrada, dataConclusao, "Data de conclusao", out string erro))
        {
            return ResultadoOperacao.Falha(erro);
        }

        _reparacoes.AtualizarEstado(idReparacao, novoEstado, dataConclusao);

        string mensagem = dataConclusao.HasValue
            ? $"Reparacao {reparacao.Numero} marcada como '{EstadoReparacaoHelper.Texto(novoEstado)}' " +
              $"em {Formatacao.Data(dataConclusao.Value)}."
            : $"Reparacao {reparacao.Numero} marcada como '{EstadoReparacaoHelper.Texto(novoEstado)}'.";

        return ResultadoOperacao.Ok(mensagem, idReparacao);
    }

    /// <summary>Atribui ou remove o tecnico responsavel de uma reparacao.</summary>
    public ResultadoOperacao AtribuirTecnico(int idReparacao, int? idTecnico)
    {
        Reparacao? reparacao = _reparacoes.ObterPorId(idReparacao);
        if (reparacao is null)
        {
            return ResultadoOperacao.Falha("A reparacao ja nao existe na base de dados.");
        }

        if (idTecnico.HasValue)
        {
            // Só técnicos existentes e ativos podem receber novas atribuições.
            Tecnico? tecnico = _tecnicos.ObterPorId(idTecnico.Value);
            if (tecnico is null)
            {
                return ResultadoOperacao.Falha("O tecnico selecionado nao existe na base de dados.");
            }
            if (!tecnico.Ativo)
            {
                return ResultadoOperacao.Falha(
                    $"O tecnico '{tecnico.Nome}' esta inativo e nao pode receber novas atribuicoes.");
            }

            _reparacoes.AtribuirTecnico(idReparacao, idTecnico);
            return ResultadoOperacao.Ok($"Tecnico '{tecnico.Nome}' atribuido a {reparacao.Numero}.", idReparacao);
        }

        _reparacoes.AtribuirTecnico(idReparacao, null);
        return ResultadoOperacao.Ok($"O tecnico responsavel de {reparacao.Numero} foi removido.", idReparacao);
    }

    /// <summary>Elimina uma reparacao e as respetivas intervencoes.</summary>
    public ResultadoOperacao Eliminar(int idReparacao)
    {
        Reparacao? reparacao = _reparacoes.ObterPorId(idReparacao);
        if (reparacao is null)
        {
            return ResultadoOperacao.Falha("A reparacao ja nao existe na base de dados.");
        }

        _reparacoes.Eliminar(idReparacao);
        return ResultadoOperacao.Ok($"Reparacao {reparacao.Numero} e as respetivas intervencoes foram eliminadas.");
    }

    private static string? TextoNormalizado(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
