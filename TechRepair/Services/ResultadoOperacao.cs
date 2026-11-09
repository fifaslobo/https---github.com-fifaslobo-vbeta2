namespace TechRepair.Services;

/// <summary>Resultado padronizado das operacoes de negocio.</summary>
public class ResultadoOperacao
{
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
    public static ResultadoOperacao Ok(string mensagem, int? id = null) => new(true, mensagem, id);

    /// <summary>Operacao recusada por validacao ou por regras de negocio.</summary>
    public static ResultadoOperacao Falha(string mensagem) => new(false, mensagem);
}
