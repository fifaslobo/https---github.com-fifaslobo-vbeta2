using System.Text;

namespace TechRepair.Helpers;

/// <summary>
/// Exportacao de resultados para CSV compativel com o Microsoft Excel.
/// O ficheiro e escrito em UTF-8 com BOM e separador ';' (convencao do Excel
/// em portugues), para que os valores monetarios em euros sejam interpreted
/// corretamente ao abrir o ficheiro.
/// </summary>
public static class CsvExporter
{
    /// <summary>Exporta cabecalhos e linhas para um ficheiro CSV.</summary>
    /// <param name="caminhoFicheiro">Caminho completo do ficheiro a criar.</param>
    /// <param name="cabecalhos">Titulos das colunas.</param>
    /// <param name="linhas">Conteudo das linhas (sem cabecalho).</param>
    public static void Exportar(string caminhoFicheiro, IReadOnlyList<string> cabecalhos,
        IEnumerable<string[]> linhas)
    {
        // Protege cada campo e agrega o conteúdo antes de o escrever com a codificação definida.
        var construtor = new StringBuilder();
        construtor.AppendLine(string.Join(';', cabecalhos.Select(Proteger)));

        foreach (string[] linha in linhas)
        {
            construtor.AppendLine(string.Join(';', linha.Select(Proteger)));
        }

        // UTF-8 com BOM: garante que os acentos sejam exibidos no Excel.
        using var writer = new StreamWriter(caminhoFicheiro, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.Write(construtor.ToString());
    }

    /// <summary>Coloca o valor entre aspas e escape o separador, se necessario.</summary>
    private static string Proteger(string? valor)
    {
        string texto = valor ?? string.Empty;
        // Aspas CSV são necessárias quando o campo contém separadores, aspas ou quebras de linha.
        if (texto.Contains(';') || texto.Contains('"') || texto.Contains('\n') || texto.Contains('\r'))
        {
            return '"' + texto.Replace("\"", "\"\"") + '"';
        }
        return texto;
    }
}
