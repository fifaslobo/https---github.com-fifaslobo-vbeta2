using System.Drawing.Drawing2D;
using TechRepair.Helpers;

namespace TechRepair.Controls;

/// <summary>Botao do menu lateral, com icone, texto e barra de selecao.</summary>
public sealed class BotaoMenu : Control
{
    private bool _selecionado;
    private bool _sobre;

    public BotaoMenu()
    {
        // Activa desenho próprio e desenho duplo para manter o item fluido durante a navegação.
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.AzulEscuro;
        ForeColor = Color.White;
        Cursor = Cursors.Hand;
        Font = Tema.Fonte(10f);
        Height = 44;
    }

    /// <summary>Icone apresentado a esquerda do texto.</summary>
    public IconeTipo Icone { get; set; } = IconeTipo.Painel;

    /// <summary>True quando esta pagina e a pagina ativa.</summary>
    public bool Selecionado
    {
        get => _selecionado;
        set
        {
            if (_selecionado == value) return;
            _selecionado = value;
            Invalidate();
        }
    }

    /// <summary>Cor do texto quando o item esta selecionado.</summary>
    public Color CorTextoSelecionado { get; set; } = Color.White;

    /// <summary>Cor do texto quando o item nao esta selecionado.</summary>
    public Color CorTextoNormal { get; set; } = Color.FromArgb(178, 196, 218);

    /// <summary>Cor do icone quando o item esta selecionado.</summary>
    public Color CorIconeSelecionado { get; set; } = Color.FromArgb(120, 190, 255);

    /// <summary>Cor do icone quando o item nao esta selecionado.</summary>
    public Color CorIconeNormal { get; set; } = Color.FromArgb(130, 158, 190);

    protected override void OnMouseEnter(EventArgs e)
    {
        // Atualiza o estado visual antes de propagar o evento habitual do controlo.
        _sobre = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        // Remove o realce quando o cursor abandona a área do item.
        _sobre = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Determina cores e desenha fundo, seleção/hover, ícone e texto numa única superfície.
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        Color corTexto = _selecionado ? CorTextoSelecionado : CorTextoNormal;
        Color corIcone = _selecionado ? CorIconeSelecionado : CorIconeNormal;

        // Fundo base do item de menu (cor da barra lateral).
        using (SolidBrush fundoBase = new(Tema.AzulEscuro))
        {
            g.FillRectangle(fundoBase, ClientRectangle);
        }

        if (_selecionado)
        {
            using SolidBrush fundo = new(Color.FromArgb(33, 68, 110));
            g.FillRectangle(fundo, new Rectangle(0, 0, Width, Height));
            using SolidBrush barra = new(CorIconeSelecionado);
            g.FillRectangle(barra, new Rectangle(0, 0, 4, Height));
        }
        else if (_sobre)
        {
            using SolidBrush fundo = new(Color.FromArgb(26, 58, 96));
            g.FillRectangle(fundo, new Rectangle(0, 0, Width, Height));
        }

        const int tamanhoIcone = 18;
        const int margem = 16;
        var areaIcone = new RectangleF(margem, (Height - tamanhoIcone) / 2f, tamanhoIcone, tamanhoIcone);
        Icones.Desenhar(g, Icone, areaIcone, corIcone);

        var areaTexto = new Rectangle(margem + tamanhoIcone + 12, 0, Width - margem - tamanhoIcone - 12, Height);
        TextRenderer.DrawText(g, Text, Font, areaTexto, corTexto,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix |
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }
}
