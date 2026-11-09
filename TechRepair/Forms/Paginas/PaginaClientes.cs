using TechRepair.Controls;
using TechRepair.Forms.Dialogos;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Paginas;

/// <summary>Pagina de gestao de clientes.</summary>
public sealed class PaginaClientes : PaginaBase
{
    private readonly DataGridView _grelha = ConstrutorUi.Grelha();
    private readonly BarraPesquisa _pesquisa = new();
    private readonly Label _rotuloContagem = new();
    private List<Cliente> _clientes = new();

    /// <summary>Constrói a pesquisa, a grelha de clientes e os comandos de gestão disponíveis.</summary>
    public PaginaClientes()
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
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        // ---- Barra de ferramentas ----
        BotaoTema btnNovo = BotaoTema.Primario("Novo cliente", IconeTipo.Adicionar);
        btnNovo.Size = new Size(130, 34);
        btnNovo.Click += (_, _) => NovoCliente();

        BotaoTema btnEditar = BotaoTema.Secundario("Editar", IconeTipo.Editar);
        btnEditar.Size = new Size(105, 34);
        btnEditar.Click += (_, _) => EditarCliente();

        BotaoTema btnFicha = BotaoTema.Secundario("Ver ficha", IconeTipo.Detalhes);
        btnFicha.Size = new Size(115, 34);
        btnFicha.Click += (_, _) => VerFicha();

        BotaoTema btnEliminar = BotaoTema.Perigo("Eliminar", IconeTipo.Eliminar);
        btnEliminar.Size = new Size(115, 34);
        btnEliminar.Click += (_, _) => EliminarCliente();

        BotaoTema btnAtualizar = BotaoTema.Discreto("Atualizar", IconeTipo.Atualizar);
        btnAtualizar.Size = new Size(115, 34);
        btnAtualizar.Click += (_, _) => CarregarDados();

        // Separa a pesquisa dos comandos para que todos os botões caibam em janelas estreitas.
        raiz.Controls.Add(CriarBarraFerramentas(_pesquisa), 0, 0);
        raiz.Controls.Add(CriarBarraFerramentas(null, btnNovo, btnEditar, btnFicha, btnEliminar, btnAtualizar), 0, 1);

        // ---- Grelha ----
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(0) };
        ConstrutorUi.Coluna(_grelha, "id", "ID", 40, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "nome", "Nome", 170);
        ConstrutorUi.Coluna(_grelha, "nif", "NIF", 90);
        ConstrutorUi.Coluna(_grelha, "telefone", "Telefone", 90);
        ConstrutorUi.Coluna(_grelha, "email", "Email", 170);
        ConstrutorUi.Coluna(_grelha, "equipamentos", "Equip.", 55, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "reparacoes", "Repar.", 55, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "dataregisto", "Data de registo", 90, DataGridViewContentAlignment.MiddleCenter);
        _grelha.Dock = DockStyle.Fill;
        // Eventos da grelha e da pesquisa encaminham para edição ou atualizam os resultados apresentados.
        _grelha.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditarCliente(); };
        _grelha.SelectionChanged += (_, _) => AtualizarEstadoBotoes();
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

        _pesquisa.Pesquisado += (_, _) => CarregarDados();
    }

    public override string Titulo => "Gestão de clientes";
    public override string Subtitulo => "Registar, consultar e editar os clientes da empresa";

    /// <summary>Volta a consultar a lista quando a página é apresentada.</summary>
    public override void Recarregar() => CarregarDados();

    /// <summary>Pesquisa clientes, repõe as linhas da grelha e atualiza a contagem apresentada.</summary>
    private void CarregarDados()
    {
        _clientes = Contexto.Clientes.Listar(string.IsNullOrWhiteSpace(_pesquisa.TextoPesquisa) ? null : _pesquisa.TextoPesquisa);

        _grelha.Rows.Clear();
        foreach (Cliente cliente in _clientes)
        {
            _grelha.Rows.Add(
                cliente.IdCliente,
                cliente.Nome,
                cliente.Nif ?? "-",
                cliente.Telefone ?? "-",
                cliente.Email ?? "-",
                cliente.TotalEquipamentos,
                cliente.TotalReparacoes,
                Formatacao.Data(cliente.DataRegisto));
        }

        _rotuloContagem.Text = _clientes.Count == 1
            ? "1 cliente encontrado"
            : $"{_clientes.Count} clientes encontrados";

        AtualizarEstadoBotoes();
    }

    /// <summary>Obtém o cliente associado à linha selecionada, verificando se o índice continua válido.</summary>
    private Cliente? ClienteSelecionado()
    {
        if (_grelha.SelectedRows.Count == 0) return null;
        int indice = _grelha.SelectedRows[0].Index;
        if (indice < 0 || indice >= _clientes.Count) return null;
        return _clientes[indice];
    }

    /// <summary>Ponto reservado para ativar ou desativar comandos de acordo com a seleção atual.</summary>
    private void AtualizarEstadoBotoes()
    {
        // Mantido para permitir ativar/desativar botoes conforme a selecao.
    }

    /// <summary>Abre o formulário de criação e atualiza a lista quando um novo cliente é guardado.</summary>
    private void NovoCliente()
    {
        using var formulario = new FormularioCliente(Contexto, null);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Exige uma seleção antes de abrir o formulário de edição do cliente.</summary>
    private void EditarCliente()
    {
        Cliente? cliente = ClienteSelecionado();
        // Sem uma linha válida não existe registo que possa ser editado.
        if (cliente is null)
        {
            Ui.Aviso("Selecione um cliente na lista para o poder editar.", "Clientes");
            return;
        }

        using var formulario = new FormularioCliente(Contexto, cliente);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Abre a ficha de consulta do cliente selecionado.</summary>
    private void VerFicha()
    {
        Cliente? cliente = ClienteSelecionado();
        if (cliente is null)
        {
            Ui.Aviso("Selecione um cliente na lista para consultar a ficha.", "Clientes");
            return;
        }

        using var ficha = new FichaClienteForm(Contexto, cliente.IdCliente);
        ficha.ShowDialog(this);
    }

    /// <summary>Confirma a intenção, delega a eliminação e comunica o resultado ao utilizador.</summary>
    private void EliminarCliente()
    {
        Cliente? cliente = ClienteSelecionado();
        if (cliente is null)
        {
            Ui.Aviso("Selecione um cliente na lista para o poder eliminar.", "Clientes");
            return;
        }

        // A confirmação evita uma eliminação acidental; o serviço verifica também as associações existentes.
        if (!Ui.Confirmar(
                $"Tem a certeza de que pretende eliminar o cliente '{cliente.Nome}'?\n\n" +
                "A eliminação só é possível se não existirem equipamentos ou reparações associados.",
                "Eliminar cliente"))
        {
            return;
        }

        ResultadoOperacao resultado = Contexto.Clientes.Eliminar(cliente.IdCliente);

        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Clientes");
            CarregarDados();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Eliminação de cliente");
        }
    }
}
