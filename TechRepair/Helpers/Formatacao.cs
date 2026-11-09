using System.Globalization;

namespace TechRepair.Helpers;

/// <summary>
/// Formatos padrao da aplicacao: datas dd/MM/yyyy, valores em euros (0,00 €)
/// e conversoes entre texto e base de dados.
/// </summary>
public static class Formatacao
{
    /// <summary>Cultura portuguesa de Portugal.</summary>
    public static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-PT");

    /// <summary>Formato de data utilizado em toda a aplicacao.</summary>
    public const string FormatoData = "dd/MM/yyyy";

    /// <summary>Formato de data e hora.</summary>
    public const string FormatoDataHora = "dd/MM/yyyy HH:mm";

    /// <summary>Formato de data guardado na base de dados (ordem lexicografica segura).</summary>
    public const string FormatoDataBaseDados = "yyyy-MM-dd";

    /// <summary>Formata uma data no formato dd/MM/yyyy.</summary>
    public static string Data(DateTime valor) => valor.ToString(FormatoData, Cultura);

    /// <summary>Formata uma data opcional.</summary>
    public static string Data(DateTime? valor) => valor.HasValue ? valor.Value.ToString(FormatoData, Cultura) : "-";

    /// <summary>Formata um valor monetario em euros, por exemplo 1234,5 becomes "1.234,50 €".</summary>
    public static string Dinheiro(decimal valor) => valor.ToString("N2", Cultura) + " €";

    /// <summary>Formata um valor monetario opcional.</summary>
    public static string Dinheiro(decimal? valor) => valor.HasValue ? Dinheiro(valor.Value) : "-";

    /// <summary>Formata um numero de horas com uma casa decimal.</summary>
    public static string Horas(double horas) => horas.ToString("0.0", Cultura) + " h";

    /// <summary>Converte uma data para o formato guardado na base de dados.</summary>
    public static string ParaBaseDados(DateTime valor) => valor.ToString(FormatoDataBaseDados, Cultura);

    /// <summary>Le uma data da base de dados, tolerando diferentes formatos.</summary>
    public static DateTime LerData(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return DateTime.Today;

        // Tenta primeiro os formatos conhecidos da base de dados e dos formulários.
        string[] formatos =
        {
            FormatoDataBaseDados,
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-dd HH:mm",
            "dd/MM/yyyy HH:mm:ss",
            FormatoData
        };

        if (DateTime.TryParseExact(valor, formatos, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime exata))
        {
            return exata;
        }

        // Como alternativa, aceita outros formatos reconhecidos pela cultura invariável.
        if (DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime generica))
        {
            return generica;
        }

        return DateTime.Today;
    }

    /// <summary>Converte texto em decimal usando a cultura portuguesa (aceita "12,50" e "12.50").</summary>
    public static bool TentarConverterValor(string? texto, out decimal valor)
    {
        valor = 0m;
        if (string.IsNullOrWhiteSpace(texto)) return false;

        // Remove símbolos e normaliza separadores antes da conversão segundo pt-PT.
        string limpo = texto.Trim().Replace("€", string.Empty).Replace(" ", string.Empty);
        if (limpo.Contains(',') && limpo.Contains('.'))
        {
            // Formato "1.234,56" -> remove separador de milhares.
            limpo = limpo.Replace(".", string.Empty);
        }
        else if (limpo.Contains('.'))
        {
            // "12.50" ou "1.234" -> pontos decimais ou separador de milhares.
            limpo = limpo.Replace(".", ",");
        }

        return decimal.TryParse(limpo, NumberStyles.Number, Cultura, out valor);
    }

    /// <summary>Converte texto em double usando a cultura portuguesa.</summary>
    public static bool TentarConverterNumero(string? texto, out double valor)
    {
        valor = 0d;
        if (string.IsNullOrWhiteSpace(texto)) return false;

        string limpo = texto.Trim().Replace(',', '.');
        return double.TryParse(limpo, NumberStyles.Float, CultureInfo.InvariantCulture, out valor);
    }
}
