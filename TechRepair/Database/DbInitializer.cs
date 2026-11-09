using System.Reflection;
using Microsoft.Data.Sqlite;

namespace TechRepair.Database;

/// <summary>
/// Cria automaticamente a base de dados e as tabelas na primeira execucao.
/// O script SQL e um recurso embebido do projeto, sendo a unica fonte de verdade.
/// </summary>
public static class DbInitializer
{
    private const string RecursoSchema = "TechRepair.Database.schema.sql";

    /// <summary>
    /// Resolve o caminho do ficheiro <c>techrepair.db</c>.
    /// Pode ser definido externamente pela variavel de ambiente TECHREPAIR_DB.
    /// </summary>
    public static string ResolveDatabasePath()
    {
        string? configurado = Environment.GetEnvironmentVariable("TECHREPAIR_DB");
        if (!string.IsNullOrWhiteSpace(configurado))
        {
            return configurado;
        }
        return Path.Combine(AppContext.BaseDirectory, "techrepair.db");
    }

    /// <summary>
    /// Garante que a base de dados existe e que todas as tabelas estao criadas.
    /// </summary>
    public static void Inicializar(DatabaseContext contexto)
    {
        using SqliteConnection ligacao = contexto.OpenConnection();

        // Aplica o esquema embebido, que cria as tabelas e índices declarados no SQL.
        using (SqliteCommand comando = ligacao.CreateCommand())
        {
            comando.CommandText = CarregarScriptSchema();
            comando.ExecuteNonQuery();
        }

        using (SqliteCommand comando = ligacao.CreateCommand())
        {
            // Garante o índice composto usado na filtragem por estado e data de entrada.
            comando.CommandText =
                "CREATE INDEX IF NOT EXISTS IX_Reparacoes_Estado_Data ON Reparacoes (Estado, DataEntrada);";
            comando.ExecuteNonQuery();
        }
    }

    /// <summary>Le o script SQL de criacao do esquema a partir dos recursos embebidos.</summary>
    public static string CarregarScriptSchema()
    {
        // Lê o recurso do assembly para que a inicialização não dependa de um ficheiro externo.
        Assembly assembly = Assembly.GetExecutingAssembly();
        using Stream? stream = assembly.GetManifestResourceStream(RecursoSchema);
        if (stream is null)
        {
            throw new InvalidOperationException(
                $"O script de esquema '{RecursoSchema}' nao foi encontrado nos recursos do projeto.");
        }
        using StreamReader reader = new(stream);
        return reader.ReadToEnd();
    }

    /// <summary>Devolve a lista de tabelas existentes na base de dados.</summary>
    public static List<string> ListarTabelas(DatabaseContext contexto)
    {
        // Consulta o catálogo interno, excluindo as tabelas técnicas reservadas ao SQLite.
        var tabelas = new List<string>();
        using SqliteConnection ligacao = contexto.OpenConnection();
        using SqliteCommand comando = ligacao.CreateCommand();
        comando.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name;";
        using SqliteDataReader leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            tabelas.Add(leitor.GetString(0));
        }
        return tabelas;
    }
}
