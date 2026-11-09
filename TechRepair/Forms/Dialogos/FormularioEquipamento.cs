using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>Formulario de registo e alteracao de equipamentos.</summary>
public sealed class FormularioEquipamento : FormularioBase
{
    private readonly EquipamentoService _servico;
    private readonly Equipamento _equipamento;
    private readonly List<Cliente> _clientes = new();

    private readonly ComboBox _cmbCliente = ConstrutorUi.CampoSelecao(380);
    private readonly ComboBox _cmbTipo = ConstrutorUi.CampoSelecao(240);
    private readonly TextBox _txtMarca = ConstrutorUi.CampoTexto("Ex.: Lenovo", 380);
    private readonly TextBox _txtModelo = ConstrutorUi.CampoTexto("Ex.: ThinkPad T480", 380);
    private readonly TextBox _txtSerie = ConstrutorUi.CampoTexto("Opcional", 380);
    private readonly TextBox _txtDescricao = ConstrutorUi.CampoTextoMultilinha(3, 380);

    public FormularioEquipamento(ContextoAplicacao contexto, Equipamento? equipamento)
        : base(equipamento is null ? "Novo equipamento" : "Alterar equipamento",
            equipamento is null ? "Registe um equipamento e associe-o a um cliente" : $"Equipamento nº {equipamento.IdEquipamento}",
            480, 500)
    {
        _servico = contexto.Equipamentos;
        _equipamento = equipamento ?? new Equipamento { DataRegisto = DateTime.Today };

        _clientes.AddRange(contexto.Clientes.Listar());

        ConstruirCorpo();
        ConstruirRodape();
    }

    private void ConstruirCorpo()
    {
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(18, 16, 18, 14) };

        var tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            BackColor = Color.White
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 5; i++) tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbCliente.DisplayMember = "Nome";
        _cmbCliente.ValueMember = "IdCliente";
        foreach (Cliente cliente in _clientes)
        {
            _cmbCliente.Items.Add(cliente);
        }

        _cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        foreach (string tipo in TiposEquipamento.Todos)
        {
            _cmbTipo.Items.Add(tipo);
        }

        AdicionarLinha(tabela, 0, RotuloCampo("Cliente proprietário", true), _cmbCliente);
        AdicionarLinha(tabela, 1, RotuloCampo("Tipo de equipamento", true), _cmbTipo);
        AdicionarLinha(tabela, 2, RotuloCampo("Marca", true), _txtMarca);
        AdicionarLinha(tabela, 3, RotuloCampo("Modelo"), _txtModelo);
        AdicionarLinha(tabela, 4, RotuloCampo("Número de série"), _txtSerie);
        AdicionarLinha(tabela, 5, RotuloCampo("Descrição"), _txtDescricao);

        cartao.Controls.Add(tabela);
        Corpo.Controls.Add(cartao);

        // Preenchimento inicial
        if (_equipamento.IdCliente > 0)
        {
            int indice = _clientes.FindIndex(c => c.IdCliente == _equipamento.IdCliente);
            if (indice >= 0) _cmbCliente.SelectedIndex = indice;
        }
        else if (_clientes.Count > 0)
        {
            _cmbCliente.SelectedIndex = 0;
        }

        int indiceTipo = TiposEquipamento.Todos.ToList().FindIndex(t => t == _equipamento.TipoEquipamento);
        _cmbTipo.SelectedIndex = indiceTipo >= 0 ? indiceTipo : 0;

        _txtMarca.Text = _equipamento.Marca;
        _txtModelo.Text = _equipamento.Modelo ?? string.Empty;
        _txtSerie.Text = _equipamento.NumeroSerie ?? string.Empty;
        _txtDescricao.Text = _equipamento.Descricao ?? string.Empty;
    }

    private static void AdicionarLinha(TableLayoutPanel tabela, int linha, Label rotulo, Control controlo)
    {
        rotulo.Dock = DockStyle.Fill;
        rotulo.TextAlign = ContentAlignment.MiddleLeft;
        tabela.Controls.Add(rotulo, 0, linha);

        controlo.Dock = DockStyle.Fill;
        controlo.Margin = new Padding(0, 6, 0, 6);
        tabela.Controls.Add(controlo, 1, linha);
    }

    private void ConstruirRodape()
    {
        BotaoTema btnGuardar = BotaoRodape("Guardar", IconeTipo.Guardar);
        btnGuardar.Click += (_, _) => Guardar();
        Rodape.Controls.Add(btnGuardar);

        BotaoTema btnCancelar = BotaoRodape("Cancelar", IconeTipo.Fechar, false);
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Rodape.Controls.Add(btnCancelar);
    }

    private void Guardar()
    {
        var equipamento = new Equipamento
        {
            IdEquipamento = _equipamento.IdEquipamento,
            IdCliente = _cmbCliente.SelectedItem is Cliente cliente ? cliente.IdCliente : 0,
            TipoEquipamento = _cmbTipo.SelectedItem?.ToString() ?? string.Empty,
            Marca = _txtMarca.Text,
            Modelo = _txtModelo.Text,
            NumeroSerie = _txtSerie.Text,
            Descricao = _txtDescricao.Text,
            DataRegisto = _equipamento.DataRegisto
        };

        ResultadoOperacao resultado = _servico.Guardar(equipamento);

        if (!resultado.Sucesso)
        {
            MostrarErro(resultado.Mensagem);
            return;
        }

        Ui.Sucesso(resultado.Mensagem, "Equipamentos");
        DialogResult = DialogResult.OK;
        Close();
    }
}
