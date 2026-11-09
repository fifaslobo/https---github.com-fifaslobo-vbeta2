using TechRepair.Controls;
using TechRepair.Forms.Paginas;
using TechRepair.Helpers;
using TechRepair.Services;

namespace TechRepair.Forms;

/// <summary>
/// Janela principal da aplicacao: menu lateral de navegacao, barra superior
/// com o titulo da pagina e painel de conteudo onde sao apresentadas as paginas.
/// </summary>
public sealed class MainForm : Form
{
    private readonly ContextoAplicacao _contexto;
    private readonly Dictionary<string, PaginaBase> _paginas = new();
    private readonly Dictionary<string, BotaoMenu> _botoesMenu = new();
    private readonly TableLayoutPanel _painelMenu = new();
    private BotaoMenu _botaoInicio = null!;
    private readonly Panel _hostPaginas = new();
    private readonly Label _rotuloTitulo = new();
    private readonly Label _rotuloSubtitulo = new();
    private readonly Label _rotuloRelogio = new();
    private readonly System.Windows.Forms.Timer _temporizador = new() { Interval = 30000 };
    private string _paginaAtual = string.Empty;

    /// <summary>Inicializa a janela, regista as páginas, ativa o relógio e apresenta o painel inicial.</summary>
    public MainForm(ContextoAplicacao contexto)
    {
        _contexto = contexto;

        SuspendLayout();
        try
        {
            ConfigurarJanela();
            ConstruirInterface();
            RegistarPaginas();
        }
        finally
        {
            ResumeLayout(true);
        }

        // O temporizador mantém a hora do cabeçalho atualizada durante a utilização da janela.
        _temporizador.Tick += (_, _) => AtualizarRelogio();
        _temporizador.Start();

        Navegar("Painel");
    }

    /// <summary>Define as dimensões, o posicionamento e as opções gerais da janela principal.</summary>
    private void ConfigurarJanela()
    {
        Text = "TechRepair - Sistema de Gestão de Reparações de Equipamentos Informáticos";
        Icon = null;
        ClientSize = new Size(1360, 800);
        MinimumSize = new Size(1120, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Fundo;
        Font = Tema.Fonte(9f);
        KeyPreview = true;
    }

    /// <summary>Constrói o menu lateral, o cabeçalho, o relógio e a área onde as páginas são apresentadas.</summary>
    private void ConstruirInterface()
    {
        // ---- Painel lateral ----
        var barraLateral = new TableLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 232,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Tema.AzulEscuro
        };
        barraLateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        barraLateral.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));
        barraLateral.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        barraLateral.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        barraLateral.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));

        var marca = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.AzulEscuro,
            Padding = new Padding(0)
        };
        marca.Controls.Add(new Label
        {
            Text = "TechRepair",
            AutoSize = true,
            Font = Tema.Fonte(17f, true),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(18, 16)
        });
        marca.Controls.Add(new Label
        {
            Text = "Assistência Técnica",
            AutoSize = true,
            Font = Tema.Fonte(9f),
            ForeColor = Color.FromArgb(150, 180, 214),
            BackColor = Color.Transparent,
            Location = new Point(20, 48)
        });
        _botaoInicio = new BotaoMenu
        {
            Text = "Início",
            Icone = IconeTipo.Painel,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        // Os cliques no menu alteram a página visível através do método central de navegação.
        _botaoInicio.Click += (_, _) => Navegar("Painel");
        barraLateral.Controls.Add(marca, 0, 0);
        barraLateral.Controls.Add(_botaoInicio, 0, 1);

        _painelMenu.Dock = DockStyle.Fill;
        _painelMenu.ColumnCount = 1;
        _painelMenu.RowCount = 0;
        _painelMenu.BackColor = Tema.AzulEscuro;
        _painelMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        barraLateral.Controls.Add(_painelMenu, 0, 2);

        var rodape = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(11, 33, 56),
            Padding = new Padding(18, 8, 12, 8)
        };
        rodape.Controls.Add(new Label
        {
            Text = "Base de dados: techrepair.db (SQLite)",
            AutoSize = true,
            Font = Tema.Fonte(8f),
            ForeColor = Color.FromArgb(120, 148, 180),
            BackColor = Color.Transparent,
            Location = new Point(18, 12)
        });
        rodape.Controls.Add(new Label
        {
            Text = "Versão 1.0.0  ·  .NET + Windows Forms",
            AutoSize = true,
            Font = Tema.Fonte(8f),
            ForeColor = Color.FromArgb(96, 124, 156),
            BackColor = Color.Transparent,
            Location = new Point(18, 32)
        });
        barraLateral.Controls.Add(rodape, 0, 3);

        // ---- Barra superior ----
        var barraSuperior = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Tema.Branco,
            Padding = new Padding(24, 12, 24, 10)
        };

        _rotuloTitulo.AutoSize = true;
        _rotuloTitulo.Font = Tema.Fonte(16f, true);
        _rotuloTitulo.ForeColor = Tema.AzulEscuro;
        _rotuloTitulo.BackColor = Color.Transparent;
        _rotuloTitulo.Location = new Point(24, 12);
        barraSuperior.Controls.Add(_rotuloTitulo);

        _rotuloSubtitulo.AutoSize = true;
        _rotuloSubtitulo.Font = Tema.Fonte(9f);
        _rotuloSubtitulo.ForeColor = Tema.TextoSuave;
        _rotuloSubtitulo.BackColor = Color.Transparent;
        _rotuloSubtitulo.Location = new Point(26, 40);
        barraSuperior.Controls.Add(_rotuloSubtitulo);

        _rotuloRelogio.AutoSize = true;
        _rotuloRelogio.Font = Tema.Fonte(9f);
        _rotuloRelogio.ForeColor = Tema.TextoSuave;
        _rotuloRelogio.BackColor = Color.Transparent;
        _rotuloRelogio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        barraSuperior.Controls.Add(_rotuloRelogio);
        _rotuloRelogio.Location = new Point(1100, 26);
        // Reposiciona o relógio junto à margem direita sempre que a barra muda de dimensão.
        barraSuperior.Resize += (_, _) =>
            _rotuloRelogio.Location = new Point(barraSuperior.Width - _rotuloRelogio.Width - 24, 26);

        barraSuperior.Controls.Add(new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Tema.Borda
        });

        // ---- Painel de conteudo ----
        _hostPaginas.Dock = DockStyle.Fill;
        _hostPaginas.BackColor = Tema.Fundo;
        _hostPaginas.Padding = new Padding(20, 18, 20, 18);

        Controls.Add(_hostPaginas);
        Controls.Add(barraSuperior);
        Controls.Add(barraLateral);

        AtualizarRelogio();
    }

    /// <summary>Cria e regista as páginas disponíveis na navegação principal.</summary>
    private void RegistarPaginas()
    {
        RegistarPagina("Painel", "Painel", "Visão geral da atividade da assistência técnica",
            IconeTipo.Painel, new PaginaPainel());
        RegistarPagina("Clientes", "Clientes", "Gestão dos clientes da empresa",
            IconeTipo.Clientes, new PaginaClientes());
        RegistarPagina("Equipamentos", "Equipamentos", "Equipamentos registados e respetivos proprietários",
            IconeTipo.Equipamentos, new PaginaEquipamentos());
        RegistarPagina("Tecnicos", "Técnicos", "Equipa técnica e atribuições",
            IconeTipo.Tecnicos, new PaginaTecnicos());
        RegistarPagina("Reparacoes", "Reparações", "Ordens de reparação e intervenções técnicas",
            IconeTipo.Reparacoes, new PaginaReparacoes());
        RegistarPagina("Relatorios", "Relatórios", "Consultas, filtros e exportação de resultados",
            IconeTipo.Relatorios, new PaginaRelatorios());
        RegistarPagina("BaseDados", "Base de dados", "Manutenção e informações da base de dados SQLite",
            IconeTipo.Info, new PaginaBaseDados());
    }

    /// <summary>Associa a página ao contexto e cria o botão de navegação, exceto para o painel inicial.</summary>
    private void RegistarPagina(string chave, string titulo, string subtitulo, IconeTipo icone, PaginaBase pagina)
    {
        pagina.Contexto = _contexto;
        pagina.Dock = DockStyle.Fill;
        _paginas[chave] = pagina;
        _hostPaginas.Controls.Add(pagina);

        if (chave == "Painel") return;

        var botao = new BotaoMenu
        {
            Text = titulo,
            Icone = icone,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        botao.Click += (_, _) => Navegar(chave);

        _botoesMenu[chave] = botao;
        _painelMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        _painelMenu.Controls.Add(botao, 0, _painelMenu.RowCount);
        _painelMenu.RowCount++;
    }

    /// <summary>Muda a pagina apresentada e atualiza o cabecalho.</summary>
    /// <summary>Apresenta a página indicada, atualiza a seleção do menu e recarrega os respetivos dados.</summary>
    public void Navegar(string chave)
    {
        // Ignora chaves que não correspondam a uma página registada.
        if (!_paginas.TryGetValue(chave, out PaginaBase? pagina)) return;

        _paginaAtual = chave;

        foreach (KeyValuePair<string, PaginaBase> par in _paginas)
        {
            par.Value.Visible = par.Key == chave;
        }

        foreach (KeyValuePair<string, BotaoMenu> par in _botoesMenu)
        {
            par.Value.Selecionado = par.Key == chave;
        }
        _botaoInicio.Selecionado = chave == "Painel";

        _rotuloTitulo.Text = pagina.Titulo;
        _rotuloSubtitulo.Text = pagina.Subtitulo;

        pagina.Recarregar();
    }

    /// <summary>Recarrega a pagina atualmente visivel (usado apos alterar dados).</summary>
    /// <summary>Recarrega apenas a página atualmente apresentada.</summary>
    public void AtualizarPaginaAtual()
    {
        if (!_paginas.TryGetValue(_paginaAtual, out PaginaBase? pagina)) return;
        pagina.Recarregar();
    }

    /// <summary>Recarrega todas as paginas (por exemplo apos inserir dados de demonstração).</summary>
    /// <summary>Recarrega todas as páginas, por exemplo após uma alteração global dos dados.</summary>
    public void AtualizarTodasAsPaginas()
    {
        foreach (PaginaBase pagina in _paginas.Values)
        {
            pagina.Recarregar();
        }
    }

    /// <summary>Atualiza a hora apresentada no cabeçalho segundo a cultura de formatação da aplicação.</summary>
    private void AtualizarRelogio()
    {
        _rotuloRelogio.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm", Formatacao.Cultura);
    }

    /// <summary>Liberta o temporizador da janela antes de concluir o encerramento normal.</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _temporizador.Stop();
        _temporizador.Dispose();
        base.OnFormClosing(e);
    }
}
