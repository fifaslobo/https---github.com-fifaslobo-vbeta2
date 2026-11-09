namespace TechRepair.Services;

/// <summary>Resultado padronizado das operacoes de negocio.</summary>
/// <remarks>Transporta o estado, a mensagem e, quando aplicável, o identificador associados a uma operação de negócio.</remarks>
public class ResultadoOperacao
{
    /// <summary>Inicializa um resultado com o respectivo estado, mensagem e identificador opcional.</summary>
    /// <param name="sucesso">Indica se a operação foi concluída com sucesso.</param>
    /// <param name="mensagem">Texto que descreve o resultado da operação.</param>
    /// <param name="id">Identificador opcional do registo relacionado com a operação.</param>
    private ResultadoOperacao(bool sucesso, string mensagem, int? id = null)
    {
        Sucesso = sucesso;
        Mensagem = mensagem;
        Id = id;
    }

    /// <summary>True quando a operacao foi executada com sucesso.</summary>
    public bool Sucesso { get; }

    /// <summary>Mensagem a apresentar ao utilizador.</summary>
    public string Mensagem { get; }

    /// <summary>Identificador do registo criado ou alterado (quando aplicavel).</summary>
    public int? Id { get; }

    /// <summary>Operacao concluida com sucesso.</summary>
    /// <param name="mensagem">Mensagem associada à operação concluída.</param>
    /// <param name="id">Identificador opcional do registo criado ou alterado.</param>
    /// <returns>Resultado marcado como bem-sucedido.</returns>
    public static ResultadoOperacao Ok(string mensagem, int? id = null) => new(true, mensagem, id);

    /// <summary>Operacao recusada por validacao ou por regras de negocio.</summary>
    /// <param name="mensagem">Motivo ou descrição da operação não realizada.</param>
    /// <returns>Resultado marcado como falhado, sem identificador associado.</returns>
    public static ResultadoOperacao Falha(string mensagem) => new(false, mensagem);
}
