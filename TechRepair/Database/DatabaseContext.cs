using Microsoft.Data.Sqlite;

namespace TechRepair.Database;

/// <summary>
/// Fabrica de ligacoes SQLite. Cada ligacao e aberta com
/// <c>PRAGMA foreign_keys = ON</c>, garantindo a integridade referencial.
/// </summary>
public sealed class DatabaseContext
{
    private readonly string _connectionString;

    public DatabaseContext(string databasePath)
    {
        // Normaliza o caminho e cria a pasta antes de preparar a ligação SQLite.
        DatabasePath = Path.GetFullPath(databasePath);

        string? pasta = Path.GetDirectoryName(DatabasePath);
        if (!string.IsNullOrEmpty(pasta) && !Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);
        }

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Default,
            ForeignKeys = true
        }.ToString();
    }

    /// <summary>Caminho absoluto do ficheiro da base de dados.</summary>
    public string DatabasePath { get; }

    /// <summary>Abre uma ligacao nova, ja com as chaves estrangeiras ativas.</summary>
    public SqliteConnection OpenConnection()
    {
        // Cada chamada recebe uma ligação independente com integridade referencial ativa.
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        try
        {
            using SqliteCommand comando = connection.CreateCommand();
            comando.CommandText = "PRAGMA foreign_keys = ON;";
            comando.ExecuteNonQuery();
        }
        catch
        {
            // Liberta a ligação se a configuração da sessão falhar durante a abertura.
            connection.Dispose();
            throw;
        }
        return connection;
    }

    /// <summary>Indica se o ficheiro da base de dados ja existe no disco.</summary>
    public bool BaseDadosExiste() => File.Exists(DatabasePath);
}
