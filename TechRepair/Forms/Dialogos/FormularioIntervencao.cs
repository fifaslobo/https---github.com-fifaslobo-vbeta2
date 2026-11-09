using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>Formulario de registo e alteracao de intervencoes tecnicas.</summary>
public sealed class FormularioIntervencao : FormularioBase
{
    private readonly IntervencaoService _servico;
    private readonly Intervencao _intervencao;

    private readonly DateTimePicker _dtpData = ConstrutorUi.CampoData();
    private readonly TextBox _txtTrabalho = ConstrutorUi.CampoTextoMultilinha(3, 380);
    private readonly TextBox _txtPecas = ConstrutorUi.CampoTexto("Ex.: SSD 500 GB, fonte de alimentação", 380);
    private readonly NumericUpDown _numHoras = new();
    private readonly NumericUpDown _numPecas = new();
    private readonly NumericUpDown _numMaoObra = new();
    private readonly TextBox _txtObservacoes = ConstrutorUi.CampoTextoMultilinha(2, 380);
    private readonly Label _rotuloTotal = new();

    /// <summary>Prepara o registo de uma intervenção nova ou o carregamento de uma intervenção existente.</summary>
    public FormularioIntervencao(ContextoAplicacao contexto, int idReparacao, Intervencao? intervencao)
        : base(intervencao is null ? "Nova intervenção" : "Alterar intervenção",
            intervencao is null ? "Registe o trabalho realizado na reparação" : "Altere os dados da intervenção",
            480, 540)
    {
        _servico = contexto.Intervencoes;
        _intervencao = intervencao ?? new Intervencao
        {
            IdReparacao = idReparacao,
            DataIntervencao = DateTime.Today
        };

        ConstruirCorpo();
        ConstruirRodape();
    }

    /// <summary>Constrói os campos de trabalho e custos, carrega os valores atuais e atualiza o total inicial.</summary>
    private void ConstruirCorpo()
    {
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(18, 16, 18, 14) };

        var tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 8,
            BackColor = Color.White
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160f));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 7; i++) tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        ConfigurarNumero(_numHoras, decimalPlaces: 1, maximo: 1000m, sufixo: " h");
        ConfigurarNumero(_numPecas, decimalPlaces: 2, maximo: 1_000_000m, sufixo: " €");
        ConfigurarNumero(_numMaoObra, decimalPlaces: 2, maximo: 1_000_000m, sufixo: " €");

        // Recalcula o valor apresentado sempre que um custo ou a duração é alterado.
        _numHoras.ValueChanged += (_, _) => AtualizarTotal();
        _numPecas.ValueChanged += (_, _) => AtualizarTotal();
        _numMaoObra.ValueChanged += (_, _) => AtualizarTotal();

        _rotuloTotal.Dock = DockStyle.Fill;
        _rotuloTotal.Font = Tema.Fonte(10f, true);
        _rotuloTotal.ForeColor = Tema.AzulEscuro;
        _rotuloTotal.TextAlign = ContentAlignment.MiddleLeft;
        _rotuloTotal.BackColor = Color.Transparent;

        AdicionarLinha(tabela, 0, RotuloCampo("Data da intervenção", true), _dtpData);
        AdicionarLinha(tabela, 1, RotuloCampo("Descrição do trabalho", true), _txtTrabalho);
        AdicionarLinha(tabela, 2, RotuloCampo("Peças utilizadas"), _txtPecas);
        AdicionarLinha(tabela, 3, RotuloCampo("Tempo de trabalho"), _numHoras);
        AdicionarLinha(tabela, 4, RotuloCampo("Custo das peças"), _numPecas);
        AdicionarLinha(tabela, 5, RotuloCampo("Custo da mão de obra"), _numMaoObra);
        AdicionarLinha(tabela, 6, RotuloCampo("Custo da intervenção"), _rotuloTotal);
        AdicionarLinha(tabela, 7, RotuloCampo("Observações"), _txtObservacoes);

        cartao.Controls.Add(tabela);
        Corpo.Controls.Add(cartao);

        _dtpData.Value = _intervencao.DataIntervencao == default ? DateTime.Today : _intervencao.DataIntervencao;
        _txtTrabalho.Text = _intervencao.DescricaoTrabalho;
        _txtPecas.Text = _intervencao.PecasUtilizadas ?? string.Empty;
        _txtObservacoes.Text = _intervencao.Observacoes ?? string.Empty;

        _numHoras.Value = DecimalParaNumeric(_intervencao.TempoTrabalhoHoras);
        _numPecas.Value = DecimalParaNumeric(_intervencao.CustoPecas);
        _numMaoObra.Value = DecimalParaNumeric(_intervencao.CustoMaoObra);

        AtualizarTotal();
    }

    /// <summary>Configura limites, precisão e apresentação de um campo numérico de custo ou duração.</summary>
    private static void ConfigurarNumero(NumericUpDown numero, int decimalPlaces, decimal maximo, string sufixo)
    {
        numero.DecimalPlaces = decimalPlaces;
        numero.Maximum = maximo;
        numero.Minimum = 0m;
        numero.ThousandsSeparator = true;
        numero.Font = Tema.Fonte(9.5f);
        numero.Dock = DockStyle.Fill;
        numero.Margin = new Padding(0, 6, 0, 6);
    }

    /// <summary>Arredonda um valor decimal para a precisão aceite pelos controlos numéricos.</summary>
    private static decimal DecimalParaNumeric(decimal valor)
        => decimal.Round(valor, 2, MidpointRounding.AwayFromZero);

    /// <summary>Converte a duração em horas para decimal e arredonda-a à precisão do controlo.</summary>
    private static decimal DecimalParaNumeric(double valor)
        => decimal.Round((decimal)valor, 2, MidpointRounding.AwayFromZero);

    /// <summary>Calcula e apresenta a soma dos custos de peças e mão de obra.</summary>
    private void AtualizarTotal()
    {
        decimal total = _numPecas.Value + _numMaoObra.Value;
        _rotuloTotal.Text = Formatacao.Dinheiro(total);
    }

    /// <summary>Dispõe o rótulo e o controlo; preserva o dimensionamento próprio dos campos numéricos.</summary>
    private static void AdicionarLinha(TableLayoutPanel tabela, int linha, Label rotulo, Control controlo)
    {
        rotulo.Dock = DockStyle.Fill;
        rotulo.TextAlign = ContentAlignment.MiddleLeft;
        tabela.Controls.Add(rotulo, 0, linha);

        if (controlo is not NumericUpDown)
        {
            controlo.Dock = DockStyle.Fill;
            controlo.Margin = new Padding(0, 6, 0, 6);
        }
        tabela.Controls.Add(controlo, 1, linha);
    }

    /// <summary>Associa os comandos de guardar e cancelar aos botões do rodapé.</summary>
    private void ConstruirRodape()
    {
        // Os eventos dos botões encaminham para guardar a intervenção ou cancelar a edição.
        BotaoTema btnGuardar = BotaoRodape("Guardar", IconeTipo.Guardar);
        btnGuardar.Click += (_, _) => Guardar();
        Rodape.Controls.Add(btnGuardar);

        BotaoTema btnCancelar = BotaoRodape("Cancelar", IconeTipo.Fechar, false);
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Rodape.Controls.Add(btnCancelar);
    }

    /// <summary>Reúne os dados da intervenção e delega a validação e gravação no serviço.</summary>
    private void Guardar()
    {
        var intervencao = new Intervencao
        {
            IdIntervencao = _intervencao.IdIntervencao,
            IdReparacao = _intervencao.IdReparacao,
            DataIntervencao = _dtpData.Value,
            DescricaoTrabalho = _txtTrabalho.Text,
            PecasUtilizadas = _txtPecas.Text,
            TempoTrabalhoHoras = (double)_numHoras.Value,
            CustoPecas = _numPecas.Value,
            CustoMaoObra = _numMaoObra.Value,
            Observacoes = _txtObservacoes.Text
        };

        ResultadoOperacao resultado = _servico.Guardar(intervencao);

        // Conserva o formulário aberto quando os dados não passam a validação do serviço.
        if (!resultado.Sucesso)
        {
            MostrarErro(resultado.Mensagem);
            return;
        }

        Ui.Sucesso(resultado.Mensagem, "Intervenções");
        DialogResult = DialogResult.OK;
        Close();
    }
}
