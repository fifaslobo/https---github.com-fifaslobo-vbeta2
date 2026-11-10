using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Services;

namespace TechRepair.Forms.Paginas;

/// <summary>Base comum a todas as paginas da aplicacao.</summary>
public abstract class PaginaBase : UserControl
{
    /// <summary>Contexto da aplicacao (base de dados, repositorios e servicos).</summary>
    public ContextoAplicacao Contexto { get; internal set; } = null!;

    /// <summary>Titulo apresentado na barra superior.</summary>
    public abstract string Titulo { get; }

    /// <summary>Subtitulo apresentado na barra superior.</summary>
    public abstract string Subtitulo { get; }

    /// <summary>Metodo chamado sempre que a pagina passa a ser visivel.</summary>
    /// <summary>Ponto de extensão chamado pela janela principal quando a página deve atualizar os dados.</summary>
    public virtual void Recarregar()
    {
    }

    /// <summary>
    /// Cria a barra de ferramentas de uma pagina: barra de pesquisa a esquerda
    /// e botoes de acao alinhados a direita.
    /// </summary>
    /// <summary>Compõe uma barra opcional de pesquisa e um conjunto de botões alinhados à direita.</summary>
    protected static TableLayoutPanel CriarBarraFerramentas(BarraPesquisa? pesquisa, params Control[] botoes)
    {
        var tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Tema.Fundo,
            Margin = new Padding(0),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        if (pesquisa is not null)
        {
            pesquisa.Dock = DockStyle.Fill;
            pesquisa.Margin = new Padding(0, 0, 12, 0);
            pesquisa.AutoSize = true;
            pesquisa.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tabela.Controls.Add(pesquisa, 0, 0);
        }

        var painelDireita = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Tema.Fundo,
            Margin = new Padding(0),
            Padding = new Padding(0),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };

        foreach (Control botao in botoes)
        {
            botao.Margin = new Padding(8, 0, 0, 0);
            painelDireita.Controls.Add(botao);
        }

        tabela.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo, Margin = new Padding(0) }, 1, 0);
        tabela.Controls.Add(painelDireita, 2, 0);
        return tabela;
    }

    /// <summary>Mostra uma mensagem de erro associada a pagina.</summary>
    /// <summary>Apresenta uma mensagem de erro com a identificação da aplicação.</summary>
    protected void MostrarErro(string mensagem) => Ui.Erro(mensagem, "TechRepair");
}
