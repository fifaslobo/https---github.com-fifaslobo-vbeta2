using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>Formulario de registo e alteracao de tecnicos.</summary>
public sealed class FormularioTecnico : FormularioBase
{
    private readonly TecnicoService _servico;
    private readonly Tecnico _tecnico;

    private readonly TextBox _txtNome = ConstrutorUi.CampoTexto("Nome do técnico", 380);
    private readonly TextBox _txtEspecialidade = ConstrutorUi.CampoTexto("Ex.: Hardware e portáteis", 380);
    private readonly TextBox _txtTelefone = ConstrutorUi.CampoTexto("Telefone (opcional)", 180);
    private readonly TextBox _txtEmail = ConstrutorUi.CampoTexto("Email (opcional)", 380);
    private readonly CheckBox _chkAtivo = new();

    public FormularioTecnico(ContextoAplicacao contexto, Tecnico? tecnico)
        : base(tecnico is null ? "Novo técnico" : "Alterar técnico",
            tecnico is null ? "Registe um novo técnico da equipa" : $"Técnico nº {tecnico.IdTecnico}",
            480, 430)
    {
        _servico = contexto.Tecnicos;
        _tecnico = tecnico ?? new Tecnico { Ativo = true };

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
            RowCount = 5,
            BackColor = Color.White
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 5; i++) tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));

        AdicionarLinha(tabela, 0, RotuloCampo("Nome", true), _txtNome);
        AdicionarLinha(tabela, 1, RotuloCampo("Especialidade"), _txtEspecialidade);
        AdicionarLinha(tabela, 2, RotuloCampo("Telefone"), _txtTelefone);
        AdicionarLinha(tabela, 3, RotuloCampo("Email"), _txtEmail);

        _chkAtivo.Text = "Técnico ativo (disponível para novas atribuições)";
        _chkAtivo.AutoSize = true;
        _chkAtivo.Font = Tema.Fonte(9f);
        _chkAtivo.ForeColor = Tema.Texto;
        _chkAtivo.Dock = DockStyle.Fill;
        AdicionarLinha(tabela, 4, RotuloCampo("Estado"), _chkAtivo);

        cartao.Controls.Add(tabela);
        Corpo.Controls.Add(cartao);

        _txtNome.Text = _tecnico.Nome;
        _txtEspecialidade.Text = _tecnico.Especialidade ?? string.Empty;
        _txtTelefone.Text = _tecnico.Telefone ?? string.Empty;
        _txtEmail.Text = _tecnico.Email ?? string.Empty;
        _chkAtivo.Checked = _tecnico.Ativo;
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
        var tecnico = new Tecnico
        {
            IdTecnico = _tecnico.IdTecnico,
            Nome = _txtNome.Text,
            Especialidade = _txtEspecialidade.Text,
            Telefone = _txtTelefone.Text,
            Email = _txtEmail.Text,
            Ativo = _chkAtivo.Checked
        };

        ResultadoOperacao resultado = _servico.Guardar(tecnico);

        if (!resultado.Sucesso)
        {
            MostrarErro(resultado.Mensagem);
            return;
        }

        Ui.Sucesso(resultado.Mensagem, "Técnicos");
        DialogResult = DialogResult.OK;
        Close();
    }
}
