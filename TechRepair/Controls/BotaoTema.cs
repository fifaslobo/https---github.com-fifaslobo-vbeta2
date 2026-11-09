using System.Drawing.Drawing2D;
using TechRepair.Helpers;

namespace TechRepair.Controls;

/// <summary>
/// Botao com o aspeto visual da aplicacao: fundo arredondado, icone vetorial
/// opcional, estados de rato (normal / hover / premido) e desativacao automatica.
/// </summary>
public sealed class BotaoTema : Button
{
    private bool _sobre;
    private bool _pressionado;

    public BotaoTema()
    {
        // Substitui o desenho nativo para aplicar os estados e as cores consistentes da aplicação.
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        Height = 36;
        Font = Tema.Fonte(9f, true);
        CorFundo = Tema.Azul;
        CorFundoSobre = Tema.Clarear(Tema.Azul, 0.10);
        CorFundoPressionado = Tema.Escurecer(Tema.Azul, 0.12);
        CorTexto = Color.White;
        CorTextoDesativado = Color.FromArgb(160, 170, 185);
        Padding = new Padding(10, 0, 10, 0);
    }

    /// <summary>Icone apresentado a esquerda do texto (opcional).</summary>
    public IconeTipo? Icone { get; set; }

    /// <summary>Tamanho em pixels do icone.</summary>
    public int TamanhoIcone { get; set; } = 16;

    /// <summary>Espaco entre o icone e o texto.</summary>
    public int EspacamentoIcone { get; set; } = 8;

    /// <summary>Alinhamento do conteudo (icone + texto) dentro do botao.</summary>
    public ContentAlignment Alinhamento { get; set; } = ContentAlignment.MiddleCenter;

    /// <summary>Cor de fundo normal.</summary>
    public Color CorFundo { get; set; }

    /// <summary>Cor de fundo quando o rato passa sobre o botao.</summary>
    public Color CorFundoSobre { get; set; }

    /// <summary>Cor de fundo enquanto o botao esta premido.</summary>
    public Color CorFundoPressionado { get; set; }

    /// <summary>Cor do texto.</summary>
    public Color CorTexto { get; set; }

    /// <summary>Cor do texto quando o botao esta desativado.</summary>
    public Color CorTextoDesativado { get; set; }

    /// <summary>Cor da moldura (transparente desliga a moldura).</summary>
    public Color CorBorda { get; set; } = Color.Transparent;

    /// <summary>Espessura da moldura em pixels.</summary>
    public int EspessuraBorda { get; set; } = 1;

    /// <summary>Raio dos cantos arredondados.</summary>
    public int Raio { get; set; } = 6;

    // ---- Presets de estilo ----
    // Cada fábrica configura uma variante visual sem alterar a lógica de interação do botão.

    /// <summary>Botao principal (fundo azul, texto branco).</summary>
    public static BotaoTema Primario(string texto, IconeTipo? icone = null)
    {
        var botao = new BotaoTema
        {
            Text = texto,
            Icone = icone,
            CorFundo = Tema.Azul,
            CorFundoSobre = Tema.Clarear(Tema.Azul, 0.10),
            CorFundoPressionado = Tema.Escurecer(Tema.Azul, 0.12),
            CorTexto = Color.White
        };
        return botao;
    }

    /// <summary>Botao secundario (fundo branco, contorno azul).</summary>
    public static BotaoTema Secundario(string texto, IconeTipo? icone = null)
    {
        var botao = new BotaoTema
        {
            Text = texto,
            Icone = icone,
            CorFundo = Color.White,
            CorFundoSobre = Tema.AzulClaro,
            CorFundoPressionado = Color.FromArgb(205, 222, 241),
            CorTexto = Tema.Azul,
            CorBorda = Tema.AzulBorda
        };
        return botao;
    }

    /// <summary>Botao de acao destrutiva (fundo vermelho).</summary>
    public static BotaoTema Perigo(string texto, IconeTipo? icone = null)
    {
        var botao = new BotaoTema
        {
            Text = texto,
            Icone = icone,
            CorFundo = Tema.Vermelho,
            CorFundoSobre = Tema.Clarear(Tema.Vermelho, 0.10),
            CorFundoPressionado = Tema.Escurecer(Tema.Vermelho, 0.12),
            CorTexto = Color.White
        };
        return botao;
    }

    /// <summary>Botao discreto (sem fundo, apenas texto).</summary>
    public static BotaoTema Discreto(string texto, IconeTipo? icone = null, Color? cor = null)
    {
        var botao = new BotaoTema
        {
            Text = texto,
            Icone = icone,
            CorFundo = Color.Transparent,
            CorFundoSobre = Color.FromArgb(235, 242, 250),
            CorFundoPressionado = Color.FromArgb(215, 228, 243),
            CorTexto = cor ?? Tema.Texto,
            CorBorda = Color.Transparent
        };
        return botao;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _sobre = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _sobre = false;
        _pressionado = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) _pressionado = true;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _pressionado = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Escolhe o fundo conforme a disponibilidade e o estado do rato antes de desenhar a moldura.
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        Rectangle area = new(0, 0, Width, Height);
        Color fundo = !Enabled
            ? (CorFundo.A > 0 ? Tema.CinzaClaro : Color.Transparent)
            : _pressionado ? CorFundoPressionado
            : _sobre ? CorFundoSobre
            : CorFundo;

        if (fundo.A > 0)
        {
            Tema.RetanguloArredondado(g, area, Raio, fundo);
        }

        if (CorBorda.A > 0 && EspessuraBorda > 0)
        {
            using Pen pen = new(CorBorda, EspessuraBorda);
            Rectangle interior = new(0, 0, Width - 1, Height - 1);
            using GraphicsPath caminho = new();
            int d = Math.Min(Raio * 2, Math.Min(interior.Width, interior.Height));
            caminho.AddArc(interior.X, interior.Y, d, d, 180, 90);
            caminho.AddArc(interior.Right - d, interior.Y, d, d, 270, 90);
            caminho.AddArc(interior.Right - d, interior.Bottom - d, d, d, 0, 90);
            caminho.AddArc(interior.X, interior.Bottom - d, d, d, 90, 90);
            caminho.CloseFigure();
            g.DrawPath(pen, caminho);
        }

        Color corTexto = Enabled ? CorTexto : CorTextoDesativado;

        // Calcula o espaço conjunto de ícone e texto para respeitar o alinhamento configurado.
        int larguraIcone = Icone.HasValue ? TamanhoIcone : 0;
        int espaco = Icone.HasValue ? EspacamentoIcone : 0;
        const TextFormatFlags opcoesTexto = TextFormatFlags.NoPrefix |
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        Size tamanhoTexto = TextRenderer.MeasureText(g, Text, Font,
            new Size(int.MaxValue, int.MaxValue), opcoesTexto);
        int larguraDisponivel = Math.Max(0, Width - Padding.Horizontal);
        int larguraTexto = Math.Min(tamanhoTexto.Width,
            Math.Max(0, larguraDisponivel - larguraIcone - espaco));
        int larguraTotal = larguraIcone + espaco + larguraTexto;
        int inicioConteudo = Padding.Left;
        int inicioX = Alinhamento switch
        {
            ContentAlignment.MiddleCenter or ContentAlignment.TopCenter or ContentAlignment.BottomCenter
                => inicioConteudo + Math.Max(0, (larguraDisponivel - larguraTotal) / 2),
            ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight
                => inicioConteudo + Math.Max(0, larguraDisponivel - larguraTotal),
            _ => inicioConteudo
        };

        int inicioY = (Height - tamanhoTexto.Height) / 2;

        if (Icone.HasValue)
        {
            var areaIcone = new RectangleF(inicioX, (Height - TamanhoIcone) / 2f, TamanhoIcone, TamanhoIcone);
            Icones.Desenhar(g, Icone.Value, areaIcone, corTexto);
        }

        var areaTexto = new Rectangle(inicioX + larguraIcone + espaco, inicioY, larguraTexto, tamanhoTexto.Height);
        TextRenderer.DrawText(g, Text, Font, areaTexto, corTexto,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | opcoesTexto |
            TextFormatFlags.EndEllipsis);
    }
}
