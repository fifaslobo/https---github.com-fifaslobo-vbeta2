using TechRepair.Controls;
using TechRepair.Forms.Dialogos;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Paginas;

/// <summary>Pagina principal de gestao de ordens de reparacao.</summary>
public sealed class PaginaReparacoes : PaginaBase
{
    private readonly DataGridView _grelha = ConstrutorUi.Grelha();
    private readonly BarraPesquisa _pesquisa = new();
    private readonly ComboBox _cmbEstado = ConstrutorUi.CampoSelecao(200);
    private readonly ComboBox _cmbTecnico = ConstrutorUi.CampoSelecao(190);
    private readonly ComboBox _cmbCliente = ConstrutorUi.CampoSelecao(190);
    private readonly DateTimePicker _dtpDe = ConstrutorUi.CampoData(permiteHora: false, largura: 120);
    private readonly DateTimePicker _dtpAte = ConstrutorUi.CampoData(permiteHora: false, largura: 120);
    private readonly Label _rotuloContagem = new();
    private readonly Label _rotuloTotal = new();
    private BotaoTema _btnEditar = null!;
    private BotaoTema _btnDetalhes = null!;
    private BotaoTema _btnEstado = null!;
    private BotaoTema _btnEliminar = null!;
    private List<Reparacao> _reparacoes = new();

    /// <summary>Constrói os filtros, ações, grelha e resumos da lista principal de reparações.</summary>
    public PaginaReparacoes()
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
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 72f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        // ---- Linha de filtros ----
        var painelFiltros = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Tema.Fundo,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 8)
        };

        _cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbEstado.Items.Add("Todos os estados");
        foreach ((EstadoReparacao estado, string texto) in EstadoReparacaoHelper.Todos)
        {
            _cmbEstado.Items.Add(texto);
        }
        _cmbEstado.SelectedIndex = 0;
        // As alterações dos filtros voltam a consultar a lista com os critérios atuais.
        _cmbEstado.SelectedIndexChanged += (_, _) => CarregarDados();

        _cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTecnico.Width = 190;
        _cmbTecnico.DisplayMember = nameof(Tecnico.Nome);

        _cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbCliente.Width = 190;
        _cmbCliente.DisplayMember = nameof(Cliente.Nome);

        // As datas só entram no filtro quando a respetiva caixa está selecionada.
        _dtpDe.ShowCheckBox = true;
        _dtpDe.Checked = false;
        _dtpDe.ValueChanged += (_, _) => CarregarDados();

        _dtpAte.ShowCheckBox = true;
        _dtpAte.Checked = false;
        _dtpAte.ValueChanged += (_, _) => CarregarDados();

        painelFiltros.Controls.Add(_pesquisa);
        painelFiltros.Controls.Add(CaixaFiltro("Estado", _cmbEstado));
        painelFiltros.Controls.Add(CaixaFiltro("Técnico", _cmbTecnico));
        painelFiltros.Controls.Add(CaixaFiltro("Cliente", _cmbCliente));
        painelFiltros.Controls.Add(CaixaData("Data de", _dtpDe));
        painelFiltros.Controls.Add(CaixaData("Data até", _dtpAte));

        raiz.Controls.Add(painelFiltros, 0, 0);

        // ---- Linha de acoes ----
        BotaoTema btnNova = BotaoTema.Primario("Nova reparação", IconeTipo.Adicionar);
        btnNova.Size = new Size(150, 34);
        btnNova.Click += (_, _) => NovaReparacao();

        BotaoTema btnEditar = BotaoTema.Secundario("Editar", IconeTipo.Editar);
        _btnEditar = btnEditar;
        btnEditar.Size = new Size(100, 34);
        btnEditar.Enabled = false;
        btnEditar.Click += (_, _) => EditarReparacao();

        BotaoTema btnDetalhes = BotaoTema.Secundario("Intervenções", IconeTipo.Detalhes);
        _btnDetalhes = btnDetalhes;
        btnDetalhes.Size = new Size(130, 34);
        btnDetalhes.Enabled = false;
        btnDetalhes.Click += (_, _) => VerDetalhe();

        BotaoTema btnEstado = BotaoTema.Secundario("Alterar estado", IconeTipo.Atualizar);
        _btnEstado = btnEstado;
        btnEstado.Size = new Size(135, 34);
        btnEstado.Enabled = false;
        btnEstado.Click += (_, _) => AlterarEstado();

        BotaoTema btnEliminar = BotaoTema.Perigo("Eliminar", IconeTipo.Eliminar);
        _btnEliminar = btnEliminar;
        btnEliminar.Size = new Size(110, 34);
        btnEliminar.Enabled = false;
        btnEliminar.Click += (_, _) => EliminarReparacao();

        BotaoTema btnExportar = BotaoTema.Secundario("Exportar CSV", IconeTipo.Exportar);
        btnExportar.Size = new Size(130, 34);
        btnExportar.Click += (_, _) => ExportarCsv();

        BotaoTema btnAtualizar = BotaoTema.Secundario("Atualizar", IconeTipo.Atualizar);
        btnAtualizar.Size = new Size(110, 34);
        btnAtualizar.Click += (_, _) => CarregarDados();

        var painelAcoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoScroll = false,
            BackColor = Tema.Fundo,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        foreach (BotaoTema botao in new[] { btnNova, btnEditar, btnDetalhes, btnEstado, btnEliminar, btnExportar, btnAtualizar })
        {
            botao.Margin = new Padding(6, 0, 0, 0);
            painelAcoes.Controls.Add(botao);
        }
        raiz.Controls.Add(painelAcoes, 0, 1);

        // ---- Grelha ----
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(0) };
        ConstrutorUi.Coluna(_grelha, "numero", "Nº", 65);
        ConstrutorUi.Coluna(_grelha, "cliente", "Cliente", 150);
        ConstrutorUi.Coluna(_grelha, "equipamento", "Equipamento", 180);
        ConstrutorUi.Coluna(_grelha, "entrada", "Data de entrada", 100, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "conclusao", "Data de conclusão", 100, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "tecnico", "Técnico", 130);
        ConstrutorUi.Coluna(_grelha, "estado", "Estado", 130);
        ConstrutorUi.Coluna(_grelha, "total", "Valor total", 90, DataGridViewContentAlignment.MiddleRight);
        _grelha.Dock = DockStyle.Fill;
        _grelha.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) VerDetalhe(); };
        _grelha.SelectionChanged += (_, _) => AtualizarEstadoBotoes();
        cartao.Controls.Add(_grelha);
        raiz.Controls.Add(cartao, 0, 2);

        // ---- Rodape ----
        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo };
        _rotuloContagem.AutoSize = true;
        _rotuloContagem.Font = Tema.Fonte(8.5f);
        _rotuloContagem.ForeColor = Tema.TextoSuave;
        _rotuloContagem.Dock = DockStyle.Left;
        _rotuloContagem.TextAlign = ContentAlignment.MiddleLeft;
        rodape.Controls.Add(_rotuloContagem);

        _rotuloTotal.AutoSize = true;
        _rotuloTotal.Font = Tema.Fonte(9.5f, true);
        _rotuloTotal.ForeColor = Tema.AzulEscuro;
        _rotuloTotal.Dock = DockStyle.Right;
        _rotuloTotal.TextAlign = ContentAlignment.MiddleRight;
        rodape.Controls.Add(_rotuloTotal);

        raiz.Controls.Add(rodape, 0, 3);

        Controls.Add(raiz);

        _pesquisa.Pesquisado += (_, _) => CarregarDados();
    }

    public override string Titulo => "Gestão de reparações";
    public override string Subtitulo => "Ordens de reparação, estado das reparações e intervenções técnicas";

    /// <summary>Atualiza as opções dos filtros e recarrega a lista de reparações.</summary>
    public override void Recarregar()
    {
        CarregarListasFiltro();
        CarregarDados();
    }

    /// <summary>Cria o agrupamento visual de um filtro com rótulo e controlo.</summary>
    private static Control CaixaFiltro(string rotulo, Control controlo)
    {
        var painel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Tema.Fundo,
            Margin = new Padding(0, 0, 16, 0),
            Padding = new Padding(0)
        };

        var etiqueta = ConstrutorUi.Rotulo(rotulo, 8f, true, Tema.TextoSuave);
        etiqueta.AutoSize = true;
        painel.Controls.Add(etiqueta);

        controlo.Width = Math.Max(controlo.Width, 150);
        painel.Controls.Add(controlo);
        return painel;
    }

    /// <summary>Cria o agrupamento visual de um filtro de data.</summary>
    private static Control CaixaData(string rotulo, DateTimePicker controlo)
    {
        var painel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Tema.Fundo,
            Margin = new Padding(0, 0, 16, 0),
            Padding = new Padding(0)
        };

        var etiqueta = ConstrutorUi.Rotulo(rotulo, 8f, true, Tema.TextoSuave);
        etiqueta.AutoSize = true;
        painel.Controls.Add(etiqueta);
        painel.Controls.Add(controlo);
        return painel;
    }

    /// <summary>Atualiza técnicos e clientes disponíveis, preservando a seleção quando possível.</summary>
    private void CarregarListasFiltro()
    {
        int tecnicoSelecionado = _cmbTecnico.SelectedItem is Tecnico tecnico ? tecnico.IdTecnico : 0;
        int clienteSelecionado = _cmbCliente.SelectedItem is Cliente cliente ? cliente.IdCliente : 0;

        _cmbTecnico.Items.Clear();
        _cmbTecnico.Items.Add(new Tecnico { IdTecnico = 0, Nome = "Todos os técnicos" });
        foreach (Tecnico item in Contexto.Tecnicos.Listar())
        {
            _cmbTecnico.Items.Add(item);
        }
        int indiceTecnico = _cmbTecnico.Items.Cast<Tecnico>().ToList().FindIndex(t => t.IdTecnico == tecnicoSelecionado);
        _cmbTecnico.SelectedIndex = indiceTecnico >= 0 ? indiceTecnico : 0;

        _cmbCliente.Items.Clear();
        _cmbCliente.Items.Add(new Cliente { IdCliente = 0, Nome = "Todos os clientes" });
        foreach (Cliente item in Contexto.Clientes.Listar())
        {
            _cmbCliente.Items.Add(item);
        }
        int indiceCliente = _cmbCliente.Items.Cast<Cliente>().ToList().FindIndex(c => c.IdCliente == clienteSelecionado);
        _cmbCliente.SelectedIndex = indiceCliente >= 0 ? indiceCliente : 0;
    }

    /// <summary>Constrói o filtro atual, consulta as reparações e atualiza grelha, contagem, total e comandos.</summary>
    private void CarregarDados()
    {
        // Critérios vazios ou opções genéricas são convertidos em nulo para não restringir a consulta.
        var filtro = new FiltroReparacao
        {
            Texto = string.IsNullOrWhiteSpace(_pesquisa.TextoPesquisa) ? null : _pesquisa.TextoPesquisa,
            Estado = _cmbEstado.SelectedIndex > 0
                ? EstadoReparacaoHelper.FromTexto(_cmbEstado.SelectedItem?.ToString())
                : null,
            TecnicoId = _cmbTecnico.SelectedItem is Tecnico tecnico && tecnico.IdTecnico > 0
                ? tecnico.IdTecnico
                : null,
            ClienteId = _cmbCliente.SelectedItem is Cliente cliente && cliente.IdCliente > 0
                ? cliente.IdCliente
                : null,
            DataDe = _dtpDe.Checked ? _dtpDe.Value : null,
            DataAte = _dtpAte.Checked ? _dtpAte.Value : null
        };

        _reparacoes = Contexto.Reparacoes.Listar(filtro);

        _grelha.Rows.Clear();
        foreach (Reparacao reparacao in _reparacoes)
        {
            int indice = _grelha.Rows.Add(
                reparacao.Numero,
                reparacao.NomeCliente,
                reparacao.EquipamentoDescricao,
                Formatacao.Data(reparacao.DataEntrada),
                Formatacao.Data(reparacao.DataConclusao),
                reparacao.TecnicoTexto,
                reparacao.EstadoTexto,
                Formatacao.Dinheiro(reparacao.CustoTotal));

            _grelha.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(reparacao.EstadoTexto);
            _grelha.Rows[indice].Cells["estado"].Style.Font = Tema.Fonte(9f, true);
        }

        _rotuloContagem.Text = _reparacoes.Count == 1
            ? "1 reparação encontrada"
            : $"{_reparacoes.Count} reparações encontradas";
        _rotuloTotal.Text = $"Valor total: {Formatacao.Dinheiro(_reparacoes.Sum(r => r.CustoTotal))}";
        AtualizarEstadoBotoes();
    }

    /// <summary>Ativa as ações sobre reparações apenas quando existe uma linha selecionada válida.</summary>
    private void AtualizarEstadoBotoes()
    {
        bool temSelecao = ReparacaoSelecionada() is not null;
        _btnEditar.Enabled = temSelecao;
        _btnDetalhes.Enabled = temSelecao;
        _btnEstado.Enabled = temSelecao;
        _btnEliminar.Enabled = temSelecao;
    }

    /// <summary>Obtém a reparação associada à linha selecionada, validando o índice da lista filtrada.</summary>
    private Reparacao? ReparacaoSelecionada()
    {
        if (_grelha.SelectedRows.Count == 0) return null;
        int indice = _grelha.SelectedRows[0].Index;
        if (indice < 0 || indice >= _reparacoes.Count) return null;
        return _reparacoes[indice];
    }

    /// <summary>Abre a criação de uma ordem e atualiza filtros e resultados após a gravação.</summary>
    private void NovaReparacao()
    {
        using var formulario = new FormularioReparacao(Contexto, null);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarListasFiltro();
            CarregarDados();
        }
    }

    /// <summary>Exige uma reparação selecionada antes de abrir o formulário de edição.</summary>
    private void EditarReparacao()
    {
        Reparacao? reparacao = ReparacaoSelecionada();
        if (reparacao is null)
        {
            Ui.Aviso("Selecione uma reparação na lista para a poder editar.", "Reparações");
            return;
        }

        using var formulario = new FormularioReparacao(Contexto, reparacao);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Abre o detalhe da reparação selecionada e volta a atualizar a lista ao fechar.</summary>
    private void VerDetalhe()
    {
        Reparacao? reparacao = ReparacaoSelecionada();
        if (reparacao is null)
        {
            Ui.Aviso("Selecione uma reparação na lista para ver as intervenções.", "Reparações");
            return;
        }

        using var detalhe = new DetalheReparacaoForm(Contexto, reparacao);
        detalhe.ShowDialog(this);
        CarregarDados();
    }

    /// <summary>Aplica o estado escolhido no diálogo e comunica o resultado da operação.</summary>
    private void AlterarEstado()
    {
        Reparacao? reparacao = ReparacaoSelecionada();
        if (reparacao is null)
        {
            Ui.Aviso("Selecione uma reparação na lista para alterar o estado.", "Reparações");
            return;
        }

        using var dialogo = new AlterarEstadoForm(reparacao);
        // Só persiste a alteração quando o diálogo foi confirmado e devolveu um estado.
        if (dialogo.ShowDialog(this) != DialogResult.OK || dialogo.EstadoSelecionado is null) return;

        ResultadoOperacao resultado = Contexto.Reparacoes.AlterarEstado(reparacao.IdReparacao, dialogo.EstadoSelecionado.Value);
        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Reparações");
            CarregarDados();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Reparações");
        }
    }

    /// <summary>Confirma a eliminação da ordem e das intervenções associadas antes de atualizar a lista.</summary>
    private void EliminarReparacao()
    {
        Reparacao? reparacao = ReparacaoSelecionada();
        if (reparacao is null)
        {
            Ui.Aviso("Selecione uma reparação na lista para a poder eliminar.", "Reparações");
            return;
        }

        // A confirmação explicita que as intervenções associadas também serão removidas.
        if (!Ui.Confirmar(
                $"Tem a certeza de que pretende eliminar a reparação {reparacao.Numero}?\n\n" +
                $"Cliente: {reparacao.NomeCliente}  ·  {reparacao.EquipamentoDescricao}\n" +
                "Todas as intervenções registadas nesta reparação serão também eliminadas.",
                "Eliminar reparação"))
        {
            return;
        }

        ResultadoOperacao resultado = Contexto.Reparacoes.Eliminar(reparacao.IdReparacao);
        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Reparações");
            CarregarDados();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Reparações");
        }
    }

    /// <summary>Exporta os resultados filtrados para o caminho escolhido e comunica falhas de escrita.</summary>
    private void ExportarCsv()
    {
        // Não abre o seletor de ficheiro quando os filtros não produziram resultados.
        if (_reparacoes.Count == 0)
        {
            Ui.Aviso("Não existem reparações para exportar com os filtros aplicados.", "Exportar CSV");
            return;
        }

        using (var dialogo = new SaveFileDialog
        {
            Filter = "Ficheiro CSV (*.csv)|*.csv|Todos os ficheiros (*.*)|*.*",
            FileName = $"reparacoes_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            Title = "Exportar reparações para CSV"
        })
        {
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Contexto.Relatorios.ExportarReparacoesCsv(dialogo.FileName, _reparacoes);
                Ui.Sucesso(
                    $"Foram exportadas {_reparacoes.Count} reparação(ões) para:\n{dialogo.FileName}\n\n" +
                    "O ficheiro pode ser aberto diretamente no Microsoft Excel.",
                    "Exportar CSV");
            }
            catch (Exception ex)
            {
                Ui.Erro("Não foi possível exportar os resultados para CSV.", ex, "Exportar CSV");
            }
        }
    }
}
