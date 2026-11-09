using TechRepair.Controls;
using TechRepair.Forms.Dialogos;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Forms.Paginas;

/// <summary>Modulo de consultas e relatorios com filtros combinaveis e exportacao CSV.</summary>
public sealed class PaginaRelatorios : PaginaBase
{
    private readonly DataGridView _grelha = ConstrutorUi.Grelha();
    private readonly BarraPesquisa _pesquisa = new();
    private readonly ComboBox _cmbEstado = ConstrutorUi.CampoSelecao(190);
    private readonly ComboBox _cmbTecnico = ConstrutorUi.CampoSelecao(180);
    private readonly ComboBox _cmbCliente = ConstrutorUi.CampoSelecao(180);
    private readonly DateTimePicker _dtpDe = ConstrutorUi.CampoData(permiteHora: false, largura: 120);
    private readonly DateTimePicker _dtpAte = ConstrutorUi.CampoData(permiteHora: false, largura: 120);
    private readonly Label _rotuloContagem = new();
    private readonly Label _rotuloTotal = new();

    private readonly DataGridView _grelhaEstados = ConstrutorUi.Grelha();
    private readonly DataGridView _grelhaTecnicos = ConstrutorUi.Grelha();
    private readonly DataGridView _grelhaClientes = ConstrutorUi.Grelha();
    private readonly Label _rotuloResumo = new();

    private List<Reparacao> _resultados = new();

    /// <summary>Constrói as separadores de consulta e resumo e configura as grelhas de resultados.</summary>
    public PaginaRelatorios()
    {
        Dock = DockStyle.Fill;
        BackColor = Tema.Fundo;

        var separador = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = Tema.Fonte(9.5f),
            Padding = new Point(16, 6)
        };

        separador.TabPages.Add(construirAbaConsultas());
        separador.TabPages.Add(construirAbaResumo());

        Controls.Add(separador);

        ConstrutorUi.Coluna(_grelhaEstados, "estado", "Estado", 150);
        ConstrutorUi.Coluna(_grelhaEstados, "quantidade", "Nº", 50, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaEstados, "valor", "Valor total", 95, DataGridViewContentAlignment.MiddleRight);

        ConstrutorUi.Coluna(_grelhaTecnicos, "tecnico", "Técnico", 140);
        ConstrutorUi.Coluna(_grelhaTecnicos, "reparacoes", "Repar.", 55, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaTecnicos, "valor", "Valor total", 95, DataGridViewContentAlignment.MiddleRight);

        ConstrutorUi.Coluna(_grelhaClientes, "cliente", "Cliente", 130);
        ConstrutorUi.Coluna(_grelhaClientes, "equipamentos", "Equip.", 50, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaClientes, "reparacoes", "Repar.", 50, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaClientes, "valor", "Valor total", 95, DataGridViewContentAlignment.MiddleRight);
    }

    public override string Titulo => "Consultas e relatórios";
    public override string Subtitulo => "Filtros combináveis, resumos por estado, técnico e cliente";

    /// <summary>Atualiza as opções de filtro, a consulta corrente e os resumos agregados.</summary>
    public override void Recarregar()
    {
        CarregarListasFiltro();
        ExecutarConsulta();
        CarregarResumo();
    }

    // ------------------------------------------------------------------
    // Aba de consultas
    // ------------------------------------------------------------------

    /// <summary>Constrói a separador de pesquisa filtrada, resultados e ações de exportação.</summary>
    private TabPage construirAbaConsultas()
    {
        var aba = new TabPage("Consultas de reparações")
        {
            BackColor = Tema.Fundo,
            Padding = new Padding(12)
        };

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Tema.Fundo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));

        // ---- Filtros ----
        var painelFiltros = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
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
        _cmbEstado.SelectedIndexChanged += (_, _) => ExecutarConsulta();

        _cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;

        // Os eventos dos controlos de filtro executam novamente a consulta com os critérios atuais.
        _dtpDe.ShowCheckBox = true;
        _dtpDe.Checked = false;
        _dtpDe.ValueChanged += (_, _) => ExecutarConsulta();

        _dtpAte.ShowCheckBox = true;
        _dtpAte.Checked = false;
        _dtpAte.ValueChanged += (_, _) => ExecutarConsulta();

        painelFiltros.Controls.Add(_pesquisa);
        painelFiltros.Controls.Add(CaixaFiltro("Estado", _cmbEstado));
        painelFiltros.Controls.Add(CaixaFiltro("Técnico", _cmbTecnico));
        painelFiltros.Controls.Add(CaixaFiltro("Cliente", _cmbCliente));
        painelFiltros.Controls.Add(CaixaData("Data de", _dtpDe));
        painelFiltros.Controls.Add(CaixaData("Data até", _dtpAte));

        raiz.Controls.Add(painelFiltros, 0, 0);

        // ---- Resultados ----
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(0) };
        ConstrutorUi.Coluna(_grelha, "numero", "Nº", 65);
        ConstrutorUi.Coluna(_grelha, "cliente", "Cliente", 150);
        ConstrutorUi.Coluna(_grelha, "equipamento", "Equipamento", 180);
        ConstrutorUi.Coluna(_grelha, "entrada", "Data de entrada", 100, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "conclusao", "Data de conclusão", 100, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "tecnico", "Técnico", 130);
        ConstrutorUi.Coluna(_grelha, "estado", "Estado", 130);
        ConstrutorUi.Coluna(_grelha, "intervencoes", "Interv.", 55, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "total", "Valor total", 90, DataGridViewContentAlignment.MiddleRight);
        _grelha.Dock = DockStyle.Fill;
        // O duplo clique abre o detalhe apenas para uma linha com índice válido nos resultados atuais.
        _grelha.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            int indice = _grelha.SelectedRows[0].Index;
            if (indice < 0 || indice >= _resultados.Count) return;
            using var detalhe = new DetalheReparacaoForm(Contexto, _resultados[indice]);
            detalhe.ShowDialog(this);
        };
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

        // ---- Botoes ----
        var painelBotoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Tema.Fundo,
            Padding = new Padding(0, 8, 0, 0)
        };

        BotaoTema btnExportar = BotaoTema.Primario("Exportar CSV", IconeTipo.Exportar);
        btnExportar.Size = new Size(140, 34);
        btnExportar.Margin = new Padding(8, 0, 0, 0);
        btnExportar.Click += (_, _) => ExportarCsv();
        painelBotoes.Controls.Add(btnExportar);

        BotaoTema btnLimpar = BotaoTema.Secundario("Limpar filtros", IconeTipo.Atualizar);
        btnLimpar.Size = new Size(140, 34);
        btnLimpar.Margin = new Padding(8, 0, 0, 0);
        btnLimpar.Click += (_, _) => LimparFiltros();
        painelBotoes.Controls.Add(btnLimpar);

        _rotuloTotal.AutoSize = true;
        _rotuloTotal.Font = Tema.Fonte(10f, true);
        _rotuloTotal.ForeColor = Tema.AzulEscuro;
        _rotuloTotal.Dock = DockStyle.Fill;
        _rotuloTotal.TextAlign = ContentAlignment.MiddleLeft;
        painelBotoes.Controls.Add(_rotuloTotal);

        raiz.Controls.Add(painelBotoes, 0, 3);

        aba.Controls.Add(raiz);
        return aba;
    }

    // ------------------------------------------------------------------
    // Aba de resumo
    // ------------------------------------------------------------------

    /// <summary>Constrói as tabelas agregadas por estado, técnico e cliente.</summary>
    private TabPage construirAbaResumo()
    {
        var aba = new TabPage("Resumos e totais")
        {
            BackColor = Tema.Fundo,
            Padding = new Padding(12)
        };

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Tema.Fundo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        var painel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Tema.Fundo
        };
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
        painel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        painel.Controls.Add(CartaoTabela("Reparações por estado", _grelhaEstados), 0, 0);
        painel.Controls.Add(CartaoTabela("Valores por técnico", _grelhaTecnicos), 1, 0);
        painel.Controls.Add(CartaoTabela("Valores por cliente", _grelhaClientes), 2, 0);

        raiz.Controls.Add(painel, 0, 0);

        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo };
        _rotuloResumo.AutoSize = true;
        _rotuloResumo.Font = Tema.Fonte(9.5f, true);
        _rotuloResumo.ForeColor = Tema.AzulEscuro;
        _rotuloResumo.Dock = DockStyle.Fill;
        _rotuloResumo.TextAlign = ContentAlignment.MiddleLeft;
        rodape.Controls.Add(_rotuloResumo);
        raiz.Controls.Add(rodape, 0, 1);

        aba.Controls.Add(raiz);
        return aba;
    }

    /// <summary>Envolve uma grelha num cartão identificado pelo respetivo título.</summary>
    private static Control CartaoTabela(string titulo, DataGridView grelha)
    {
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(12, 10, 12, 10), Margin = new Padding(4) };

        var rotulo = ConstrutorUi.Rotulo(titulo, 10.5f, true, Tema.AzulEscuro);
        rotulo.Dock = DockStyle.Top;
        rotulo.Height = 24;
        cartao.Controls.Add(rotulo);

        grelha.Dock = DockStyle.Fill;
        cartao.Controls.Add(grelha);
        return cartao;
    }

    // ------------------------------------------------------------------
    // Dados
    // ------------------------------------------------------------------

    /// <summary>Agrupa visualmente um controlo de filtro com o respetivo rótulo.</summary>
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

    /// <summary>Agrupa visualmente um seletor de data com o respetivo rótulo.</summary>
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

    /// <summary>Atualiza as opções de técnicos e clientes preservando as seleções ainda disponíveis.</summary>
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

    /// <summary>Converte os filtros selecionados em critérios, consulta e apresenta os resultados e o seu total.</summary>
    private void ExecutarConsulta()
    {
        // Critérios não selecionados são representados por nulo para manter a consulta sem essa restrição.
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

        _resultados = Contexto.Relatorios.Pesquisar(filtro);

        _grelha.Rows.Clear();
        foreach (Reparacao reparacao in _resultados)
        {
            int indice = _grelha.Rows.Add(
                reparacao.Numero,
                reparacao.NomeCliente,
                reparacao.EquipamentoDescricao,
                Formatacao.Data(reparacao.DataEntrada),
                Formatacao.Data(reparacao.DataConclusao),
                reparacao.TecnicoTexto,
                reparacao.EstadoTexto,
                reparacao.TotalIntervencoes,
                Formatacao.Dinheiro(reparacao.CustoTotal));
            _grelha.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(reparacao.EstadoTexto);
        }

        _rotuloContagem.Text = _resultados.Count == 1
            ? "1 reparação encontrada"
            : $"{_resultados.Count} reparações encontradas";
        _rotuloTotal.Text = $"Valor total do filtro: {Formatacao.Dinheiro(_resultados.Sum(r => r.CustoTotal))}";
    }

    /// <summary>Carrega as agregações por estado, técnico e cliente e apresenta o valor global.</summary>
    private void CarregarResumo()
    {
        List<ContagemPorEstado> estados = Contexto.Relatorios.ContagemPorEstado();
        _grelhaEstados.Rows.Clear();
        foreach (ContagemPorEstado estado in estados)
        {
            int indice = _grelhaEstados.Rows.Add(
                estado.EstadoTexto,
                estado.Quantidade,
                Formatacao.Dinheiro(estado.ValorTotal));
            _grelhaEstados.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(estado.EstadoTexto);
        }

        _grelhaTecnicos.Rows.Clear();
        foreach ((int idTecnico, string nome, int reparacoes, decimal valor) in Contexto.Relatorios.ValorPorTecnico())
        {
            _grelhaTecnicos.Rows.Add(nome, reparacoes, Formatacao.Dinheiro(valor));
        }

        _grelhaClientes.Rows.Clear();
        foreach ((int idCliente, string nome, int equipamentos, int reparacoes, decimal valor) in Contexto.Relatorios.ValorPorCliente())
        {
            _grelhaClientes.Rows.Add(nome, equipamentos, reparacoes, Formatacao.Dinheiro(valor));
        }

        decimal total = Contexto.Relatorios.ValorTotal(null, null);
        _rotuloResumo.Text = $"Valor total de todas as reparações: {Formatacao.Dinheiro(total)}";
    }

    /// <summary>Repõe os critérios para os valores genéricos e executa novamente a consulta sem restrições.</summary>
    private void LimparFiltros()
    {
        _pesquisa.Campo.Text = string.Empty;
        _cmbEstado.SelectedIndex = 0;
        _dtpDe.Checked = false;
        _dtpAte.Checked = false;
        CarregarListasFiltro();
        ExecutarConsulta();
    }

    /// <summary>Exporta os resultados da consulta atual e apresenta uma mensagem em caso de falha.</summary>
    private void ExportarCsv()
    {
        // Evita criar um ficheiro vazio quando não existem resultados para exportar.
        if (_resultados.Count == 0)
        {
            Ui.Aviso("Não existem reparações para exportar com os filtros aplicados.", "Exportar CSV");
            return;
        }

        using (var dialogo = new SaveFileDialog
        {
            Filter = "Ficheiro CSV (*.csv)|*.csv|Todos os ficheiros (*.*)|*.*",
            FileName = $"relatorio_reparacoes_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            Title = "Exportar resultados para CSV"
        })
        {
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Contexto.Relatorios.ExportarReparacoesCsv(dialogo.FileName, _resultados);
                Ui.Sucesso(
                    $"Foram exportadas {_resultados.Count} reparação(ões) para:\n{dialogo.FileName}\n\n" +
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
