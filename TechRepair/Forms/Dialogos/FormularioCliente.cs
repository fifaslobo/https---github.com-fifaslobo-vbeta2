using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>Formulario de registo e alteracao de clientes.</summary>
public sealed class FormularioCliente : FormularioBase
{
    private readonly ClienteService _servico;
    private readonly Cliente _cliente;
    private readonly bool _novo;

    private readonly TextBox _txtNome = ConstrutorUi.CampoTexto("Nome completo do cliente", 380);
    private readonly TextBox _txtNif = ConstrutorUi.CampoTexto("NIF (opcional)", 180);
    private readonly TextBox _txtTelefone = ConstrutorUi.CampoTexto("Telefone (opcional)", 180);
    private readonly TextBox _txtEmail = ConstrutorUi.CampoTexto("Email (opcional)", 380);
    private readonly TextBox _txtMorada = ConstrutorUi.CampoTextoMultilinha(3, 380);
    private readonly Label _rotuloRegisto = new();

    public FormularioCliente(ContextoAplicacao contexto, Cliente? cliente)
        : base(cliente is null ? "Novo cliente" : "Alterar cliente",
            cliente is null ? "Preencha os dados do novo cliente" : $"Cliente nº {cliente.IdCliente}",
            480, 470)
    {
        _servico = contexto.Clientes;
        _cliente = cliente ?? new Cliente { DataRegisto = DateTime.Today };
        _novo = cliente is null;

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
        for (int i = 0; i < 6; i++)
        {
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 5 ? 110f : 40f));
        }

        AdicionarLinha(tabela, 0, RotuloCampo("Nome", true), _txtNome);
        AdicionarLinha(tabela, 1, RotuloCampo("NIF"), _txtNif);
        AdicionarLinha(tabela, 2, RotuloCampo("Telefone"), _txtTelefone);
        AdicionarLinha(tabela, 3, RotuloCampo("Email"), _txtEmail);
        AdicionarLinha(tabela, 4, RotuloCampo("Morada"), _txtMorada);

        _rotuloRegisto.Text = $"Data de registo: {Formatacao.Data(_cliente.DataRegisto)}";
        _rotuloRegisto.AutoSize = true;
        _rotuloRegisto.Font = Tema.Fonte(8.5f);
        _rotuloRegisto.ForeColor = Tema.TextoSuave;
        tabela.Controls.Add(_rotuloRegisto, 1, 5);

        cartao.Controls.Add(tabela);
        Corpo.Controls.Add(cartao);

        // Preenchimento inicial
        _txtNome.Text = _cliente.Nome;
        _txtNif.Text = _cliente.Nif ?? string.Empty;
        _txtTelefone.Text = _cliente.Telefone ?? string.Empty;
        _txtEmail.Text = _cliente.Email ?? string.Empty;
        _txtMorada.Text = _cliente.Morada ?? string.Empty;

        _txtNome.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Guardar(); };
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
        var cliente = new Cliente
        {
            IdCliente = _cliente.IdCliente,
            Nome = _txtNome.Text,
            Nif = _txtNif.Text,
            Telefone = _txtTelefone.Text,
            Email = _txtEmail.Text,
            Morada = _txtMorada.Text,
            DataRegisto = _cliente.DataRegisto
        };

        ResultadoOperacao resultado = _servico.Guardar(cliente);

        if (!resultado.Sucesso)
        {
            MostrarErro(resultado.Mensagem);
            return;
        }

        Ui.Sucesso(resultado.Mensagem, "Clientes");
        DialogResult = DialogResult.OK;
        Close();
    }
}
