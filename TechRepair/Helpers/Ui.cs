using Microsoft.Data.Sqlite;

namespace TechRepair.Helpers;

/// <summary>
/// Mensagens ao utilizador e tratamento centralizado de erros.
/// </summary>
public static class Ui
{
    /// <summary>Mostra uma mensagem de sucesso.</summary>
    public static void Sucesso(string mensagem, string? titulo = null)
        => MessageBox.Show(mensagem, titulo ?? "TechRepair", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Mostra uma mensagem de aviso.</summary>
    public static void Aviso(string mensagem, string? titulo = null)
        => MessageBox.Show(mensagem, titulo ?? "TechRepair", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Mostra uma mensagem de erro.</summary>
    public static void Erro(string mensagem, string? titulo = null)
        => MessageBox.Show(mensagem, titulo ?? "TechRepair", MessageBoxButtons.OK, MessageBoxIcon.Error);

    /// <summary>Mostra uma mensagem de erro com detalhe tecnico opcional.</summary>
    public static void Erro(string mensagem, Exception excecao, string? titulo = null)
    {
        // Acrescenta o código do motor quando o erro tem origem numa operação SQLite.
        string detalhe = $"Erro: {excecao.Message}";
        if (excecao is SqliteException sqlite)
        {
            detalhe += $"\n\nCodigo SQLite: {sqlite.SqliteErrorCode}";
        }
        MessageBox.Show($"{mensagem}\n\n{detalhe}", titulo ?? "TechRepair",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Pede confirmacao ao utilizador antes de uma operacao destrutiva.</summary>
    public static bool Confirmar(string mensagem, string? titulo = null)
    {
        DialogResult resposta = MessageBox.Show(mensagem, titulo ?? "TechRepair - Confirmacao",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        return resposta == DialogResult.Yes;
    }

    /// <summary>Mostra uma pergunta com opcoes Sim/Nao (descricao mais longa).</summary>
    public static bool ConfirmarAcao(string mensagem, string titulo)
    {
        DialogResult resposta = MessageBox.Show(mensagem, titulo,
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        return resposta == DialogResult.Yes;
    }

    /// <summary>Mostra os detalhes de uma excecao de forma legivel.</summary>
    public static void MostrarExcecao(Exception excecao, string contexto)
    {
        string mensagem = $"Ocorreu um erro inesperado durante: {contexto}.\n\n" +
                          $"Mensagem: {excecao.Message}\n\n" +
                          "A operacao foi anulada. Os dados anteriores foram mantidos.";
        MessageBox.Show(mensagem, "TechRepair - Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Tratador global de exceções naointerceptadas da thread de interface.</summary>
    public static void TratarExcecaoGlobal(Exception excecao)
    {
        try
        {
            // Tenta apresentar o contexto completo sem deixar escapar uma segunda exceção.
            MostrarExcecao(excecao, "a operacao em curso");
        }
        catch
        {
            // Ultimo recurso: nao deixar a aplicacao terminar silenciosamente.
            MessageBox.Show($"Erro inesperado: {excecao.Message}", "TechRepair",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
