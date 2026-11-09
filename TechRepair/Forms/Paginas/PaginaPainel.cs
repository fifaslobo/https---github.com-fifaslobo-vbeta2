using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Paginas;

/// <summary>
/// Painel inicial: indicadores calculados a partir da base de dados,
/// tabela das reparacoes mais recentes e resumo por estado.
/// </summary>
public sealed class PaginaPainel : PaginaBase
{
    private readonly FlowLayoutPanel _painelIndicadores = new();
    private readonly DataGridView _grelhaRecentes = ConstrutorUi.Grelha();
    private readonly DataGridView _grelhaEstados = ConstrutorUi.Grelha();
    private readonly Label _rotuloAtualizacao = new();
    private readonly CartaoIndicador[] _cartoes = new CartaoIndicador[7];

    /// <summary>Constrói os indicadores, as tabelas de resumo e o acesso aos dados de demonstração.</summary>
    public PaginaPainel()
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
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 124f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        // ---- Indicadores ----
        _painelIndicadores.Dock = DockStyle.Fill;
        _painelIndicadores.FlowDirection = FlowDirection.LeftToRight;
        _painelIndicadores.WrapContents = true;
        _painelIndicadores.AutoScroll = true;
        _painelIndicadores.BackColor = Tema.Fundo;
        _painelIndicadores.Padding = new Padding(0, 0, 0, 6);

        string[] titulos =
        {
            "Clientes", "Equipamentos", "Técnicos ativos", "Reparações em curso",
            "A aguardar peças", "Reparações concluídas", "Valor total registado"
        };
        Color[] cores =
        {
            Tema.Azul, Tema.AzulClaro, Tema.Roxo, Tema.Ambar,
            Tema.Roxo, Tema.Verde, Tema.AzulEscuro
        };

        for (int i = 0; i < _cartoes.Length; i++)
        {
            var cartao = new CartaoIndicador
            {
                Titulo = titulos[i],
                CorDestaque = cores[i],
                Size = new Size(178, 112),
                Margin = new Padding(0, 0, 12, 0)
            };
            _cartoes[i] = cartao;
            _painelIndicadores.Controls.Add(cartao);
        }
        raiz.Controls.Add(_painelIndicadores, 0, 0);

        // ---- Tabelas ----
        var painelTabelas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Tema.Fundo
        };
        painelTabelas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));
        painelTabelas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
        painelTabelas.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        ConstrutorUi.Coluna(_grelhaRecentes, "numero", "Nº", 55);
        ConstrutorUi.Coluna(_grelhaRecentes, "cliente", "Cliente", 130);
        ConstrutorUi.Coluna(_grelhaRecentes, "equipamento", "Equipamento", 150);
        ConstrutorUi.Coluna(_grelhaRecentes, "entrada", "Entrada", 70, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaRecentes, "estado", "Estado", 110);
        ConstrutorUi.Coluna(_grelhaRecentes, "total", "Total", 75, DataGridViewContentAlignment.MiddleRight);
        _grelhaRecentes.RowTemplate.Height = 29;
        ConstrutorUi.Coluna(_grelhaEstados, "estado", "Estado", 150);
        ConstrutorUi.Coluna(_grelhaEstados, "quantidade", "Nº", 50, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaEstados, "valor", "Valor", 90, DataGridViewContentAlignment.MiddleRight);
        _grelhaEstados.RowTemplate.Height = 29;

        painelTabelas.Controls.Add(CriarCartaoTabela("Reparações mais recentes", _grelhaRecentes), 0, 0);
        painelTabelas.Controls.Add(CriarCartaoTabela("Reparações por estado", _grelhaEstados), 1, 0);

        raiz.Controls.Add(painelTabelas, 0, 1);

        // ---- Rodape ----
        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo };
        _rotuloAtualizacao.AutoSize = true;
        _rotuloAtualizacao.Font = Tema.Fonte(8.5f);
        _rotuloAtualizacao.ForeColor = Tema.TextoSuave;
        _rotuloAtualizacao.BackColor = Color.Transparent;
        _rotuloAtualizacao.Dock = DockStyle.Left;
        rodape.Controls.Add(_rotuloAtualizacao);

        var botaoDemo = BotaoTema.Secundario("Inserir dados de demonstração", IconeTipo.Adicionar);
        botaoDemo.Dock = DockStyle.Right;
        botaoDemo.Size = new Size(220, 30);
        botaoDemo.Click += (_, _) => InserirDadosDemonstracao();
        rodape.Controls.Add(botaoDemo);

        raiz.Controls.Add(rodape, 0, 2);

        Controls.Add(raiz);
    }

    public override string Titulo => "Painel inicial";
    public override string Subtitulo => "Visão geral da atividade da assistência técnica";

    /// <summary>Atualiza indicadores, reparações recentes, contagens por estado e a data da atualização.</summary>
    public override void Recarregar()
    {
        IndicadoresPainel indicadores = Contexto.Dashboard.ObterIndicadores();

        _cartoes[0].Valor = indicadores.TotalClientes.ToString();
        _cartoes[0].Descricao = $"{indicadores.TotalClientes} cliente(s) registado(s)";

        _cartoes[1].Valor = indicadores.TotalEquipamentos.ToString();
        _cartoes[1].Descricao = $"{indicadores.TotalEquipamentos} equipamento(s) registado(s)";

        _cartoes[2].Valor = indicadores.TecnicosAtivos.ToString();
        _cartoes[2].Descricao = $"de {indicadores.TotalTecnicos} técnicos registados";

        _cartoes[3].Valor = indicadores.ReparacoesEmCurso.ToString();
        _cartoes[3].Descricao = "a aguardar diagnóstico ou em reparação";

        _cartoes[4].Valor = indicadores.ReparacoesAguardarPecas.ToString();
        _cartoes[4].Descricao = "reparações com peças pendentes";

        _cartoes[5].Valor = (indicadores.ReparacoesConcluidas + indicadores.ReparacoesEntregues).ToString();
        _cartoes[5].Descricao = $"{indicadores.ReparacoesConcluidas} concluídas · {indicadores.ReparacoesEntregues} entregues";

        _cartoes[6].Valor = Formatacao.Dinheiro(indicadores.ValorTotalReparacoes);
        _cartoes[6].Descricao = $"{indicadores.TotalReparacoes} reparação(ões) registada(s)";

        // ---- Reparações mais recentes ----
        List<Reparacao> recentes = Contexto.Dashboard.ObterReparacoesRecentes(8);
        _grelhaRecentes.Rows.Clear();
        foreach (Reparacao reparacao in recentes)
        {
            int indice = _grelhaRecentes.Rows.Add(
                reparacao.Numero,
                reparacao.NomeCliente,
                reparacao.EquipamentoDescricao,
                Formatacao.Data(reparacao.DataEntrada),
                reparacao.EstadoTexto,
                Formatacao.Dinheiro(reparacao.CustoTotal));
            _grelhaRecentes.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(reparacao.EstadoTexto);
            _grelhaRecentes.Rows[indice].Cells["estado"].Style.Font = Tema.Fonte(9f, true);
        }

        // ---- Contagem por estado ----
        List<ContagemPorEstado> contagens = Contexto.Relatorios.ContagemPorEstado();
        _grelhaEstados.Rows.Clear();
        foreach (ContagemPorEstado contagem in contagens)
        {
            int indice = _grelhaEstados.Rows.Add(
                contagem.EstadoTexto,
                contagem.Quantidade,
                Formatacao.Dinheiro(contagem.ValorTotal));
            _grelhaEstados.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(contagem.EstadoTexto);
            _grelhaEstados.Rows[indice].Cells["estado"].Style.Font = Tema.Fonte(9f, true);
        }

        _rotuloAtualizacao.Text =
            $"Dados atualizados em {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", Formatacao.Cultura)}  ·  " +
            $"Base de dados: {Path.GetFileName(Contexto.BaseDados.DatabasePath)}";
    }

    /// <summary>Insere os dados de demonstração e atualiza todas as páginas quando a operação tem sucesso.</summary>
    private void InserirDadosDemonstracao()
    {
        ResultadoOperacao resultado = Contexto.DadosDemonstracao.Inserir();
        if (resultado.Sucesso)
        {
            Ui.Sucesso(resultado.Mensagem, "Dados de demonstração");
            (ParentForm as MainForm)?.AtualizarTodasAsPaginas();
        }
        else
        {
            Ui.Aviso(resultado.Mensagem, "Dados de demonstração");
        }
    }

    /// <summary>Envolve uma grelha num cartão com título para as secções do painel.</summary>
    private static Control CriarCartaoTabela(string titulo, DataGridView grelha)
    {
        var cartao = new Cartao
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 10, 12, 12),
            Margin = new Padding(4)
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.White,
            Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        Label rotulo = ConstrutorUi.Rotulo(titulo, 10.5f, true, Tema.AzulEscuro);
        rotulo.Dock = DockStyle.Fill;
        rotulo.TextAlign = ContentAlignment.MiddleLeft;
        grelha.Dock = DockStyle.Fill;
        layout.Controls.Add(rotulo, 0, 0);
        layout.Controls.Add(grelha, 0, 1);
        cartao.Controls.Add(layout);
        return cartao;
    }
}
