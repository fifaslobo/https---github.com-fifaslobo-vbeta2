using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>Regras de negocio da entidade Intervencao e calculo dos custos.</summary>
public sealed class IntervencaoService
{
    private readonly IIntervencaoRepository _intervencoes;
    private readonly IReparacaoRepository _reparacoes;

    public IntervencaoService(IIntervencaoRepository intervencoes, IReparacaoRepository reparacoes)
    {
        _intervencoes = intervencoes;
        _reparacoes = reparacoes;
    }

    /// <summary>Lista as intervencoes de uma reparacao.</summary>
    public List<Intervencao> Listar(int idReparacao) => _intervencoes.ListarPorReparacao(idReparacao);

    /// <summary>Obtem uma intervencao.</summary>
    public Intervencao? Obter(int idIntervencao) => _intervencoes.ObterPorId(idIntervencao);

    /// <summary>Valida e grava uma intervencao (nova ou existente).</summary>
    public ResultadoOperacao Guardar(Intervencao intervencao)
    {
        if (intervencao is null) return ResultadoOperacao.Falha("Nenhuma intervencao foi fornecida.");

        intervencao.DescricaoTrabalho = intervencao.DescricaoTrabalho?.Trim() ?? string.Empty;
        intervencao.PecasUtilizadas = TextoNormalizado(intervencao.PecasUtilizadas);
        intervencao.Observacoes = TextoNormalizado(intervencao.Observacoes);

        // Confirma o conteúdo obrigatório e a existência da reparação proprietária.
        if (!Validadores.Obrigatorio(intervencao.DescricaoTrabalho, "Descricao do trabalho", out string erro))
        {
            return ResultadoOperacao.Falha(erro);
        }

        if (intervencao.IdReparacao <= 0)
        {
            return ResultadoOperacao.Falha("A intervencao tem de estar associada a uma reparacao valida.");
        }

        if (_reparacoes.ObterPorId(intervencao.IdReparacao) is null)
        {
            return ResultadoOperacao.Falha("A reparacao associada a esta intervencao nao existe.");
        }

        // A data tem de ser válida e não pode estar no futuro.
        if (!Validadores.DataValida(intervencao.DataIntervencao, "Data da intervencao", out erro))
        {
            return ResultadoOperacao.Falha(erro);
        }
        if (!Validadores.DataValida(intervencao.DataIntervencao, "Data da intervencao", out erro, permitirFuturo: false))
        {
            return ResultadoOperacao.Falha(erro);
        }

        // Impede valores negativos no tempo de trabalho e nos dois componentes do custo.
        if (!Validadores.HorasNaoNegativas(intervencao.TempoTrabalhoHoras, "Tempo de trabalho", out erro))
        {
            return ResultadoOperacao.Falha(erro);
        }
        if (!Validadores.ValorNaoNegativo(intervencao.CustoPecas, "Custo das pecas", out erro))
        {
            return ResultadoOperacao.Falha(erro);
        }
        if (!Validadores.ValorNaoNegativo(intervencao.CustoMaoObra, "Custo da mao de obra", out erro))
        {
            return ResultadoOperacao.Falha(erro);
        }

        if (intervencao.IdIntervencao == 0)
        {
            // Separa a criação da atualização para devolver a identificação adequada em cada caso.
            int id = _intervencoes.Inserir(intervencao);
            return ResultadoOperacao.Ok(
                $"Intervencao registada com sucesso. Custo: {Formatacao.Dinheiro(intervencao.CustoTotal)}.", id);
        }

        if (_intervencoes.ObterPorId(intervencao.IdIntervencao) is null)
        {
            return ResultadoOperacao.Falha("A intervencao que pretende alterar ja nao existe na base de dados.");
        }

        _intervencoes.Atualizar(intervencao);
        return ResultadoOperacao.Ok(
            $"Intervencao atualizada com sucesso. Custo: {Formatacao.Dinheiro(intervencao.CustoTotal)}.",
            intervencao.IdIntervencao);
    }

    /// <summary>Elimina uma intervencao.</summary>
    public ResultadoOperacao Eliminar(int idIntervencao)
    {
        Intervencao? intervencao = _intervencoes.ObterPorId(idIntervencao);
        if (intervencao is null)
        {
            return ResultadoOperacao.Falha("A intervencao ja nao existe na base de dados.");
        }

        _intervencoes.Eliminar(idIntervencao);
        return ResultadoOperacao.Ok(
            $"Intervencao eliminada. Custo da intervencao: {Formatacao.Dinheiro(intervencao.CustoTotal)}.");
    }

    /// <summary>Calcula o custo total da reparacao a partir das intervencoes gravadas.</summary>
    public decimal CalcularTotalReparacao(int idReparacao) => _intervencoes.CalcularTotalReparacao(idReparacao);

    private static string? TextoNormalizado(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
