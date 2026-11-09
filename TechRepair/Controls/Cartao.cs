using System.Drawing.Drawing2D;
using TechRepair.Helpers;

namespace TechRepair.Controls;

/// <summary>Painel de cartao: fundo branco com moldura fina e cantos arredondados.</summary>
public sealed class Cartao : Panel
{
    public Cartao()
    {
        // Activa desenho duplo e define a aparência e o espaço interno predefinidos.
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.Branco;
        CorBorda = Tema.Borda;
        Padding = new Padding(16, 14, 16, 14);
    }

    /// <summary>Cor da moldura.</summary>
    public Color CorBorda { get; set; }

    /// <summary>Mostra ou esconde a moldura.</summary>
    public bool MostrarBorda { get; set; } = true;

    protected override void OnPaint(PaintEventArgs e)
    {
        // Pinta primeiro o fundo e, se pedido, a moldura arredondada antes dos controlos filhos.
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (SolidBrush fundo = new(BackColor))
        {
            g.FillRectangle(fundo, ClientRectangle);
        }

        if (MostrarBorda && CorBorda.A > 0)
        {
            using Pen pen = new(CorBorda, 1f);
            Rectangle interior = new(0, 0, Width - 1, Height - 1);
            using GraphicsPath caminho = new();
            const int raio = 8;
            int d = raio * 2;
            caminho.AddArc(interior.X, interior.Y, d, d, 180, 90);
            caminho.AddArc(interior.Right - d, interior.Y, d, d, 270, 90);
            caminho.AddArc(interior.Right - d, interior.Bottom - d, d, d, 0, 90);
            caminho.AddArc(interior.X, interior.Bottom - d, d, d, 90, 90);
            caminho.CloseFigure();
            g.DrawPath(pen, caminho);
        }

        base.OnPaint(e);
    }
}
