using System.Text.RegularExpressions;

namespace TechRepair.Helpers;

/// <summary>
/// Validacoes reutilizaveis por todos os formularios.
/// Cada metodo devolve <c>true</c> quando o valor e valido.
/// </summary>
public static partial class Validadores
{
    // As expressões geradas em compilação validam os formatos simples de email e telefone.
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.CultureInvariant)]
    private static partial Regex RegexEmail();

    [GeneratedRegex(@"^\d{9}$", RegexOptions.CultureInvariant)]
    private static partial Regex RegexTlm();

    /// <summary>Valida um campo obrigatorio nao vazio.</summary>
    public static bool Obrigatorio(string? valor, string nomeCampo, out string erro)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            erro = $"O campo '{nomeCampo}' e obrigatorio.";
            return false;
        }
        erro = string.Empty;
        return true;
    }

    /// <summary>Valida o formato de um endereco de correio eletronico (campo opcional).</summary>
    public static bool Email(string? valor, string nomeCampo, out string erro)
    {
        erro = string.Empty;
        if (string.IsNullOrWhiteSpace(valor)) return true;

        if (!RegexEmail().IsMatch(valor.Trim()))
        {
            erro = $"O endereco de correio '{valor}' nao e valido. Use o formato nome@dominio.pt.";
            return false;
        }
        return true;
    }

    /// <summary>Valida um numero de telefone portugues (9 digitos) - campo opcional.</summary>
    public static bool Telefone(string? valor, string nomeCampo, out string erro)
    {
        erro = string.Empty;
        if (string.IsNullOrWhiteSpace(valor)) return true;

        string digitos = new string(valor.Where(char.IsDigit).ToArray());
        if (digitos.Length is < 9 or > 15)
        {
            erro = $"O telefone '{valor}' nao e valido. Indique entre 9 e 15 digitos.";
            return false;
        }
        return true;
    }

    /// <summary>Valida um NIF portugues (9 digitos com digito de controlo).</summary>
    public static bool Nif(string? valor, string nomeCampo, out string erro)
    {
        erro = string.Empty;
        if (string.IsNullOrWhiteSpace(valor)) return true;

        string digitos = new string(valor.Where(char.IsDigit).ToArray());
        if (digitos.Length != 9)
        {
            erro = $"O NIF '{valor}' deve ter 9 digitos.";
            return false;
        }

        int[] pesos = { 9, 8, 7, 6, 5, 4, 3, 2 };
        // Aplica os pesos oficiais aos primeiros oito algarismos e compara o controlo calculado.
        int soma = 0;
        for (int i = 0; i < pesos.Length; i++)
        {
            soma += (digitos[i] - '0') * pesos[i];
        }
        int controlo = 11 - (soma % 11);
        if (controlo > 9) controlo = 0;

        if (controlo != digitos[8] - '0')
        {
            erro = $"O NIF '{valor}' tem um digito de controlo invalido.";
            return false;
        }
        return true;
    }

    /// <summary>Valida um valor monetario nao negativo.</summary>
    public static bool ValorNaoNegativo(decimal? valor, string nomeCampo, out string erro)
    {
        erro = string.Empty;
        if (valor is null)
        {
            erro = $"O campo '{nomeCampo}' e obrigatorio.";
            return false;
        }
        if (valor.Value < 0m)
        {
            erro = $"O campo '{nomeCampo}' nao pode ser negativo.";
            return false;
        }
        return true;
    }

    /// <summary>Valida um numero de horas nao negativo.</summary>
    public static bool HorasNaoNegativas(double valor, string nomeCampo, out string erro)
    {
        erro = string.Empty;
        // Rejeita valores negativos e também quantidades fora do limite aceite pela aplicação.
        if (valor < 0d)
        {
            erro = $"O campo '{nomeCampo}' nao pode ser negativo.";
            return false;
        }
        if (valor > 1000d)
        {
            erro = $"O campo '{nomeCampo}' tem um valor demasiado elevado.";
            return false;
        }
        return true;
    }

    /// <summary>Valida que a data e valida e nao esta no futuro (quando aplicavel).</summary>
    public static bool DataValida(DateTime valor, string nomeCampo, out string erro, bool permitirFuturo = true)
    {
        erro = string.Empty;
        if (valor == default)
        {
            erro = $"O campo '{nomeCampo}' contem uma data invalida.";
            return false;
        }
        if (!permitirFuturo && valor.Date > DateTime.Today)
        {
            erro = $"O campo '{nomeCampo}' nao pode ser uma data futura.";
            return false;
        }
        return true;
    }

    /// <summary>Valida que a data final e posterior a data inicial.</summary>
    public static bool DataPosterior(DateTime inicial, DateTime? final, string nomeCampo, out string erro)
    {
        erro = string.Empty;
        if (final.HasValue && final.Value.Date < inicial.Date)
        {
            erro = $"O campo '{nomeCampo}' nao pode ser anterior a data de entrada.";
            return false;
        }
        return true;
    }
}
