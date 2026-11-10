using TechRepair.Controls;
using TechRepair.Forms.Dialogos;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Paginas;

/// <summary>Pagina de gestao de tecnicos.</summary>
public sealed class PaginaTecnicos : PaginaBase
{
    private readonly DataGridView _grelha = ConstrutorUi.Grelha();
    private readonly BarraPesquisa _pesquisa = new();
    private readonly ComboBox _cmbEstado = ConstrutorUi.CampoSelecao(150);
    private readonly Label _rotuloContagem = new();
    private BotaoTema _btnEditar = null!;
    private BotaoTema _btnEstado = null!;
    private BotaoTema _btnReparacoes = null!;
    private BotaoTema _btnEliminar = null!;
    private List<Tecnico> _tecnicos = new();

    /// <summary>Constrói a pesquisa, o filtro de estado, a grelha e os comandos de gestão de técnicos.</summary>
    public PaginaTecnicos()
    {
        Dock = DockStyle.Fill;
        BackColor = Tema.Fundo;

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Tema.Fundo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        // ---- Barra de ferramentas ----
        _cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbEstado.Items.Add("Todos os estados");
        _cmbEstado.Items.Add("Apenas ativos");
        _cmbEstado.Items.Add("Apenas inativos");
        _cmbEstado.SelectedIndex = 0;
        _cmbEstado.Width = 170;
        // Alterar o filtro de estado ou o texto de pesquisa volta a carregar a lista.
        _cmbEstado.SelectedIndexChanged += (_, _) => CarregarDados();

        BotaoTema btnNovo = BotaoTema.Primario("Novo técnico", IconeTipo.Adicionar);
        btnNovo.Size = new Size(135, 34);
        btnNovo.Click += (_, _) => NovoTecnico();

        BotaoTema btnEditar = BotaoTema.Secundario("Editar", IconeTipo.Editar);
        _btnEditar = btnEditar;
        btnEditar.Size = new Size(105, 34);
        btnEditar.Enabled = false;
        btnEditar.Click += (_, _) => EditarTecnico();

        BotaoTema btnEstado = BotaoTema.Secundario("Ativar / Desativar", IconeTipo.Atualizar);
        _btnEstado = btnEstado;
        btnEstado.Size = new Size(160, 34);
        btnEstado.Enabled = false;
        btnEstado.Click += (_, _) => AlterarEstado();

        BotaoTema btnReparacoes = BotaoTema.Secundario("Ver reparações", IconeTipo.Detalhes);
        _btnReparacoes = btnReparacoes;
        btnReparacoes.Size = new Size(140, 34);
        btnReparacoes.Enabled = false;
        btnReparacoes.Click += (_, _) => VerReparacoes();

        BotaoTema btnEliminar = BotaoTema.Perigo("Eliminar", IconeTipo.Eliminar);
        _btnEliminar = btnEliminar;
        btnEliminar.Size = new Size(115, 34);
        btnEliminar.Enabled = false;
        btnEliminar.Click += (_, _) => EliminarTecnico();

        BotaoTema btnAtualizar = BotaoTema.Secundario("Atualizar", IconeTipo.Atualizar);
        btnAtualizar.Size = new Size(115, 34);
        btnAtualizar.Click += (_, _) => CarregarDados();

        var painelEsquerda = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Tema.Fundo,
            Margin = new Padding(0)
        };
        painelEsquerda.Controls.Add(_pesquisa);
        painelEsquerda.Controls.Add(_cmbEstado);

        raiz.Controls.Add(CriarBarraFerramentasPersonalizado(painelEsquerda,
            btnNovo, btnEditar, btnEstado, btnReparacoes, btnEliminar, btnAtualizar), 0, 0);

        // ---- Grelha ----
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(0) };
        ConstrutorUi.Coluna(_grelha, "id", "ID", 40, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "nome", "Nome", 170);
        ConstrutorUi.Coluna(_grelha, "especialidade", "Especialidade", 160);
        ConstrutorUi.Coluna(_grelha, "telefone", "Telefone", 100);
        ConstrutorUi.Coluna(_grelha, "email", "Email", 180);
        ConstrutorUi.Coluna(_grelha, "reparacoes", "Repar.", 55, DataGridViewContentAlignment.MiddleCenter);
        ConstrutoruiEstado(_grelha);
        _grelha.Dock = DockStyle.Fill;
        _grelha.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditarTecnico(); };
        _grelha.SelectionChanged += (_, _) => AtualizarEstadoBotoes();
        cartao.Controls.Add(_grelha);
        raiz.Controls.Add(cartao, 0, 1);

        // ---- Rodape ----
        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo };
        _rotuloContagem.AutoSize = true;
        _rotuloContagem.Font = Tema.Fonte(8.5f);
        _rotuloContagem.ForeColor = Tema.TextoSuave;
        _rotuloContagem.Dock = DockStyle.Fill;
        _rotuloContagem.TextAlign = ContentAlignment.MiddleLeft;
        rodape.Controls.Add(_rotuloContagem);
        raiz.Controls.Add(rodape, 0, 2);

        Controls.Add(raiz);

        _pesquisa.Pesquisado += (_, _) => CarregarDados();
    }

    public override string Titulo => "Gestão de técnicos";
    public override string Subtitulo => "Equipa técnica, especialidades e atribuições";

    /// <summary>Atualiza os técnicos sempre que a página é apresentada.</summary>
    public override void Recarregar() => CarregarDados();

    /// <summary>Adiciona à grelha a coluna que indica se o técnico está ativo.</summary>
    private static void ConstrutoruiEstado(DataGridView grelha)
        => ConstrutorUi.Coluna(grelha, "estado", "Estado", 70, DataGridViewContentAlignment.MiddleCenter);

    /// <summary>Converte o filtro de estado, pesquisa os técnicos e atualiza linhas, estilos e contagem.</summary>
    private void CarregarDados()
    {
        // O valor nulo representa a opção sem restrição entre técnicos ativos e inativos.
        bool? somenteAtivos = _cmbEstado.SelectedIndex switch
        {
            1 => true,
            2 => false,
            _ => null
        };

        _tecnicos = Contexto.Tecnicos.Listar(
            string.IsNullOrWhiteSpace(_pesquisa.TextoPesquisa) ? null : _pesquisa.TextoPesquisa,
            somenteAtivos);

        _grelha.Rows.Clear();
        foreach (Tecnico tecnico in _tecnicos)
        {
            int indice = _grelha.Rows.Add(
                tecnico.IdTecnico,
                tecnico.Nome,
                tecnico.Especialidade ?? "-",
                tecnico.Telefone ?? "-",
                tecnico.Email ?? "-",
                tecnico.TotalReparacoes,
                tecnico.EstadoTexto);
            _grelha.Rows[indice].Cells["estado"].Style.ForeColor =
                tecnico.Ativo ? Tema.Verde : Tema.Cinza;
            _grelha.Rows[indice].Cells["estado"].Style.Font = Tema.Fonte(9f, true);
        }

        _rotuloContagem.Text = _tecnicos.Count == 1
            ? "1 técnico encontrado"
            : $"{_tecnicos.Count} técnicos encontrados";

        AtualizarEstadoBotoes();
    }

    /// <summary>Ativa os comandos que exigem registo selecionado e desativa-os quando não há seleção.</summary>
    private void AtualizarEstadoBotoes()
    {
        bool temSelecao = TecnicoSelecionado() is not null;
        _btnEditar.Enabled = temSelecao;
        _btnEstado.Enabled = temSelecao;
        _btnReparacoes.Enabled = temSelecao;
        _btnEliminar.Enabled = temSelecao;
    }

    /// <summary>Obtém o técnico da linha atual, verificando os limites da lista carregada.</summary>
    private Tecnico? TecnicoSelecionado()
    {
        if (_grelha.SelectedRows.Count == 0) return null;
        int indice = _grelha.SelectedRows[0].Index;
        if (indice < 0 || indice >= _tecnicos.Count) return null;
        return _tecnicos[indice];
    }

    /// <summary>Abre o registo de um técnico novo e recarrega a lista após a confirmação.</summary>
    private void NovoTecnico()
    {
        using var formulario = new FormularioTecnico(Contexto, null);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Exige uma seleção válida e abre o formulário de edição do técnico.</summary>
    private void EditarTecnico()
    {
        Tecnico? tecnico = TecnicoSelecionado();
        if (tecnico is null)
        {
            Ui.Aviso("Selecione um técnico na lista para o poder editar.", "Técnicos");
            return;
        }

        using var formulario = new FormularioTecnico(Contexto, tecnico);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Confirma a desativação quando aplicável e alterna o estado ativo do técnico.</summary>
    private void AlterarEstado()
    {
        Tecnico? tecnico = TecnicoSelecionado();
        if (tecnico is null)
        {
            Ui.Aviso("Selecione um técnico na lista.", "Técnicos");
            return;
        }

        // A desativação requer confirmação por retirar o técnico das novas atribuições.
        if (tecnico.Ativo)
        {
            if (!Ui.Confirmar(
                    $"Tem a certeza de que pretende desativar o técnico '{tecnico.Nome}'?\n\n" +
                    "O técnico deixa de aparecer nas novas atribuições, mas mantém-se identificado " +
                    "nas reparações anteriores.",
                    "Desativar técnico"))
            {
                return;
            }
        }

        ResultadoOperacao resultado = Contexto.Tecnicos.DefinirAtivo(tecnico.IdTecnico, !tecnico.Ativo);
        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Técnicos");
            CarregarDados();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Técnicos");
        }
    }

    /// <summary>Obtém as reparações atribuídas ao técnico e apresenta-as numa janela apenas de consulta.</summary>
    private void VerReparacoes()
    {
        Tecnico? tecnico = TecnicoSelecionado();
        if (tecnico is null)
        {
            Ui.Aviso("Selecione um técnico na lista para ver as reparações atribuídas.", "Técnicos");
            return;
        }

        List<Reparacao> reparacoes = Contexto.Tecnicos.ListarReparacoes(tecnico.IdTecnico);
        using var dialogo = new DetalheReparacaoForm(Contexto, $"Reparações atribuídas a {tecnico.Nome}", reparacoes);
        dialogo.ShowDialog(this);
    }

    /// <summary>Confirma a eliminação e apresenta o resultado do serviço, que preserva associações históricas.</summary>
    private void EliminarTecnico()
    {
        Tecnico? tecnico = TecnicoSelecionado();
        if (tecnico is null)
        {
            Ui.Aviso("Selecione um técnico na lista para o poder eliminar.", "Técnicos");
            return;
        }

        // Informa previamente que a existência de reparações pode levar à preservação do registo por desativação.
        if (!Ui.Confirmar(
                $"Tem a certeza de que pretende eliminar o técnico '{tecnico.Nome}'?\n\n" +
                "Se existirem reparações atribuídas, o sistema vai sugerir a desativação para preservar o histórico.",
                "Eliminar técnico"))
        {
            return;
        }

        ResultadoOperacao resultado = Contexto.Tecnicos.Eliminar(tecnico.IdTecnico);

        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Técnicos");
            CarregarDados();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Eliminação de técnico");
        }
    }

    /// <summary>Compõe a barra específica desta página com filtros à esquerda e ações à direita.</summary>
    private static TableLayoutPanel CriarBarraFerramentasPersonalizado(Control esquerda, params Control[] botoes)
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

        esquerda.Dock = DockStyle.Fill;
        esquerda.Margin = new Padding(0, 0, 12, 0);
        esquerda.AutoSize = true;
        tabela.Controls.Add(esquerda, 0, 0);

        var painelDireita = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Tema.Fundo,
            Margin = new Padding(0),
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
}
