using TechRepair.Controls;
using TechRepair.Helpers;

namespace TechRepair.Controls;

/// <summary>Barra de pesquisa com campo de texto e botao de pesquisa.</summary>
public sealed class BarraPesquisa : Panel
{
    // Configura os controlos de pesquisa e encaminha as duas formas de submissão para o mesmo evento.
    public BarraPesquisa()
    {
        Dock = DockStyle.Left;
        Width = 360;
        Height = 36;
        BackColor = Tema.Fundo;

        Campo = ConstrutorUi.CampoTexto("Pesquisar...", 250);
        Campo.Location = new Point(0, 3);
        Campo.Height = 30;
        Campo.TextChanged += (_, _) => AoPesquisar();
        Controls.Add(Campo);

        Botao = BotaoTema.Secundario(string.Empty, IconeTipo.Pesquisar);
        Botao.Location = new Point(258, 2);
        Botao.Size = new Size(96, 32);
        Botao.Text = "Procurar";
        Botao.Click += (_, _) => AoPesquisar();
        Controls.Add(Botao);
    }

    /// <summary>Campo de texto da pesquisa.</summary>
    public TextBox Campo { get; }

    /// <summary>Botao que dispara a pesquisa.</summary>
    public BotaoTema Botao { get; }

    /// <summary>Texto atual da pesquisa.</summary>
    public string TextoPesquisa => Campo.Text.Trim();

    /// <summary>Evento disparado quando o utilizador pesquisa.</summary>
    public event EventHandler? Pesquisado;

    private void AoPesquisar()
    {
        // A pesquisa é delegada ao formulário que consome o evento.
        Pesquisado?.Invoke(this, EventArgs.Empty);
    }
}
