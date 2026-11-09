using Microsoft.Data.Sqlite;
using TechRepair.Controls;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Forms.Paginas;

/// <summary>
/// Pagina de manutencao da base de dados: informacoes do ficheiro SQLite,
/// verificacao de integridade e insercao de dados de demonstracao.
/// </summary>
public sealed class PaginaBaseDados : PaginaBase
{
    private readonly TextBox _txtInformacoes = new();
    private readonly TextBox _txtSchema = new();
    private readonly Label _rotuloEstado = new();

    /// <summary>Constrói os controlos de informação, estrutura e manutenção da base de dados.</summary>
    public PaginaBaseDados()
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
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

        // ---- Botoes ----
        // Cada clique inicia uma operação de manutenção ou atualiza as informações apresentadas.
        BotaoTema btnDemo = BotaoTema.Primario("Inserir dados de demonstração", IconeTipo.Adicionar);
        btnDemo.Size = new Size(235, 34);
        btnDemo.Click += (_, _) => InserirDemo();

        BotaoTema btnIntegridade = BotaoTema.Secundario("Verificar integridade", IconeTipo.Info);
        btnIntegridade.Size = new Size(180, 34);
        btnIntegridade.Click += (_, _) => VerificarIntegridade();

        BotaoTema btnRecarregar = BotaoTema.Secundario("Atualizar", IconeTipo.Atualizar);
        btnRecarregar.Size = new Size(120, 34);
        btnRecarregar.Click += (_, _) => CarregarInformacoes();

        var painelBotoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.White,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 8)
        };
        foreach (BotaoTema botao in new[] { btnDemo, btnIntegridade, btnRecarregar })
        {
            botao.Margin = new Padding(8, 0, 0, 0);
            painelBotoes.Controls.Add(botao);
        }
        raiz.Controls.Add(painelBotoes, 0, 0);

        // ---- Grelhas de informacao ----
        var painel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Tema.Fundo
        };
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
        painel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var cartaoInfo = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 10), Margin = new Padding(0, 0, 6, 0) };
        cartaoInfo.Controls.Add(TituloCartao("Informações da base de dados"));
        _txtInformacoes.Multiline = true;
        _txtInformacoes.ReadOnly = true;
        _txtInformacoes.BorderStyle = BorderStyle.None;
        _txtInformacoes.BackColor = Color.White;
        _txtInformacoes.Font = Tema.Fonte(9.5f);
        _txtInformacoes.ForeColor = Tema.Texto;
        _txtInformacoes.Dock = DockStyle.Fill;
        cartaoInfo.Controls.Add(_txtInformacoes);
        painel.Controls.Add(cartaoInfo, 0, 0);

        var cartaoSchema = new Cartao { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 10), Margin = new Padding(6, 0, 0, 0) };
        cartaoSchema.Controls.Add(TituloCartao("Estrutura das tabelas (schema.sql)"));
        _txtSchema.Multiline = true;
        _txtSchema.ReadOnly = true;
        _txtSchema.BorderStyle = BorderStyle.None;
        _txtSchema.BackColor = Color.White;
        _txtSchema.Font = new Font("Consolas", 9f);
        _txtSchema.ForeColor = Tema.Texto;
        _txtSchema.Dock = DockStyle.Fill;
        _txtSchema.ScrollBars = ScrollBars.Vertical;
        cartaoSchema.Controls.Add(_txtSchema);
        painel.Controls.Add(cartaoSchema, 1, 0);

        raiz.Controls.Add(painel, 0, 1);

        var rodape = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fundo };
        _rotuloEstado.AutoSize = true;
        _rotuloEstado.Font = Tema.Fonte(8.5f);
        _rotuloEstado.ForeColor = Tema.TextoSuave;
        _rotuloEstado.Dock = DockStyle.Fill;
        _rotuloEstado.TextAlign = ContentAlignment.MiddleLeft;
        rodape.Controls.Add(_rotuloEstado);
        raiz.Controls.Add(rodape, 0, 2);

        Controls.Add(raiz);
    }

    public override string Titulo => "Base de dados";
    public override string Subtitulo => "Manutenção e informações do ficheiro SQLite da aplicação";

    /// <summary>Atualiza as informações apresentadas sempre que a página volta a ser carregada.</summary>
    public override void Recarregar() => CarregarInformacoes();

    /// <summary>Cria o título visual usado nos cartões informativos desta página.</summary>
    private static Label TituloCartao(string texto)
    {
        Label rotulo = ConstrutorUi.Rotulo(texto, 10.5f, true, Tema.AzulEscuro);
        rotulo.Dock = DockStyle.Top;
        rotulo.Height = 24;
        return rotulo;
    }

    /// <summary>Consulta o caminho, dimensão, tabelas e indicadores e apresenta também o esquema SQL.</summary>
    private void CarregarInformacoes()
    {
        string caminho = Contexto.BaseDados.DatabasePath;
        long tamanho = File.Exists(caminho) ? new FileInfo(caminho).Length : 0;

        List<string> tabelas = DbInitializer.ListarTabelas(Contexto.BaseDados);
        IndicadoresPainel indicadores = Contexto.Dashboard.ObterIndicadores();

        var texto = new System.Text.StringBuilder();
        texto.AppendLine("Motor:        SQLite (Microsoft.Data.Sqlite)");
        texto.AppendLine($"Ficheiro:     {caminho}");
        texto.AppendLine($"Tamanho:      {tamanho / 1024.0:0.00} KB");
        texto.AppendLine($"Tabelas:      {tabelas.Count}");
        texto.AppendLine($"Clientes:     {indicadores.TotalClientes}");
        texto.AppendLine($"Equipamentos: {indicadores.TotalEquipamentos}");
        texto.AppendLine($"Técnicos:     {indicadores.TotalTecnicos} ({indicadores.TecnicosAtivos} ativos)");
        texto.AppendLine($"Reparações:   {indicadores.TotalReparacoes}");
        texto.AppendLine($"Valor total:  {Formatacao.Dinheiro(indicadores.ValorTotalReparacoes)}");
        texto.AppendLine();
        texto.AppendLine("Tabelas criadas:");
        foreach (string tabela in tabelas)
        {
            texto.AppendLine($"  • {tabela}");
        }
        texto.AppendLine();
        texto.AppendLine("Integridade referencial: PRAGMA foreign_keys = ON em todas as ligações.");
        texto.AppendLine("Consultas: sempre parametrizadas (proteção contra SQL injection).");

        _txtInformacoes.Text = texto.ToString();
        _txtSchema.Text = DbInitializer.CarregarScriptSchema();

        _rotuloEstado.Text = $"Informações atualizadas em {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", Formatacao.Cultura)}";
    }

    /// <summary>Pede confirmação antes de inserir os dados de demonstração e atualiza a aplicação em caso de sucesso.</summary>
    private void InserirDemo()
    {
        if (!Ui.Confirmar(
                "Deseja inserir os dados de demonstração na base de dados?\n\n" +
                "Serão criados clientes, equipamentos, técnicos, reparações e intervenções de exemplo. " +
                "A operação não duplica registos se já existirem.",
                "Dados de demonstração"))
        {
            return;
        }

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

    /// <summary>Executa as verificações de integridade SQLite e comunica os resultados ou eventuais erros.</summary>
    private void VerificarIntegridade()
    {
        // As duas verificações distinguem problemas estruturais de violações de chaves estrangeiras.
        try
        {
            using SqliteConnection ligacao = Contexto.BaseDados.OpenConnection();

            string resultadoIntegridade = ConsultarTexto(ligacao, "PRAGMA integrity_check;");
            List<string> violacoes = ConsultarTextos(ligacao, "PRAGMA foreign_key_check;");

            if (resultadoIntegridade.Equals("ok", StringComparison.OrdinalIgnoreCase) && violacoes.Count == 0)
            {
                Ui.Sucesso(
                    "A base de dados está íntegra.\n\n" +
                    "• Verificação estrutural (integrity_check): OK\n" +
                    "• Verificação de chaves estrangeiras (foreign_key_check): 0 violações",
                    "Verificação de integridade");
            }
            else
            {
                string mensagem =
                    $"Verificação estrutural: {resultadoIntegridade}\n" +
                    $"Violações de chaves estrangeiras: {violacoes.Count}\n\n" +
                    string.Join("\n", violacoes.Take(10));
                Ui.Aviso(mensagem, "Verificação de integridade");
            }
        }
        catch (Exception ex)
        {
            Ui.Erro("Não foi possível verificar a integridade da base de dados.", ex, "Verificação de integridade");
        }
    }

    /// <summary>Executa uma consulta escalar e devolve o resultado como texto legível.</summary>
    private static string ConsultarTexto(SqliteConnection ligacao, string sql)
    {
        using SqliteCommand comando = ligacao.CreateCommand();
        comando.CommandText = sql;
        object? resultado = comando.ExecuteScalar();
        return resultado?.ToString() ?? "(sem resultado)";
    }

    /// <summary>Executa uma consulta com várias linhas e formata cada campo do resultado.</summary>
    private static List<string> ConsultarTextos(SqliteConnection ligacao, string sql)
    {
        var resultados = new List<string>();
        using SqliteCommand comando = ligacao.CreateCommand();
        comando.CommandText = sql;
        using SqliteDataReader leitor = comando.ExecuteReader();
        while (leitor.Read())
        {
            var partes = new List<string>();
            for (int i = 0; i < leitor.FieldCount; i++)
            {
                partes.Add($"{leitor.GetName(i)}: {leitor.GetValue(i)}");
            }
            resultados.Add(string.Join(" | ", partes));
        }
        return resultados;
    }
}
