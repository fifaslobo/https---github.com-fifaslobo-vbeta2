using Microsoft.Data.Sqlite;
using TechRepair.Helpers;

namespace TechRepair.Database;

/// <summary>
/// Metodos comuns a todos os repositorios: execucao de comandos parametrizados,
/// leitura de conjuntos de resultados e execucao de transacoes.
/// </summary>
public abstract class RepositorioBase
{
    protected RepositorioBase(DatabaseContext contexto)
    {
        Contexto = contexto;
    }

    protected DatabaseContext Contexto { get; }

    /// <summary>Executa um comando que nao devolve linhas.</summary>
    protected int Executar(string sql, params (string Nome, object? Valor)[] parametros)
    {
        // Mantém a ligação e o comando limitados à operação que os utiliza.
        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql, parametros);
        return comando.ExecuteNonQuery();
    }

    /// <summary>Executa um comando que devolve um unico escalar (COUNT, SUM, MAX...).</summary>
    protected object? Escalar(string sql, params (string Nome, object? Valor)[] parametros)
    {
        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql, parametros);
        object? resultado = comando.ExecuteScalar();
        return resultado == DBNull.Value ? null : resultado;
    }

    /// <summary>Executa uma consulta e mapeia cada linha com a funcao <paramref name="mapeador"/>.</summary>
    protected List<T> Consultar<T>(string sql, Func<SqliteDataReader, T> mapeador,
        params (string Nome, object? Valor)[] parametros)
    {
        var resultados = new List<T>();
        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql, parametros);
        using SqliteDataReader leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            resultados.Add(mapeador(leitor));
        }
        return resultados;
    }

    /// <summary>Executa uma consulta que devolve no maximo uma linha.</summary>
    protected T? ConsultarUm<T>(string sql, Func<SqliteDataReader, T> mapeador,
        params (string Nome, object? Valor)[] parametros)
        where T : class
    {
        List<T> resultados = Consultar(sql, mapeador, parametros);
        return resultados.Count > 0 ? resultados[0] : null;
    }

    /// <summary>
    /// Executa a acao dentro de uma transacao. Se alguma operacao falhar,
    /// todas as alteracoes sao revertidas.
    /// </summary>
    protected void EmTransacao(Action<SqliteConnection, SqliteTransaction> acao)
    {
        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteTransaction transacao = ligacao.BeginTransaction();
        try
        {
            // Só confirma o conjunto de alterações quando a ação termina sem erros.
            acao(ligacao, transacao);
            transacao.Commit();
        }
        catch
        {
            try { transacao.Rollback(); } catch (SqliteException) { /* a transacao ja pode ter sido anulada */ }
            throw;
        }
    }

    /// <summary>Cria um comando com parametros parametrizados (previne SQL injection).</summary>
    protected static SqliteCommand CriarComando(SqliteConnection ligacao, SqliteTransaction? transacao,
        string sql, params (string Nome, object? Valor)[] parametros)
    {
        // Associa a transação, se existir, e envia os valores como parâmetros SQL.
        SqliteCommand comando = ligacao.CreateCommand();
        comando.CommandText = sql;
        if (transacao is not null)
        {
            comando.Transaction = transacao;
        }

        foreach ((string nome, object? valor) in parametros)
        {
            comando.Parameters.AddWithValue(nome, valor ?? DBNull.Value);
        }
        return comando;
    }

    /// <summary>Converte um REAL da base de dados em decimal sem erros de arredondamento.</summary>
    protected static decimal ParaDecimal(object? valor)
    {
        // Converte os tipos devolvidos pelo SQLite e arredonda REAL a duas casas decimais.
        if (valor is null || valor is DBNull) return 0m;
        if (valor is decimal d) return d;
        if (valor is double dd) return Math.Round((decimal)dd, 2, MidpointRounding.AwayFromZero);
        if (valor is long l) return l;
        if (valor is int i) return i;
        return decimal.TryParse(valor.ToString(), out decimal convertido) ? convertido : 0m;
    }

    /// <summary>Converte um REAL da base de dados em double.</summary>
    protected static double ParaDouble(object? valor)
    {
        if (valor is null || valor is DBNull) return 0d;
        if (valor is double d) return d;
        if (valor is decimal dec) return (double)dec;
        return Convert.ToDouble(valor);
    }

    /// <summary>Le uma coluna TEXT nullable.</summary>
    protected static string? Texto(SqliteDataReader leitor, int indice)
        => leitor.IsDBNull(indice) ? null : leitor.GetString(indice);

    /// <summary>Le uma coluna TEXT nao nula (devolve string vazia se for NULL).</summary>
    protected static string TextoObrigatorio(SqliteDataReader leitor, int indice)
        => leitor.IsDBNull(indice) ? string.Empty : leitor.GetString(indice);

    /// <summary>Le uma coluna de data guardada em texto ISO (yyyy-MM-dd).</summary>
    protected static DateTime Data(SqliteDataReader leitor, int indice)
        => Formatacao.LerData(leitor.IsDBNull(indice) ? null : leitor.GetString(indice));

    /// <summary>Le uma coluna de data opcional.</summary>
    protected static DateTime? DataOpcional(SqliteDataReader leitor, int indice)
        => leitor.IsDBNull(indice) ? null : Formatacao.LerData(leitor.GetString(indice));
}
