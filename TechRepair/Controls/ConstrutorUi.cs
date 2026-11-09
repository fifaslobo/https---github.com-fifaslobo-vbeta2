using TechRepair.Helpers;

namespace TechRepair.Controls;

/// <summary>
/// Fabrica de controlos com o aspeto visual da aplicacao.
/// Evita repetir a definicao de cores e formatos em todos os formularios.
/// </summary>
public static class ConstrutorUi
{
    /// <summary>Cria um rotulo normal.</summary>
    public static Label Rotulo(string texto, float tamanho = 9f, bool negrito = false, Color? cor = null)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Font = Tema.Fonte(tamanho, negrito),
            ForeColor = cor ?? Tema.Texto,
            BackColor = Color.Transparent
        };
    }

    /// <summary>Cria o titulo de um formulario.</summary>
    public static Label Titulo(string texto)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Font = Tema.Fonte(15f, true),
            ForeColor = Tema.AzulEscuro,
            BackColor = Color.Transparent
        };
    }

    /// <summary>Cria o subtitulo de um formulario.</summary>
    public static Label Subtitulo(string texto)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Font = Tema.Fonte(9f),
            ForeColor = Tema.TextoSuave,
            BackColor = Color.Transparent
        };
    }

    /// <summary>Cria o rotulo de um campo de formulario (com asterisco nos obrigatorios).</summary>
    public static Label RotuloCampo(string texto, bool obrigatorio = false)
    {
        Label rotulo = Rotulo(obrigatorio ? texto + " *" : texto, 9f, true, Tema.Texto);
        return rotulo;
    }

    /// <summary>Cria uma caixa de texto de uma linha.</summary>
    public static TextBox CampoTexto(string? placeholder = null, int largura = 260)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            Font = Tema.Fonte(9.5f),
            Width = largura,
            PlaceholderText = placeholder ?? string.Empty
        };
    }

    /// <summary>Cria uma caixa de texto de varias linhas.</summary>
    public static TextBox CampoTextoMultilinha(int alturaLinhas = 3, int largura = 260)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            Font = Tema.Fonte(9.5f),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Width = largura,
            Height = 22 * alturaLinhas
        };
    }

    /// <summary>Cria um seletor de data.</summary>
    public static DateTimePicker CampoData(bool permiteHora = false, int largura = 140)
    {
        return new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = permiteHora ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy",
            Font = Tema.Fonte(9.5f),
            Width = largura,
            ShowCheckBox = false
        };
    }

    /// <summary>Cria uma lista desplegavel.</summary>
    public static ComboBox CampoSelecao(int largura = 200, bool editavel = false)
    {
        return new ComboBox
        {
            DropDownStyle = editavel ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = Tema.Fonte(9.5f),
            Width = largura,
            DrawMode = DrawMode.Normal
        };
    }

    /// <summary>Cria uma grelha de dados com o aspeto da aplicacao.</summary>
    public static DataGridView Grelha()
    {
        // Define primeiro as regras de interação e dimensão comuns a todas as grelhas.
        var grelha = new DataGridView
        {
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            EnableHeadersVisualStyles = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 38,
            GridColor = Tema.BordaSuave,
            ScrollBars = ScrollBars.Both,
            StandardTab = true
        };

        // Mantém cabeçalhos, linhas e linhas alternadas visualmente coerentes.
        grelha.ColumnHeadersDefaultCellStyle.BackColor = Tema.AzulEscuro;
        grelha.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grelha.ColumnHeadersDefaultCellStyle.Font = Tema.Fonte(9f, true);
        grelha.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.AzulEscuro;
        grelha.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grelha.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grelha.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        grelha.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;

        grelha.DefaultCellStyle.BackColor = Color.White;
        grelha.DefaultCellStyle.ForeColor = Tema.Texto;
        grelha.DefaultCellStyle.Font = Tema.Fonte(9f);
        grelha.DefaultCellStyle.SelectionBackColor = Tema.AzulClaro;
        grelha.DefaultCellStyle.SelectionForeColor = Tema.Texto;
        grelha.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        grelha.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

        grelha.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
        grelha.RowTemplate.Height = 30;

        return grelha;
    }

    /// <summary>Adiciona uma coluna a uma grelha, definindo o peso relativo do preenchimento.</summary>
    public static DataGridViewTextBoxColumn Coluna(DataGridView grelha, string nome, string cabecalho,
        int peso = 100, DataGridViewContentAlignment alinhamento = DataGridViewContentAlignment.MiddleLeft,
        string? formato = null)
    {
        var coluna = new DataGridViewTextBoxColumn
        {
            Name = nome,
            HeaderText = cabecalho,
            FillWeight = peso,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = alinhamento,
                Padding = new Padding(8, 0, 8, 0)
            }
        };

        if (!string.IsNullOrEmpty(formato))
        {
            // Só substitui o formato predefinido quando o chamador o especifica.
            coluna.DefaultCellStyle.Format = formato;
        }

        grelha.Columns.Add(coluna);
        return coluna;
    }

    /// <summary>Cria um cartao branco com moldura.</summary>
    public static Cartao CartaoPainel() => new();

    /// <summary>Cria um painel de barra de ferramentas (fundo branco, separador inferior).</summary>
    public static Panel BarraFerramentas()
    {
        return new Panel
        {
            BackColor = Tema.Branco,
            Height = 58,
            Padding = new Padding(16, 11, 16, 11)
        };
    }

    /// <summary>Cria um separador horizontal fino.</summary>
    public static Panel Separador()
    {
        return new Panel
        {
            BackColor = Tema.Borda,
            Height = 1,
            Dock = DockStyle.Bottom
        };
    }

    /// <summary>Formata um valor monetario para apresentacao na grelha.</summary>
    public static string Dinheiro(decimal valor) => Formatacao.Dinheiro(valor);
}
