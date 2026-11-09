using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>Consulta dos detalhes e do historico de reparacoes de um equipamento.</summary>
public sealed class HistoricoEquipamentoForm : Form
{
    private readonly ContextoAplicacao _contexto;
    private readonly Equipamento _equipamento;
    private readonly DataGridView _grelha = ConstrutorUi.Grelha();
    private readonly Label _rotuloDetalhes = new();
    private readonly Label _rotuloTotal = new();

    /// <summary>Inicializa a janela de consulta e apresenta os detalhes e o histórico do equipamento.</summary>
    public HistoricoEquipamentoForm(ContextoAplicacao contexto, Equipamento equipamento)
    {
        _contexto = contexto;
        _equipamento = equipamento;

        Text = "Equipamento - detalhes e histórico";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Tema.Fundo;
        Font = Tema.Fonte(9f);
        ClientSize = new Size(900, 540);

        ConstruirInterface();
        CarregarDados();
    }

    /// <summary>Constrói o painel de detalhes, a grelha do histórico e o rodapé da janela.</summary>
    private void ConstruirInterface()
    {
        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Tema.Fundo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 56f));

        // ---- Detalhes do equipamento ----
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(16, 12, 16, 10) };
        _rotuloDetalhes.Dock = DockStyle.Fill;
        _rotuloDetalhes.Font = Tema.Fonte(9.5f);
        _rotuloDetalhes.ForeColor = Tema.Texto;
        _rotuloDetalhes.BackColor = Color.Transparent;
        cartao.Controls.Add(_rotuloDetalhes);
        raiz.Controls.Add(cartao, 0, 0);

        // ---- Titulo da tabela ----
        var rotuloHistorico = ConstrutorUi.Rotulo("Histórico de reparações", 10.5f, true, Tema.AzulEscuro);
        rotuloHistorico.Dock = DockStyle.Fill;
        rotuloHistorico.TextAlign = ContentAlignment.MiddleLeft;
        raiz.Controls.Add(rotuloHistorico, 0, 1);

        // ---- Grelha ----
        var cartaoGrelha = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(0) };
        ConstrutorUi.Coluna(_grelha, "numero", "Nº", 65);
        ConstrutorUi.Coluna(_grelha, "entrada", "Data de entrada", 100, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "conclusao", "Data de conclusão", 100, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelha, "estado", "Estado", 130);
        ConstrutorUi.Coluna(_grelha, "tecnico", "Técnico", 130);
        ConstrutorUi.Coluna(_grelha, "avaria", "Avaria comunicada", 200);
        ConstrutorUi.Coluna(_grelha, "total", "Total", 85, DataGridViewContentAlignment.MiddleRight);
        _grelha.Dock = DockStyle.Fill;
        cartaoGrelha.Controls.Add(_grelha);
        raiz.Controls.Add(cartaoGrelha, 0, 2);

        // ---- Rodape ----
        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Branco, Padding = new Padding(20, 10, 20, 10) };
        // O evento de fecho termina a consulta do histórico sem alterar o equipamento.
        var botaoFechar = BotaoTema.Secundario("Fechar", IconeTipo.Fechar);
        botaoFechar.Size = new Size(120, 34);
        botaoFechar.Dock = DockStyle.Right;
        botaoFechar.Click += (_, _) => Close();
        rodape.Controls.Add(botaoFechar);

        _rotuloTotal.AutoSize = true;
        _rotuloTotal.Font = Tema.Fonte(9.5f, true);
        _rotuloTotal.ForeColor = Tema.AzulEscuro;
        _rotuloTotal.Dock = DockStyle.Fill;
        _rotuloTotal.TextAlign = ContentAlignment.MiddleLeft;
        rodape.Controls.Add(_rotuloTotal);

        raiz.Controls.Add(rodape, 0, 3);

        Controls.Add(raiz);
    }

    /// <summary>Atualiza os dados do equipamento e apresenta as reparações e o respetivo valor acumulado.</summary>
    private void CarregarDados()
    {
        Equipamento? equipamento = _contexto.Equipamentos.Obter(_equipamento.IdEquipamento) ?? _equipamento;

        _rotuloDetalhes.Text =
            $"Tipo: {equipamento.TipoEquipamento}      Marca: {equipamento.Marca}      Modelo: {equipamento.Modelo ?? "-"}\n" +
            $"Nº de série: {equipamento.NumeroSerie ?? "-"}      Cliente: {equipamento.NomeCliente}      " +
            $"Data de registo: {Formatacao.Data(equipamento.DataRegisto)}\n" +
            $"Descrição: {equipamento.Descricao ?? "-"}";

        List<Reparacao> reparacoes = _contexto.Equipamentos.Historico(equipamento.IdEquipamento);

        _grelha.Rows.Clear();
        foreach (Reparacao reparacao in reparacoes)
        {
            int indice = _grelha.Rows.Add(
                reparacao.Numero,
                Formatacao.Data(reparacao.DataEntrada),
                Formatacao.Data(reparacao.DataConclusao),
                reparacao.EstadoTexto,
                reparacao.TecnicoTexto,
                reparacao.DescricaoAvaria,
                Formatacao.Dinheiro(reparacao.CustoTotal));
            _grelha.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(reparacao.EstadoTexto);
        }

        _rotuloTotal.Text = $"{reparacoes.Count} reparação(ões)  ·  Valor total: " +
                           Formatacao.Dinheiro(reparacoes.Sum(r => r.CustoTotal));
    }
}
