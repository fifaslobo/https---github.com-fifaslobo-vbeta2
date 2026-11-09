using TechRepair.Controls;
using TechRepair.Helpers;

namespace TechRepair.Forms.Dialogos;

/// <summary>Estrutura comum dos formularios de edicao: cabecalho, corpo e rodape.</summary>
public abstract class FormularioBase : Form
{
    /// <summary>Inicializa a estrutura visual comum, deixando o conteúdo específico para as subclasses.</summary>
    protected FormularioBase(string titulo, string subtitulo, int largura, int altura)
    {
        Text = titulo;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Tema.Fundo;
        Font = Tema.Fonte(9f);
        ClientSize = new Size(largura, altura);

        var cabecalho = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Tema.Branco,
            Padding = new Padding(20, 14, 20, 8)
        };
        cabecalho.Controls.Add(ConstrutorUi.Rotulo(titulo, 13f, true, Tema.AzulEscuro));
        cabecalho.Controls.Add(ConstrutorUi.Subtitulo(subtitulo));
        ((Control)cabecalho.Controls[1]).Location = new Point(22, 40);
        cabecalho.Controls.Add(new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Tema.Borda
        });

        Corpo = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Fundo,
            Padding = new Padding(20, 16, 20, 10)
        };

        Rodape = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor = Tema.Branco,
            Padding = new Padding(20, 12, 20, 12)
        };
        Rodape.Controls.Add(new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Tema.Borda
        });

        Controls.Add(Corpo);
        Controls.Add(Rodape);
        Controls.Add(cabecalho);
    }

    /// <summary>Area onde o conteudo do formulario e construido.</summary>
    protected Panel Corpo { get; }

    /// <summary>Area onde os botoes de acao sao colocados (alinhados a direita).</summary>
    protected FlowLayoutPanel Rodape { get; }

    /// <summary>Cria um botao de acao alinhado a direita no rodape.</summary>
    /// <summary>Cria e dimensiona um botão de ação para o rodapé.</summary>
    protected BotaoTema BotaoRodape(string texto, IconeTipo? icone = null, bool primario = true)
    {
        BotaoTema botao = primario ? BotaoTema.Primario(texto, icone) : BotaoTema.Secundario(texto, icone);
        botao.Size = new Size(150, 34);
        botao.Margin = new Padding(8, 0, 0, 0);
        return botao;
    }

    /// <summary>Rotulo de campo.</summary>
    /// <summary>Encaminha a criação de um rótulo de campo para o construtor visual comum.</summary>
    protected static Label RotuloCampo(string texto, bool obrigatorio = false)
        => ConstrutorUi.RotuloCampo(texto, obrigatorio);

    /// <summary>Mostra um erro de validacao junto ao formulario.</summary>
    /// <summary>Apresenta ao utilizador a mensagem de validação devolvida pela operação.</summary>
    protected void MostrarErro(string mensagem)
    {
        Ui.Erro(mensagem, Text);
    }
}
