using TechRepair.Controls;
using TechRepair.Forms.Dialogos;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Paginas;

/// <summary>Pagina de gestao de equipamentos.</summary>
public sealed class PaginaEquipamentos : PaginaBase
{
    private readonly DataGridView _grelha = ConstrutorUi.Grelha();
    private readonly BarraPesquisa _pesquisa = new();
    private readonly ComboBox _cmbCliente = ConstrutorUi.CampoSelecao(220);
    private readonly Label _rotuloContagem = new();
    private List<Equipamento> _equipamentos = new();

    /// <summary>Constrói a pesquisa, o filtro por cliente, a grelha e os comandos de equipamento.</summary>
    public PaginaEquipamentos()
    {
        Dock = DockStyle.Fill;
        BackColor = Tema.Fundo;

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Tema.Fundo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        // ---- Barra de ferramentas ----
        BotaoTema btnNovo = BotaoTema.Primario("Novo equipamento", IconeTipo.Adicionar);
        btnNovo.Size = new Size(160, 34);
        btnNovo.Click += (_, _) => NovoEquipamento();

        BotaoTema btnEditar = BotaoTema.Secundario("Editar", IconeTipo.Editar);
        btnEditar.Size = new Size(105, 34);
        btnEditar.Enabled = false;
        btnEditar.Click += (_, _) => EditarEquipamento();

        BotaoTema btnHistorico = BotaoTema.Secundario("Histórico", IconeTipo.Detalhes);
        btnHistorico.Size = new Size(120, 34);
        btnHistorico.Enabled = false;
        btnHistorico.Click += (_, _) => VerHistorico();

        BotaoTema btnEliminar = BotaoTema.Perigo("Eliminar", IconeTipo.Eliminar);
        btnEliminar.Size = new Size(115, 34);
        btnEliminar.Enabled = false;
        btnEliminar.Click += (_, _) => EliminarEquipamento();

        BotaoTema btnAtualizar = BotaoTema.Secundario("Atualizar", IconeTipo.Atualizar);
        btnAtualizar.Size = new Size(115, 34);
        btnAtualizar.Click += (_, _) => CarregarDados();

        var painelEsquerda = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Tema.Fundo,
            Margin = new Padding(0)
        };
        painelEsquerda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        painelEsquerda.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        painelEsquerda.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _pesquisa.Dock = DockStyle.Fill;
        _pesquisa.Width = 340;
        _pesquisa.Margin = new Padding(0, 0, 8, 0);
        _cmbCliente.Width = 210;
        _cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbCliente.DisplayMember = "Nome";
        _cmbCliente.SelectedIndexChanged += (_, _) => CarregarDados();

        painelEsquerda.Controls.Add(_pesquisa, 0, 0);
        painelEsquerda.Controls.Add(_cmbCliente, 1, 0);

        raiz.Controls.Add(painelEsquerda, 0, 0);
        raiz.Controls.Add(CriarBarraFerramentas(null,
            btnNovo, btnEditar, btnHistorico, btnEliminar, btnAtualizar), 0, 1);

        // ---- Grelha ----
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(0) };
        ConstrutorUi.Coluna(_grelha, "id", "ID", 40, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "tipo", "Tipo", 140);
        ConstrutorUi.Coluna(_grelha, "marca", "Marca", 100);
        ConstrutorUi.Coluna(_grelha, "modelo", "Modelo", 130);
        ConstrutorUi.Coluna(_grelha, "serie", "Nº de série", 120);
        ConstrutorUi.Coluna(_grelha, "cliente", "Cliente", 160);
        ConstrutorUi.Coluna(_grelha, "reparacoes", "Repar.", 55, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "data", "Data de registo", 100, DataGridViewContentAlignment.MiddleCenter);
        _grelha.Dock = DockStyle.Fill;
        _grelha.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditarEquipamento(); };
        // Os comandos dependentes de um registo só ficam disponíveis quando há uma linha válida selecionada.
        _grelha.SelectionChanged += (_, _) =>
        {
            bool temSelecao = EquipamentoSelecionado() is not null;
            btnEditar.Enabled = temSelecao;
            btnHistorico.Enabled = temSelecao;
            btnEliminar.Enabled = temSelecao;
        };
        cartao.Controls.Add(_grelha);
        raiz.Controls.Add(cartao, 0, 2);

        // ---- Rodape ----
        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo };
        _rotuloContagem.AutoSize = true;
        _rotuloContagem.Font = Tema.Fonte(8.5f);
        _rotuloContagem.ForeColor = Tema.TextoSuave;
        _rotuloContagem.Dock = DockStyle.Fill;
        _rotuloContagem.TextAlign = ContentAlignment.MiddleLeft;
        rodape.Controls.Add(_rotuloContagem);
        raiz.Controls.Add(rodape, 0, 3);

        Controls.Add(raiz);

        // A pesquisa textual também atualiza a grelha com o filtro de proprietário atualmente escolhido.
        _pesquisa.Pesquisado += (_, _) => CarregarDados();
    }

    public override string Titulo => "Gestão de equipamentos";
    public override string Subtitulo => "Equipamentos registados, proprietários e histórico de reparações";

    /// <summary>Atualiza primeiro os clientes do filtro e depois os equipamentos apresentados.</summary>
    public override void Recarregar()
    {
        CarregarListaClientes();
        CarregarDados();
    }

    /// <summary>Atualiza o filtro de clientes preservando a opção selecionada sempre que ainda existe.</summary>
    private void CarregarListaClientes()
    {
        int selecionado = _cmbCliente.SelectedItem is Cliente cliente ? cliente.IdCliente : 0;
        _cmbCliente.Items.Clear();
        _cmbCliente.Items.Add(new Cliente { IdCliente = 0, Nome = "Todos os clientes" });

        foreach (Cliente item in Contexto.Clientes.Listar())
        {
            _cmbCliente.Items.Add(item);
        }

        int indice = _cmbCliente.Items.Cast<Cliente>().ToList().FindIndex(c => c.IdCliente == selecionado);
        _cmbCliente.SelectedIndex = indice >= 0 ? indice : 0;
    }

    /// <summary>Aplica a pesquisa e o filtro por proprietário e atualiza a grelha e a contagem.</summary>
    private void CarregarDados()
    {
        int? clienteId = _cmbCliente.SelectedItem is Cliente cliente && cliente.IdCliente > 0
            ? cliente.IdCliente
            : null;

        _equipamentos = Contexto.Equipamentos.Listar(
            string.IsNullOrWhiteSpace(_pesquisa.TextoPesquisa) ? null : _pesquisa.TextoPesquisa,
            clienteId);

        _grelha.Rows.Clear();
        foreach (Equipamento equipamento in _equipamentos)
        {
            _grelha.Rows.Add(
                equipamento.IdEquipamento,
                equipamento.TipoEquipamento,
                equipamento.Marca,
                equipamento.Modelo ?? "-",
                equipamento.NumeroSerie ?? "-",
                equipamento.NomeCliente,
                equipamento.TotalReparacoes,
                Formatacao.Data(equipamento.DataRegisto));
        }

        _rotuloContagem.Text = _equipamentos.Count == 1
            ? "1 equipamento encontrado"
            : $"{_equipamentos.Count} equipamentos encontrados";
    }

    /// <summary>Resolve a linha selecionada para o equipamento correspondente, validando o índice da lista.</summary>
    private Equipamento? EquipamentoSelecionado()
    {
        if (_grelha.SelectedRows.Count == 0) return null;
        int indice = _grelha.SelectedRows[0].Index;
        if (indice < 0 || indice >= _equipamentos.Count) return null;
        return _equipamentos[indice];
    }

    /// <summary>Abre o formulário de criação e atualiza a grelha após uma gravação bem-sucedida.</summary>
    private void NovoEquipamento()
    {
        using var formulario = new FormularioEquipamento(Contexto, null);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Exige um equipamento selecionado antes de abrir o formulário de edição.</summary>
    private void EditarEquipamento()
    {
        Equipamento? equipamento = EquipamentoSelecionado();
        if (equipamento is null)
        {
            Ui.Aviso("Selecione um equipamento na lista para o poder editar.", "Equipamentos");
            return;
        }

        using var formulario = new FormularioEquipamento(Contexto, equipamento);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Abre a consulta do histórico do equipamento selecionado.</summary>
    private void VerHistorico()
    {
        Equipamento? equipamento = EquipamentoSelecionado();
        if (equipamento is null)
        {
            Ui.Aviso("Selecione um equipamento na lista para consultar o histórico.", "Equipamentos");
            return;
        }

        using var historico = new HistoricoEquipamentoForm(Contexto, equipamento);
        historico.ShowDialog(this);
    }

    /// <summary>Confirma a eliminação, delega-a no serviço e atualiza a lista conforme o resultado.</summary>
    private void EliminarEquipamento()
    {
        Equipamento? equipamento = EquipamentoSelecionado();
        if (equipamento is null)
        {
            Ui.Aviso("Selecione um equipamento na lista para o poder eliminar.", "Equipamentos");
            return;
        }

        // A confirmação evita uma eliminação acidental; o serviço impede a remoção de equipamentos associados a reparações.
        if (!Ui.Confirmar(
                $"Tem a certeza de que pretende eliminar o equipamento '{equipamento.DescricaoCompleta}'?\n\n" +
                "A eliminação só é possível se o equipamento não tiver reparações associadas.",
                "Eliminar equipamento"))
        {
            return;
        }

        ResultadoOperacao resultado = Contexto.Equipamentos.Eliminar(equipamento.IdEquipamento);

        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Equipamentos");
            CarregarDados();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Eliminação de equipamento");
        }
    }

}
