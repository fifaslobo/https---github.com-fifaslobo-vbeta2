using System.Drawing.Drawing2D;
using TechRepair.Helpers;

namespace TechRepair.Controls;

/// <summary>Cartao de indicador do painel inicial: valor grande, titulo e descricao.</summary>
public sealed class CartaoIndicador : Panel
{
    private string _valor = "0";
    private string _titulo = string.Empty;
    private string _descricao = string.Empty;
    private Color _cor = Tema.Azul;

    public CartaoIndicador()
    {
        // Configura a superfície de desenho e a altura reservada ao indicador.
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.Branco;
        Height = 108;
    }

    /// <summary>Valor principal apresentado em destaque.</summary>
    public string Valor
    {
        get => _valor;
        set { _valor = value; Invalidate(); }
    }

    /// <summary>Titulo do indicador.</summary>
    public string Titulo
    {
        get => _titulo;
        set { _titulo = value; Invalidate(); }
    }

    /// <summary>Texto auxiliar (por exemplo, um valor monetario).</summary>
    public string Descricao
    {
        get => _descricao;
        set { _descricao = value; Invalidate(); }
    }

    /// <summary>Cor de destaque do indicador.</summary>
    public Color CorDestaque
    {
        get => _cor;
        set { _cor = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Compõe a superfície, o contorno e a faixa de destaque antes dos textos do indicador.
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        using (SolidBrush fundo = new(Tema.Branco))
        {
            g.FillRectangle(fundo, ClientRectangle);
        }

        using (Pen pen = new(Tema.Borda, 1f))
        {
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

        // Faixa de cor lateral.
        using (SolidBrush faixa = new(_cor))
        {
            g.FillRectangle(faixa, new Rectangle(0, 12, 4, Height - 24));
        }

        var areaValor = new Rectangle(20, 14, Width - 32, 40);
        TextRenderer.DrawText(g, _valor, Tema.Fonte(21f, true), areaValor, _cor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        var areaTitulo = new Rectangle(20, 54, Width - 32, 20);
        TextRenderer.DrawText(g, _titulo, Tema.Fonte(9f, true), areaTitulo, Tema.Texto,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        if (!string.IsNullOrWhiteSpace(_descricao))
        {
            var areaDescricao = new Rectangle(20, 74, Width - 32, 20);
            TextRenderer.DrawText(g, _descricao, Tema.Fonte(8.5f), areaDescricao, Tema.TextoSuave,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix |
                TextFormatFlags.EndEllipsis);
        }
    }
}
