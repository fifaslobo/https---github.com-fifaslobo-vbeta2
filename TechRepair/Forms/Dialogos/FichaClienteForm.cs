using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>Ficha completa de um cliente: dados, equipamentos e reparacoes.</summary>
public sealed class FichaClienteForm : Form
{
    private readonly ContextoAplicacao _contexto;
    private readonly int _idCliente;
    private readonly DataGridView _grelhaEquipamentos = ConstrutorUi.Grelha();
    private readonly DataGridView _grelhaReparacoes = ConstrutorUi.Grelha();
    private readonly Label _rotuloNome = ConstrutorUi.Rotulo(string.Empty, 13f, true, Tema.AzulEscuro);
    private readonly Label _rotuloResumo = new();

    /// <summary>Inicializa a ficha e carrega os dados do cliente, equipamentos e reparações associados.</summary>
    public FichaClienteForm(ContextoAplicacao contexto, int idCliente)
    {
        _contexto = contexto;
        _idCliente = idCliente;

        Text = "Ficha do cliente";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Tema.Fundo;
        Font = Tema.Fonte(9f);
        ClientSize = new Size(940, 620);

        ConstruirInterface();
        CarregarDados();
    }

    /// <summary>Constrói o cabeçalho, as separadores de dados e o botão de fecho da ficha.</summary>
    private void ConstruirInterface()
    {
        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Tema.Fundo
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 56f));

        // ---- Cabecalho com os dados do cliente ----
        var cabecalho = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Branco,
            Padding = new Padding(22, 14, 22, 10)
        };
        var cartaoCabecalho = new Cartao
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Branco,
            Padding = new Padding(16, 12, 16, 10)
        };

        _rotuloNome.AutoSize = false;
        _rotuloNome.Dock = DockStyle.Top;
        _rotuloNome.Height = 24;
        _rotuloNome.TextAlign = ContentAlignment.MiddleLeft;
        cartaoCabecalho.Controls.Add(_rotuloNome);

        _rotuloResumo.AutoSize = false;
        _rotuloResumo.Dock = DockStyle.Fill;
        _rotuloResumo.Height = 22;
        _rotuloResumo.Font = Tema.Fonte(9f);
        _rotuloResumo.ForeColor = Tema.TextoSuave;
        _rotuloResumo.BackColor = Color.Transparent;
        _rotuloResumo.TextAlign = ContentAlignment.MiddleLeft;
        cartaoCabecalho.Controls.Add(_rotuloResumo);

        cabecalho.Controls.Add(cartaoCabecalho);
        raiz.Controls.Add(cabecalho, 0, 0);

        // ---- Separador com equipamentos e reparacoes ----
        var separador = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = Tema.Fonte(9.5f),
            Padding = new Point(16, 6)
        };

        ConstrutorUi.Coluna(_grelhaEquipamentos, "tipo", "Tipo", 130);
        ConstrutorUi.Coluna(_grelhaEquipamentos, "marca", "Marca", 110);
        ConstrutorUi.Coluna(_grelhaEquipamentos, "modelo", "Modelo", 130);
        ConstrutorUi.Coluna(_grelhaEquipamentos, "serie", "Nº de série", 120);
        ConstrutorUi.Coluna(_grelhaEquipamentos, "descricao", "Descrição", 200);
        ConstrutorUi.Coluna(_grelhaEquipamentos, "reparacoes", "Repar.", 60, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaEquipamentos, "data", "Data de registo", 100, DataGridViewContentAlignment.MiddleCenter);
        _grelhaEquipamentos.Dock = DockStyle.Fill;

        ConstrutorUi.Coluna(_grelhaReparacoes, "numero", "Nº", 65);
        ConstrutorUi.Coluna(_grelhaReparacoes, "equipamento", "Equipamento", 170);
        ConstrutorUi.Coluna(_grelhaReparacoes, "entrada", "Data de entrada", 100, DataGridViewContentAlignment.MiddleCenter);
        ConstrutorUi.Coluna(_grelhaReparacoes, "estado", "Estado", 130);
        ConstrutorUi.Coluna(_grelhaReparacoes, "tecnico", "Técnico", 130);
        ConstrutorUi.Coluna(_grelhaReparacoes, "total", "Total", 85, DataGridViewContentAlignment.MiddleRight);
        _grelhaReparacoes.Dock = DockStyle.Fill;

        var abaEquipamentos = new TabPage("Equipamentos do cliente");
        abaEquipamentos.BackColor = Tema.Branco;
        abaEquipamentos.Padding = new Padding(8);
        abaEquipamentos.Controls.Add(_grelhaEquipamentos);

        var abaReparacoes = new TabPage("Reparações dos equipamentos");
        abaReparacoes.BackColor = Tema.Branco;
        abaReparacoes.Padding = new Padding(8);
        abaReparacoes.Controls.Add(_grelhaReparacoes);

        separador.TabPages.Add(abaEquipamentos);
        separador.TabPages.Add(abaReparacoes);
        raiz.Controls.Add(separador, 0, 1);

        // ---- Rodape ----
        var rodape = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Branco,
            Padding = new Padding(20, 10, 20, 10)
        };
        // O evento de fecho termina a consulta sem alterar os dados do cliente.
        var botaoFechar = BotaoTema.Secundario("Fechar", IconeTipo.Fechar);
        botaoFechar.Size = new Size(120, 34);
        botaoFechar.Dock = DockStyle.Right;
        botaoFechar.Click += (_, _) => Close();
        rodape.Controls.Add(botaoFechar);
        raiz.Controls.Add(rodape, 0, 2);

        Controls.Add(raiz);
    }

    /// <summary>Obtém a ficha completa e atualiza o resumo e as grelhas de equipamentos e reparações.</summary>
    private void CarregarDados()
    {
        ClienteDetalhe ficha = _contexto.Clientes.ObterFicha(_idCliente);
        Cliente cliente = ficha.Cliente;

        _rotuloNome.Text = cliente.Nome;
        _rotuloResumo.Text =
            $"{ClienteTexto(cliente)}      |      {ficha.Equipamentos.Count} equipamento(s)      |      " +
            $"{ficha.Reparacoes.Count} reparação(ões)      |      Valor total: {Formatacao.Dinheiro(ficha.ValorTotalReparacoes)}";

        _grelhaEquipamentos.Rows.Clear();
        foreach (Equipamento equipamento in ficha.Equipamentos)
        {
            _grelhaEquipamentos.Rows.Add(
                equipamento.TipoEquipamento,
                equipamento.Marca,
                equipamento.Modelo ?? "-",
                equipamento.NumeroSerie ?? "-",
                equipamento.Descricao ?? "-",
                equipamento.TotalReparacoes,
                Formatacao.Data(equipamento.DataRegisto));
        }

        _grelhaReparacoes.Rows.Clear();
        foreach (Reparacao reparacao in ficha.Reparacoes)
        {
            int indice = _grelhaReparacoes.Rows.Add(
                reparacao.Numero,
                reparacao.EquipamentoDescricao,
                Formatacao.Data(reparacao.DataEntrada),
                reparacao.EstadoTexto,
                reparacao.TecnicoTexto,
                Formatacao.Dinheiro(reparacao.CustoTotal));
            _grelhaReparacoes.Rows[indice].Cells["estado"].Style.ForeColor = Tema.CorDoEstado(reparacao.EstadoTexto);
        }
    }

    /// <summary>Formata os contactos disponíveis do cliente, omitindo os campos sem valor.</summary>
    private static string ClienteTexto(Cliente cliente)
    {
        var partes = new List<string>();
        if (!string.IsNullOrWhiteSpace(cliente.Nif)) partes.Add($"NIF: {cliente.Nif}");
        if (!string.IsNullOrWhiteSpace(cliente.Telefone)) partes.Add($"Tel.: {cliente.Telefone}");
        if (!string.IsNullOrWhiteSpace(cliente.Email)) partes.Add(cliente.Email!);
        if (!string.IsNullOrWhiteSpace(cliente.Morada)) partes.Add(cliente.Morada!);
        return string.Join("  ·  ", partes);
    }
}
