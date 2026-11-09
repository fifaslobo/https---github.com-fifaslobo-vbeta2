using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;

namespace TechRepair.Forms.Dialogos;

/// <summary>Permite alterar o estado de uma reparacao a partir de uma lista fechada.</summary>
public sealed class AlterarEstadoForm : Form
{
    private readonly ComboBox _cmbEstado = ConstrutorUi.CampoSelecao(240);

    /// <summary>Apresenta os estados permitidos e pré-seleciona o estado atual da reparação.</summary>
    public AlterarEstadoForm(Reparacao reparacao)
    {
        Text = "Alterar estado da reparação";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Tema.Fundo;
        Font = Tema.Fonte(9f);
        ClientSize = new Size(400, 250);

        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(18, 16, 18, 14), Margin = new Padding(18, 16, 18, 8) };

        var rotuloReparacao = ConstrutorUi.Rotulo($"Reparação {reparacao.Numero} — {reparacao.EquipamentoDescricao}", 10f, true, Tema.AzulEscuro);
        rotuloReparacao.Dock = DockStyle.Top;
        rotuloReparacao.Height = 26;
        cartao.Controls.Add(rotuloReparacao);

        var rotuloEstado = ConstrutorUi.RotuloCampo("Novo estado", true);
        rotuloEstado.Dock = DockStyle.Top;
        rotuloEstado.Height = 22;
        rotuloEstado.TextAlign = ContentAlignment.MiddleLeft;
        cartao.Controls.Add(rotuloEstado);

        _cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbEstado.Dock = DockStyle.Top;
        _cmbEstado.Height = 26;
        // Constrói a lista fechada de estados e localiza a opção que corresponde ao estado atual.
        int indice = 0;
        foreach ((EstadoReparacao estado, string texto) in EstadoReparacaoHelper.Todos)
        {
            _cmbEstado.Items.Add(texto);
            if (estado == reparacao.Estado) indice = _cmbEstado.Items.Count - 1;
        }
        _cmbEstado.SelectedIndex = indice;
        cartao.Controls.Add(_cmbEstado);

        var rotuloAviso = ConstrutorUi.Rotulo(
            "A data de conclusão é registada automaticamente ao entrar num estado final e " +
            "removida ao sair desse estado.", 8.5f, false, Tema.TextoSuave);
        rotuloAviso.Dock = DockStyle.Bottom;
        rotuloAviso.Height = 34;
        cartao.Controls.Add(rotuloAviso);

        var rodape = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor = Tema.Branco,
            Padding = new Padding(20, 12, 20, 12)
        };

        BotaoTema btnConfirmar = BotaoTema.Primario("Aplicar", IconeTipo.Guardar);
        btnConfirmar.Size = new Size(120, 34);
        btnConfirmar.Margin = new Padding(8, 0, 0, 0);
        // Converte a opção escolhida no estado do domínio e devolve-o ao formulário chamador.
        btnConfirmar.Click += (_, _) =>
        {
            EstadoSelecionado = EstadoReparacaoHelper.FromTexto(_cmbEstado.SelectedItem?.ToString());
            DialogResult = DialogResult.OK;
            Close();
        };
        rodape.Controls.Add(btnConfirmar);

        // O cancelamento devolve um resultado diferente da confirmação e não altera o estado.
        BotaoTema btnCancelar = BotaoTema.Secundario("Cancelar", IconeTipo.Fechar);
        btnCancelar.Size = new Size(110, 34);
        btnCancelar.Margin = new Padding(8, 0, 0, 0);
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        rodape.Controls.Add(btnCancelar);

        Controls.Add(cartao);
        Controls.Add(rodape);
    }

    /// <summary>Estado escolhido pelo utilizador.</summary>
    /// <summary>Estado escolhido, preenchido apenas quando o utilizador confirma.</summary>
    public EstadoReparacao? EstadoSelecionado { get; private set; }
}
