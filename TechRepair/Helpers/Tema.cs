using System.Drawing.Drawing2D;
using TechRepair.Models;

namespace TechRepair.Helpers;

/// <summary>
/// Identidade visual da aplicacao: azul-escuro, azul e branco.
/// </summary>
public static class Tema
{
    // ---- Cores principais ----
    public static readonly Color AzulEscuro = Color.FromArgb(15, 42, 71);
    public static readonly Color AzulEscuroClaro = Color.FromArgb(25, 58, 96);
    public static readonly Color Azul = Color.FromArgb(27, 94, 158);
    public static readonly Color AzulClaro = Color.FromArgb(224, 236, 249);
    public static readonly Color AzulBorda = Color.FromArgb(199, 216, 236);

    // ---- Cores de superficie ----
    public static readonly Color Fundo = Color.FromArgb(240, 244, 249);
    public static readonly Color Branco = Color.White;
    public static readonly Color Cartao = Color.White;
    public static readonly Color Borda = Color.FromArgb(219, 226, 236);
    public static readonly Color BordaSuave = Color.FromArgb(233, 238, 245);

    // ---- Cores de texto ----
    public static readonly Color Texto = Color.FromArgb(31, 41, 55);
    public static readonly Color TextoSuave = Color.FromArgb(107, 114, 128);
    public static readonly Color TextoClaro = Color.FromArgb(203, 213, 225);
    public static readonly Color TextoAzul = Color.FromArgb(29, 78, 216);

    // ---- Cores de estado ----
    public static readonly Color Verde = Color.FromArgb(22, 163, 74);
    public static readonly Color VerdeClaro = Color.FromArgb(220, 252, 231);
    public static readonly Color Ambar = Color.FromArgb(202, 138, 4);
    public static readonly Color AmbarClaro = Color.FromArgb(254, 243, 199);
    public static readonly Color Vermelho = Color.FromArgb(192, 57, 43);
    public static readonly Color VermelhoClaro = Color.FromArgb(254, 226, 226);
    public static readonly Color Roxo = Color.FromArgb(124, 58, 237);
    public static readonly Color RoxoClaro = Color.FromArgb(237, 233, 254);
    public static readonly Color Cinza = Color.FromArgb(107, 114, 128);
    public static readonly Color CinzaClaro = Color.FromArgb(243, 244, 246);

    // ---- Tipografia ----
    public static readonly string FontePadrao = "Segoe UI";
    public static readonly string FonteTitulo = "Segoe UI Semibold";
    public static readonly string FonteNumerica = "Segoe UI Semibold";

    public static Font Fonte(float tamanho, bool semibold = false)
        => new(semibold ? FonteTitulo : FontePadrao, tamanho, FontStyle.Regular, GraphicsUnit.Point);

    // ---- Utilitarios de cor ----

    /// <summary>Escurece uma cor numa percentagem indicada (0 a 1).</summary>
    public static Color Escurecer(Color cor, double fator)
    {
        fator = Math.Clamp(fator, -1, 1);
        return Color.FromArgb(cor.A,
            (int)Math.Clamp(cor.R * (1 - fator), 0, 255),
            (int)Math.Clamp(cor.G * (1 - fator), 0, 255),
            (int)Math.Clamp(cor.B * (1 - fator), 0, 255));
    }

    /// <summary>Clareia uma cor numa percentagem indicada (0 a 1).</summary>
    public static Color Clarear(Color cor, double fator)
        => Escurecer(cor, -fator);

    /// <summary>Cor associada ao estado de uma reparacao.</summary>
    public static Color CorDoEstado(string estado)
    {
        // Normaliza o texto antes de associar cada estado à sua cor semântica.
        return EstadoReparacaoHelper.Normalizar(estado) switch
        {
            "a aguardar diagnostico" => Ambar,
            "em reparacao" => Azul,
            "a aguardar pecas" => Roxo,
            "concluida" => Verde,
            "entregue ao cliente" => Cinza,
            _ => Cinza
        };
    }

    /// <summary>Cor de fundo suave associada ao estado de uma reparacao.</summary>
    public static Color CorDeFundoDoEstado(string estado)
    {
        // Usa a mesma normalização para manter alinhadas as cores de texto e de fundo.
        return EstadoReparacaoHelper.Normalizar(estado) switch
        {
            "a aguardar diagnostico" => AmbarClaro,
            "em reparacao" => AzulClaro,
            "a aguardar pecas" => RoxoClaro,
            "concluida" => VerdeClaro,
            "entregue ao cliente" => CinzaClaro,
            _ => CinzaClaro
        };
    }

    /// <summary>Desenha um retangulo de cantos arredondados.</summary>
    public static void RetanguloArredondado(Graphics g, Rectangle bounds, int raio, Color cor)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        // Limita o raio às dimensões disponíveis e preenche o caminho com a cor pedida.
        using GraphicsPath caminho = new();
        int d = Math.Min(raio * 2, Math.Min(bounds.Width, bounds.Height));
        caminho.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        caminho.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        caminho.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        caminho.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        caminho.CloseFigure();
        using SolidBrush pincel = new(cor);
        g.FillPath(pincel, caminho);
    }
}
