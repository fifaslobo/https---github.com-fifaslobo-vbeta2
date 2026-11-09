namespace TechRepair.Models;

/// <summary>
/// Estados possiveis de uma ordem de reparacao.
/// </summary>
public enum EstadoReparacao
{
    AguardarDiagnostico = 1,
    EmReparacao = 2,
    AguardarPecas = 3,
    Concluida = 4,
    EntregueAoCliente = 5
}

/// <summary>
/// Traducao centralizada dos estados de reparacao.
/// A base de dados guarda sempre o texto oficial em portugues, o que permite
/// leitura direta do ficheiro SQLite e comparacoes robustas.
/// </summary>
public static class EstadoReparacaoHelper
{
    // Mantém a ordem do fluxo e os textos usados também na persistência SQLite.
    private static readonly (EstadoReparacao Estado, string Texto)[] TodosEstados =
    {
        (EstadoReparacao.AguardarDiagnostico, "A aguardar diagnóstico"),
        (EstadoReparacao.EmReparacao,          "Em reparação"),
        (EstadoReparacao.AguardarPecas,        "A aguardar peças"),
        (EstadoReparacao.Concluida,            "Concluída"),
        (EstadoReparacao.EntregueAoCliente,    "Entregue ao cliente")
    };

    /// <summary>Todos os estados, por ordem de fluxo de trabalho.</summary>
    public static IReadOnlyList<(EstadoReparacao Estado, string Texto)> Todos => TodosEstados;

    /// <summary>Texto oficial do estado.</summary>
    public static string Texto(EstadoReparacao estado)
    {
        foreach (var item in TodosEstados)
        {
            if (item.Estado == estado) return item.Texto;
        }
        return estado.ToString();
    }

    /// <summary>Converte o texto guardado na base de dados no enum correspondente.</summary>
    public static EstadoReparacao FromTexto(string? texto)
    {
        if (!string.IsNullOrWhiteSpace(texto))
        {
            // A normalização permite ler valores equivalentes apesar de diferenças de acentuação ou espaços.
            string normalizado = Normalizar(texto);
            foreach (var item in TodosEstados)
            {
                if (Normalizar(item.Texto) == normalizado) return item.Estado;
            }
        }
        return EstadoReparacao.AguardarDiagnostico;
    }

    /// <summary>True se o estado representa trabalho terminado (concluida ou entregue).</summary>
    public static bool EstaFinalizada(EstadoReparacao estado)
        => estado is EstadoReparacao.Concluida or EstadoReparacao.EntregueAoCliente;

    /// <summary>True se a reparacao esta em curso (aguarda diagnostico ou em reparacao).</summary>
    public static bool EstaEmCurso(EstadoReparacao estado)
        => estado is EstadoReparacao.AguardarDiagnostico or EstadoReparacao.EmReparacao;

    /// <summary>Remove acentos, pontuacao e espacos para comparar textos de forma tolerante.</summary>
    public static string Normalizar(string valor)
    {
        // Decompõe os caracteres para poder remover marcas diacríticas sem perder as letras-base.
        var decomposed = valor.Trim().ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
        var sb = new System.Text.StringBuilder(decomposed.Length);
        foreach (char c in decomposed)
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) !=
                System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }
}
