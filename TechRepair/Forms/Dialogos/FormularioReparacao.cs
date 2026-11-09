using TechRepair.Controls;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Dialogos;

/// <summary>Formulario de abertura e alteracao de ordens de reparacao.</summary>
public sealed class FormularioReparacao : FormularioBase
{
    private readonly ReparacaoService _servico;
    private readonly Reparacao _reparacao;
    private readonly List<Equipamento> _equipamentos = new();
    private readonly List<Tecnico> _tecnicos = new();

    private readonly ComboBox _cmbEquipamento = ConstrutorUi.CampoSelecao(400);
    private readonly Label _rotuloCliente = new();
    private readonly DateTimePicker _dtpEntrada = ConstrutorUi.CampoData();
    private readonly TextBox _txtAvaria = ConstrutorUi.CampoTextoMultilinha(3, 400);
    private readonly ComboBox _cmbTecnico = ConstrutorUi.CampoSelecao(260);
    private readonly ComboBox _cmbEstado = ConstrutorUi.CampoSelecao(220);
    private readonly TextBox _txtDiagnostico = ConstrutorUi.CampoTextoMultilinha(2, 400);
    private readonly TextBox _txtObservacoes = ConstrutorUi.CampoTextoMultilinha(2, 400);

    /// <summary>Prepara uma ordem nova ou existente e carrega equipamentos e técnicos elegíveis.</summary>
    public FormularioReparacao(ContextoAplicacao contexto, Reparacao? reparacao)
        : base(reparacao is null ? "Nova ordem de reparação" : $"Reparação {reparacao.Numero}",
            reparacao is null ? "Abra uma nova ordem de reparação" : "Altere os dados da ordem de reparação",
            540, 620)
    {
        _servico = contexto.Reparacoes;
        _reparacao = reparacao ?? new Reparacao
        {
            DataEntrada = DateTime.Today,
            Estado = EstadoReparacao.AguardarDiagnostico
        };

        _equipamentos.AddRange(contexto.Equipamentos.Listar());
        _tecnicos.AddRange(contexto.Tecnicos.Listar(somenteAtivos: true));

        ConstruirCorpo();
        ConstruirRodape();
    }

    /// <summary>Constrói os campos, popula as listas e inicializa o formulário com a ordem selecionada.</summary>
    private void ConstruirCorpo()
    {
        var cartao = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(18, 16, 18, 14) };

        var tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 9,
            BackColor = Color.White
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160f));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 8; i++) tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _cmbEquipamento.DropDownStyle = ComboBoxStyle.DropDownList;
        foreach (Equipamento equipamento in _equipamentos)
        {
            _cmbEquipamento.Items.Add(new OpcaoEquipamento(equipamento));
        }
        // Mantém o nome do proprietário sincronizado com o equipamento escolhido.
        _cmbEquipamento.SelectedIndexChanged += (_, _) => AtualizarCliente();

        _rotuloCliente.Dock = DockStyle.Fill;
        _rotuloCliente.Font = Tema.Fonte(9.5f, true);
        _rotuloCliente.ForeColor = Tema.AzulEscuro;
        _rotuloCliente.TextAlign = ContentAlignment.MiddleLeft;
        _rotuloCliente.BackColor = Color.Transparent;

        _cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTecnico.Items.Add(new OpcaoTecnico(0, "Por atribuir"));
        foreach (Tecnico tecnico in _tecnicos)
        {
            _cmbTecnico.Items.Add(new OpcaoTecnico(tecnico.IdTecnico, tecnico.Nome));
        }

        _cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        foreach ((EstadoReparacao estado, string texto) in EstadoReparacaoHelper.Todos)
        {
            _cmbEstado.Items.Add(new OpcaoEstado(estado, texto));
        }

        AdicionarLinha(tabela, 0, RotuloCampo("Equipamento a reparar", true), _cmbEquipamento);
        AdicionarLinha(tabela, 1, RotuloCampo("Cliente"), _rotuloCliente);
        AdicionarLinha(tabela, 2, RotuloCampo("Data de entrada", true), _dtpEntrada);
        AdicionarLinha(tabela, 3, RotuloCampo("Técnico responsável"), _cmbTecnico);
        AdicionarLinha(tabela, 4, RotuloCampo("Estado", true), _cmbEstado);
        AdicionarLinha(tabela, 5, RotuloCampo("Descrição da avaria", true), _txtAvaria);
        AdicionarLinha(tabela, 6, RotuloCampo("Diagnóstico"), _txtDiagnostico);
        AdicionarLinha(tabela, 7, RotuloCampo("Observações"), _txtObservacoes);

        cartao.Controls.Add(tabela);
        Corpo.Controls.Add(cartao);

        // ---- Preenchimento inicial ----
        // Preenche os campos existentes e escolhe valores válidos por omissão para uma ordem nova.
        if (_equipamentos.Count == 0)
        {
            _cmbEquipamento.Enabled = false;
        }

        int indiceEquipamento = _equipamentos.FindIndex(e => e.IdEquipamento == _reparacao.IdEquipamento);
        _cmbEquipamento.SelectedIndex = indiceEquipamento >= 0 ? indiceEquipamento : 0;

        _dtpEntrada.Value = _reparacao.DataEntrada == default ? DateTime.Today : _reparacao.DataEntrada;

        if (_reparacao.IdTecnico.HasValue)
        {
            int indiceTecnico = _tecnicos.FindIndex(t => t.IdTecnico == _reparacao.IdTecnico.Value);
            if (indiceTecnico >= 0) _cmbTecnico.SelectedIndex = indiceTecnico + 1;
        }
        if (_cmbTecnico.SelectedIndex < 0) _cmbTecnico.SelectedIndex = 0;

        int indiceEstado = EstadoReparacaoHelper.Todos
            .Select((estado, indice) => (estado.Estado, indice))
            .FirstOrDefault(x => x.Estado == _reparacao.Estado).indice;
        _cmbEstado.SelectedIndex = indiceEstado >= 0 ? indiceEstado : 0;

        _txtAvaria.Text = _reparacao.DescricaoAvaria;
        _txtDiagnostico.Text = _reparacao.Diagnostico ?? string.Empty;
        _txtObservacoes.Text = _reparacao.Observacoes ?? string.Empty;

        AtualizarCliente();
    }

    /// <summary>Apresenta o cliente associado à opção de equipamento atualmente selecionada.</summary>
    private void AtualizarCliente()
    {
        if (_cmbEquipamento.SelectedItem is OpcaoEquipamento opcao)
        {
            _rotuloCliente.Text = opcao.NomeCliente;
        }
        else
        {
            _rotuloCliente.Text = "-";
        }
    }

    /// <summary>Dispõe o rótulo e o controlo nas colunas correspondentes da linha.</summary>
    private static void AdicionarLinha(TableLayoutPanel tabela, int linha, Label rotulo, Control controlo)
    {
        rotulo.Dock = DockStyle.Fill;
        rotulo.TextAlign = ContentAlignment.MiddleLeft;
        tabela.Controls.Add(rotulo, 0, linha);

        controlo.Dock = DockStyle.Fill;
        controlo.Margin = new Padding(0, 6, 0, 6);
        tabela.Controls.Add(controlo, 1, linha);
    }

    /// <summary>Associa os comandos de guardar e cancelar aos botões do rodapé.</summary>
    private void ConstruirRodape()
    {
        // Os eventos dos botões encaminham para guardar a ordem ou cancelar a edição.
        BotaoTema btnGuardar = BotaoRodape("Guardar", IconeTipo.Guardar);
        btnGuardar.Click += (_, _) => Guardar();
        Rodape.Controls.Add(btnGuardar);

        BotaoTema btnCancelar = BotaoRodape("Cancelar", IconeTipo.Fechar, false);
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Rodape.Controls.Add(btnCancelar);
    }

    /// <summary>Converte as seleções e campos em dados de reparação e delega validação e gravação no serviço.</summary>
    private void Guardar()
    {
        var reparacao = new Reparacao
        {
            IdReparacao = _reparacao.IdReparacao,
            IdEquipamento = _cmbEquipamento.SelectedItem is OpcaoEquipamento opcao ? opcao.Id : 0,
            IdTecnico = _cmbTecnico.SelectedItem is OpcaoTecnico tecnico && tecnico.Id > 0 ? tecnico.Id : null,
            DataEntrada = _dtpEntrada.Value,
            DescricaoAvaria = _txtAvaria.Text,
            Diagnostico = _txtDiagnostico.Text,
            Observacoes = _txtObservacoes.Text,
            Estado = _cmbEstado.SelectedItem is OpcaoEstado estado ? estado.Estado : EstadoReparacao.AguardarDiagnostico,
            DataConclusao = _reparacao.DataConclusao
        };

        ResultadoOperacao resultado = _servico.Guardar(reparacao);

        // Em caso de validação falhada, informa o utilizador e conserva os valores introduzidos.
        if (!resultado.Sucesso)
        {
            MostrarErro(resultado.Mensagem);
            return;
        }

        Ui.Sucesso(resultado.Mensagem, "Reparações");
        DialogResult = DialogResult.OK;
        Close();
    }

    // ---- Elementos auxiliares das listas ----

    /// <summary>Apresenta a descrição do equipamento e conserva o identificador e o cliente selecionados.</summary>
    private sealed class OpcaoEquipamento
    {
        public OpcaoEquipamento(Equipamento equipamento)
        {
            Id = equipamento.IdEquipamento;
            Texto = $"{equipamento.NomeCliente}  —  {equipamento.DescricaoCompleta}";
            NomeCliente = equipamento.NomeCliente;
        }

        public int Id { get; }
        public string Texto { get; }
        public string NomeCliente { get; }

        public override string ToString() => Texto;
    }

    /// <summary>Associa o texto visível do técnico ao respetivo identificador.</summary>
    private sealed class OpcaoTecnico
    {
        public OpcaoTecnico(int id, string nome)
        {
            Id = id;
            Texto = nome;
        }

        public int Id { get; }
        public string Texto { get; }

        public override string ToString() => Texto;
    }

    /// <summary>Associa a designação visível do estado ao valor enumerado correspondente.</summary>
    private sealed class OpcaoEstado
    {
        public OpcaoEstado(EstadoReparacao estado, string texto)
        {
            Estado = estado;
            Texto = texto;
        }

        public EstadoReparacao Estado { get; }
        public string Texto { get; }

        public override string ToString() => Texto;
    }
}
