using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Regras de negocio da entidade Tecnico.</summary>
public sealed class TecnicoService
{
    private readonly ITecnicoRepository _tecnicos;
    private readonly IReparacaoRepository _reparacoes;

    public TecnicoService(ITecnicoRepository tecnicos, IReparacaoRepository reparacoes)
    {
        _tecnicos = tecnicos;
        _reparacoes = reparacoes;
    }

    /// <summary>Lista os tecnicos.</summary>
    public List<Tecnico> Listar(string? pesquisa = null, bool? somenteAtivos = null)
        => _tecnicos.Listar(pesquisa, somenteAtivos);

    /// <summary>Obtem um tecnico.</summary>
    public Tecnico? Obter(int idTecnico) => _tecnicos.ObterPorId(idTecnico);

    /// <summary>Valida e grava um tecnico (novo ou existente).</summary>
    public ResultadoOperacao Guardar(Tecnico tecnico)
    {
        if (tecnico is null) return ResultadoOperacao.Falha("Nenhum tecnico foi fornecido.");

        tecnico.Nome = tecnico.Nome?.Trim() ?? string.Empty;
        tecnico.Especialidade = TextoNormalizado(tecnico.Especialidade);
        tecnico.Telefone = TextoNormalizado(tecnico.Telefone);
        tecnico.Email = TextoNormalizado(tecnico.Email);

        // Valida os dados de contacto antes de distinguir entre criação e atualização.
        if (!Validadores.Obrigatorio(tecnico.Nome, "Nome", out string erro)) return ResultadoOperacao.Falha(erro);
        if (!Validadores.Email(tecnico.Email, "Email", out erro)) return ResultadoOperacao.Falha(erro);
        if (!Validadores.Telefone(tecnico.Telefone, "Telefone", out erro)) return ResultadoOperacao.Falha(erro);

        if (tecnico.IdTecnico == 0)
        {
            int id = _tecnicos.Inserir(tecnico);
            return ResultadoOperacao.Ok($"Tecnico '{tecnico.Nome}' registado com sucesso.", id);
        }

        Tecnico? existente = _tecnicos.ObterPorId(tecnico.IdTecnico);
        if (existente is null)
        {
            return ResultadoOperacao.Falha("O tecnico que pretende alterar ja nao existe na base de dados.");
        }

        _tecnicos.Atualizar(tecnico);
        return ResultadoOperacao.Ok($"Dados do tecnico '{tecnico.Nome}' atualizados com sucesso.", tecnico.IdTecnico);
    }

    /// <summary>Ativa ou desativa um tecnico.</summary>
    public ResultadoOperacao DefinirAtivo(int idTecnico, bool ativo)
    {
        Tecnico? tecnico = _tecnicos.ObterPorId(idTecnico);
        if (tecnico is null)
        {
            return ResultadoOperacao.Falha("O tecnico ja nao existe na base de dados.");
        }

        if (!ativo && _tecnicos.ContarReparacoes(idTecnico) > 0)
        {
            // Desativar e sempre permitido: o historico mantem a identificacao do tecnico.
        }

        _tecnicos.DefinirAtivo(idTecnico, ativo);
        return ativo
            ? ResultadoOperacao.Ok($"Tecnico '{tecnico.Nome}' ativado com sucesso.", idTecnico)
            : ResultadoOperacao.Ok(
                $"Tecnico '{tecnico.Nome}' desativado. Continua visivel no historico das reparacoes anteriores.",
                idTecnico);
    }

    /// <summary>Elimina um tecnico que nao tenha reparacoes atribuidas.</summary>
    public ResultadoOperacao Eliminar(int idTecnico)
    {
        Tecnico? tecnico = _tecnicos.ObterPorId(idTecnico);
        if (tecnico is null)
        {
            return ResultadoOperacao.Falha("O tecnico ja nao existe na base de dados.");
        }

        int totalReparacoes = _tecnicos.ContarReparacoes(idTecnico);
        // A existência de atribuições bloqueia a eliminação; a desativação preserva o histórico.
        if (totalReparacoes > 0)
        {
            return ResultadoOperacao.Falha(
                $"Nao e possivel eliminar o tecnico '{tecnico.Nome}' porque tem {totalReparacoes} " +
                "reparacao(oes) atribuidas. Utilize a desativacao para o remover das novas atribuicoes.");
        }

        _tecnicos.Eliminar(idTecnico);
        return ResultadoOperacao.Ok($"Tecnico '{tecnico.Nome}' eliminado com sucesso.");
    }

    /// <summary>Reparacoes atribuidas a um tecnico.</summary>
    public List<Reparacao> ListarReparacoes(int idTecnico)
        => _reparacoes.Listar(new FiltroReparacao { TecnicoId = idTecnico });

    private static string? TextoNormalizado(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
