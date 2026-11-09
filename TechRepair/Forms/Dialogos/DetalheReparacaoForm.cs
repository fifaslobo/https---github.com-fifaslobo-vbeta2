using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>
/// Detalhe de uma reparacao: informacoes gerais, lista de intervencoes
/// e total calculado a partir das intervencoes registadas.
/// </summary>
public sealed class DetalheReparacaoForm : Form
{
    private readonly ContextoAplicacao _contexto;
    private readonly bool _somenteConsulta;
    private readonly string _titulo;
    private Reparacao? _reparacao;

    private readonly DataGridView _grelhaIntervencoes = ConstrutorUi.Grelha();
    private readonly Label _rotuloCabecalho = new();
    private readonly Label _rotuloDados = new();
    private readonly Label _rotuloTotal = new();
    private readonly Label _rotuloEstado = new();
    private readonly BotaoTema _btnNovaIntervencao = new();
    private readonly BotaoTema _btnEditarIntervencao = new();
    private readonly BotaoTema _btnEliminarIntervencao = new();
    private readonly BotaoTema _btnAlterarEstado = new();
    private readonly BotaoTema _btnEliminarReparacao = new();

    /// <summary>Abre o detalhe editável de uma reparação e carrega os dados persistidos.</summary>
    public DetalheReparacaoForm(ContextoAplicacao contexto, Reparacao reparacao)
    {
        _contexto = contexto;
        _reparacao = reparacao;
        _somenteConsulta = false;
        _titulo = $"Reparação {reparacao.Numero}";

        Text = _titulo;
        ClientSize = new Size(1040, 680);
        ConstruirInterface();
        CarregarDados();
    }

    /// <summary>Abre uma listagem de reparações apenas para consulta, sem ações de alteração.</summary>
    public DetalheReparacaoForm(ContextoAplicacao contexto, string titulo, List<Reparacao> reparacoes)
    {
        _contexto = contexto;
        _reparacao = null;
        _somenteConsulta = true;
        _titulo = titulo;

        Text = titulo;
        ClientSize = new Size(1040, 620);
        ConstruirInterface();
        CarregarDados(reparacoes);
    }

    /// <summary>Constrói o cabeçalho, a grelha e as ações disponíveis para cada modo da janela.</summary>
    private void ConstruirInterface()
    {
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Tema.Fundo;
        Font = Tema.Fonte(9f);

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Tema.Fundo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));

        // ---- Cabecalho ----
        var cartaoCabecalho = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(16, 10, 16, 8) };

        _rotuloCabecalho.AutoSize = false;
        _rotuloCabecalho.Dock = DockStyle.Top;
        _rotuloCabecalho.Height = 26;
        _rotuloCabecalho.Font = Tema.Fonte(13f, true);
        _rotuloCabecalho.ForeColor = Tema.AzulEscuro;
        _rotuloCabecalho.TextAlign = ContentAlignment.MiddleLeft;
        cartaoCabecalho.Controls.Add(_rotuloCabecalho);

        _rotuloDados.AutoSize = false;
        _rotuloDados.Dock = DockStyle.Fill;
        _rotuloDados.Font = Tema.Fonte(9f);
        _rotuloDados.ForeColor = Tema.Texto;
        _rotuloDados.BackColor = Color.Transparent;
        cartaoCabecalho.Controls.Add(_rotuloDados);

        _rotuloEstado.AutoSize = true;
        _rotuloEstado.Dock = DockStyle.Top;
        _rotuloEstado.Height = 24;
        _rotuloEstado.Font = Tema.Fonte(9.5f, true);
        _rotuloEstado.TextAlign = ContentAlignment.MiddleRight;
        cartaoCabecalho.Controls.Add(_rotuloEstado);

        raiz.Controls.Add(cartaoCabecalho, 0, 0);

        // ---- Titulo da tabela de intervencoes ----
        var rotuloIntervencoes = ConstrutorUi.Rotulo("Intervenções técnicas registadas", 10.5f, true, Tema.AzulEscuro);
        rotuloIntervencoes.Dock = DockStyle.Fill;
        rotuloIntervencoes.TextAlign = ContentAlignment.MiddleLeft;
        raiz.Controls.Add(rotuloIntervencoes, 0, 1);

        // ---- Grelha de intervencoes ----
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(0) };
        ConstrutorUi.Coluna(_grelhaIntervencoes, "data", "Data", 85, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaIntervencoes, "trabalho", "Trabalho realizado", 220);
        ConstrutorUi.Coluna(_grelhaIntervencoes, "pecas", "Peças utilizadas", 170);
        ConstrutorUi.Coluna(_grelhaIntervencoes, "horas", "Horas", 55, DataGridViewContentAlignment.MiddleRight);
        ConstrutorUi.Coluna(_grelhaIntervencoes, "custopecas", "Custo peças", 85, DataGridViewContentAlignment.MiddleRight);
        ConstrutorUi.Coluna(_grelhaIntervencoes, "customao", "Mão de obra", 85, DataGridViewContentAlignment.MiddleRight);
        ConstrutorUi.Coluna(_grelhaIntervencoes, "custo", "Custo total", 90, DataGridViewContentAlignment.MiddleRight);
        _grelhaIntervencoes.Dock = DockStyle.Fill;
        // O duplo clique numa linha válida abre a edição da intervenção selecionada.
        _grelhaIntervencoes.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditarIntervencao(); };
        cartao.Controls.Add(_grelhaIntervencoes);
        raiz.Controls.Add(cartao, 0, 2);

        // ---- Rodape com total e botoes ----
        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo, Padding = new Padding(20, 8, 20, 8) };

        _rotuloTotal.AutoSize = true;
        _rotuloTotal.Font = Tema.Fonte(12f, true);
        _rotuloTotal.ForeColor = Tema.AzulEscuro;
        _rotuloTotal.Dock = DockStyle.Left;
        _rotuloTotal.TextAlign = ContentAlignment.MiddleLeft;
        rodape.Controls.Add(_rotuloTotal);

        raiz.Controls.Add(rodape, 0, 3);

        // ---- Botoes ----
        var painelBotoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Tema.Branco,
            Padding = new Padding(20, 12, 20, 12)
        };

        BotaoTema btnFechar = BotaoTema.Secundario("Fechar", IconeTipo.Fechar);
        btnFechar.Size = new Size(110, 34);
        btnFechar.Margin = new Padding(8, 0, 0, 0);
        btnFechar.Click += (_, _) => Close();
        painelBotoes.Controls.Add(btnFechar);

        _btnEliminarReparacao.Text = "Eliminar reparação";
        _btnEliminarReparacao.Icone = IconeTipo.Eliminar;
        _btnEliminarReparacao.Size = new Size(165, 34);
        _btnEliminarReparacao.Margin = new Padding(8, 0, 0, 0);
        _btnEliminarReparacao.Click += (_, _) => EliminarReparacao();
        painelBotoes.Controls.Add(_btnEliminarReparacao);

        _btnAlterarEstado.Text = "Alterar estado";
        _btnAlterarEstado.Icone = IconeTipo.Atualizar;
        _btnAlterarEstado.Size = new Size(150, 34);
        _btnAlterarEstado.Margin = new Padding(8, 0, 0, 0);
        _btnAlterarEstado.Click += (_, _) => AlterarEstado();
        painelBotoes.Controls.Add(_btnAlterarEstado);

        _btnEliminarIntervencao.Text = "Eliminar intervenção";
        _btnEliminarIntervencao.Icone = IconeTipo.Eliminar;
        _btnEliminarIntervencao.Size = new Size(175, 34);
        _btnEliminarIntervencao.Margin = new Padding(8, 0, 0, 0);
        _btnEliminarIntervencao.Click += (_, _) => EliminarIntervencao();
        painelBotoes.Controls.Add(_btnEliminarIntervencao);

        _btnEditarIntervencao.Text = "Editar intervenção";
        _btnEditarIntervencao.Icone = IconeTipo.Editar;
        _btnEditarIntervencao.Size = new Size(160, 34);
        _btnEditarIntervencao.Margin = new Padding(8, 0, 0, 0);
        _btnEditarIntervencao.Click += (_, _) => EditarIntervencao();
        painelBotoes.Controls.Add(_btnEditarIntervencao);

        _btnNovaIntervencao.Text = "Nova intervenção";
        _btnNovaIntervencao.Icone = IconeTipo.Adicionar;
        _btnNovaIntervencao.Size = new Size(160, 34);
        _btnNovaIntervencao.Margin = new Padding(8, 0, 0, 0);
        _btnNovaIntervencao.Click += (_, _) => NovaIntervencao();
        painelBotoes.Controls.Add(_btnNovaIntervencao);

        raiz.Controls.Add(painelBotoes, 0, 4);

        Controls.Add(raiz);
    }

    /// <summary>Atualiza os dados do registo individual atualmente apresentado.</summary>
    private void CarregarDados() => CarregarDados(null);

    /// <summary>Carrega a listagem em modo de consulta ou os dados, intervenções e total da reparação em edição.</summary>
    private void CarregarDados(List<Reparacao>? lista)
    {
        // No modo de consulta a grelha passa a representar reparações e todas as ações de edição são ocultadas.
        if (_somenteConsulta)
        {
            _rotuloCabecalho.Text = _titulo;
            _rotuloDados.Text = $"{lista?.Count ?? 0} reparação(ões) apresentada(s)";
            _rotuloEstado.Text = string.Empty;
            _grelhaIntervencoes.Columns.Clear();
            ConstrutorUi.Coluna(_grelhaIntervencoes, "numero", "Nº", 70);
            ConstrutorUi.Coluna(_grelhaIntervencoes, "cliente", "Cliente", 160);
            ConstrutorUi.Coluna(_grelhaIntervencoes, "equipamento", "Equipamento", 190);
            ConstrutorUi.Coluna(_grelhaIntervencoes, "entrada", "Data de entrada", 100, DataGridViewContentAlignment.MiddleCenter);
            ConstrutorUi.Coluna(_grelhaIntervencoes, "estado", "Estado", 130);
            ConstrutorUi.Coluna(_grelhaIntervencoes, "total", "Total", 90, DataGridViewContentAlignment.MiddleRight);

            _grelhaIntervencoes.Rows.Clear();
            foreach (Reparacao reparacao in lista ?? new List<Reparacao>())
            {
                int indice = _grelhaIntervencoes.Rows.Add(
                    reparacao.Numero,
                    reparacao.NomeCliente,
                    reparacao.EquipamentoDescricao,
                    Formatacao.Data(reparacao.DataEntrada),
                    reparacao.EstadoTexto,
                    Formatacao.Dinheiro(reparacao.CustoTotal));
                _grelhaIntervencoes.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(reparacao.EstadoTexto);
            }

            decimal totalGeral = (lista ?? new List<Reparacao>()).Sum(r => r.CustoTotal);
            _rotuloTotal.Text = $"Valor total: {Formatacao.Dinheiro(totalGeral)}";

            _btnNovaIntervencao.Visible = false;
            _btnEditarIntervencao.Visible = false;
            _btnEliminarIntervencao.Visible = false;
            _btnAlterarEstado.Visible = false;
            _btnEliminarReparacao.Visible = false;
            return;
        }

        if (_reparacao is null) return;

        // Atualiza o objeto a partir da origem de dados e fecha a janela se o registo já tiver sido removido.
        Reparacao? atualizada = _contexto.Reparacoes.Obter(_reparacao.IdReparacao);
        if (atualizada is null)
        {
            Close();
            return;
        }
        _reparacao = atualizada;

        _rotuloCabecalho.Text = $"Reparação {_reparacao.Numero} — {_reparacao.EquipamentoDescricao}";
        _rotuloEstado.Text = _reparacao.EstadoTexto;
        _rotuloEstado.ForeColor = Tema.CorDoEstado(_reparacao.EstadoTexto);

        _rotuloDados.Text =
            $"Cliente: {_reparacao.NomeCliente}      |      Entrada: {Formatacao.Data(_reparacao.DataEntrada)}      |      " +
            $"Conclusão: {Formatacao.Data(_reparacao.DataConclusao)}      |      Técnico: {_reparacao.TecnicoTexto}\n" +
            $"Avaria comunicada: {_reparacao.DescricaoAvaria}\n" +
            $"Diagnóstico: {(_reparacao.Diagnostico ?? "-")}      |      Observações: {(_reparacao.Observacoes ?? "-")}";

        List<Intervencao> intervencoes = _contexto.Intervencoes.Listar(_reparacao.IdReparacao);
        _grelhaIntervencoes.Rows.Clear();
        foreach (Intervencao intervencao in intervencoes)
        {
            _grelhaIntervencoes.Rows.Add(
                Formatacao.Data(intervencao.DataIntervencao),
                intervencao.DescricaoTrabalho,
                intervencao.PecasUtilizadas ?? "-",
                Formatacao.Horas(intervencao.TempoTrabalhoHoras),
                Formatacao.Dinheiro(intervencao.CustoPecas),
                Formatacao.Dinheiro(intervencao.CustoMaoObra),
                Formatacao.Dinheiro(intervencao.CustoTotal));
        }

        decimal total = _contexto.Intervencoes.CalcularTotalReparacao(_reparacao.IdReparacao);
        _rotuloTotal.Text = $"Total da reparação: {Formatacao.Dinheiro(total)}   " +
                           $"({intervencoes.Count} intervenção(ões))";
    }

    /// <summary>Resolve a linha selecionada para a intervenção correspondente, validando o índice da grelha.</summary>
    private Intervencao? IntervencaoSelecionada()
    {
        if (_grelhaIntervencoes.SelectedRows.Count == 0) return null;
        if (_reparacao is null) return null;

        int indice = _grelhaIntervencoes.SelectedRows[0].Index;
        List<Intervencao> intervencoes = _contexto.Intervencoes.Listar(_reparacao.IdReparacao);
        if (indice < 0 || indice >= intervencoes.Count) return null;
        return intervencoes[indice];
    }

    /// <summary>Abre o formulário de criação e recarrega o detalhe após uma gravação bem-sucedida.</summary>
    private void NovaIntervencao()
    {
        if (_reparacao is null) return;

        using var formulario = new FormularioIntervencao(_contexto, _reparacao.IdReparacao, null);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Abre a intervenção selecionada para edição e atualiza o detalhe após a confirmação.</summary>
    private void EditarIntervencao()
    {
        if (_reparacao is null) return;

        Intervencao? intervencao = IntervencaoSelecionada();
        if (intervencao is null)
        {
            Ui.Aviso("Selecione uma intervenção na lista para a poder editar.", "Intervenções");
            return;
        }

        using var formulario = new FormularioIntervencao(_contexto, _reparacao.IdReparacao, intervencao);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            CarregarDados();
        }
    }

    /// <summary>Confirma a eliminação da intervenção e recarrega o total atualizado da reparação.</summary>
    private void EliminarIntervencao()
    {
        if (_reparacao is null) return;

        Intervencao? intervencao = IntervencaoSelecionada();
        if (intervencao is null)
        {
            Ui.Aviso("Selecione uma intervenção na lista para a poder eliminar.", "Intervenções");
            return;
        }

        if (!Ui.Confirmar(
                $"Tem a certeza de que pretende eliminar esta intervenção?\n\n" +
                $"Custo da intervenção: {Formatacao.Dinheiro(intervencao.CustoTotal)}\n" +
                "O total da reparação será recalculado de imediato.",
                "Eliminar intervenção"))
        {
            return;
        }

        ResultadoOperacao resultado = _contexto.Intervencoes.Eliminar(intervencao.IdIntervencao);
        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Intervenções");
            CarregarDados();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Intervenções");
        }
    }

    /// <summary>Solicita um novo estado e aplica-o apenas depois da confirmação do diálogo.</summary>
    private void AlterarEstado()
    {
        if (_reparacao is null) return;

        using var dialogo = new AlterarEstadoForm(_reparacao);
        if (dialogo.ShowDialog(this) != DialogResult.OK || dialogo.EstadoSelecionado is null) return;

        ResultadoOperacao resultado = _contexto.Reparacoes.AlterarEstado(_reparacao.IdReparacao, dialogo.EstadoSelecionado.Value);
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

    /// <summary>Confirma a eliminação da reparação e fecha a janela quando a operação é concluída.</summary>
    private void EliminarReparacao()
    {
        if (_reparacao is null) return;

        if (!Ui.Confirmar(
                $"Tem a certeza de que pretende eliminar a reparação {_reparacao.Numero}?\n\n" +
                "Todas as intervenções registadas nesta reparação serão também eliminadas.",
                "Eliminar reparação"))
        {
            return;
        }

        ResultadoOperacao resultado = _contexto.Reparacoes.Eliminar(_reparacao.IdReparacao);
        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Reparações");
            Close();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Reparações");
        }
    }
}
