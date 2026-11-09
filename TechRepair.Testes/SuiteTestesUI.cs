using TechRepair.Controls;
using TechRepair.Database;
using TechRepair.Forms;
using TechRepair.Forms.Dialogos;
using TechRepair.Forms.Paginas;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Testes;

/// <summary>
/// Testes de interface: instanciam as janelas reais da aplicacao, percorrem as
/// paginas e confirmam que os dados sao apresentados sem erros.
/// </summary>
public static class SuiteTestesUI
{
    /// <summary>Casos de teste da interface.</summary>
    public static List<CasoTeste> Casos()
    {
        // Regista verificações das páginas, formulários e estrutura visual principal.
        return new List<CasoTeste>
        {
            new("UI-01. A janela principal abre e apresenta todas as páginas",
                () => TesteJanelaPrincipalAbre()),
            new("UI-02. O painel inicial calcula e apresenta os indicadores",
                () => TestePainelInicial()),
            new("UI-03. A página de clientes apresenta a lista de clientes",
                () => TestePaginaClientes()),
            new("UI-04. A página de equipamentos apresenta a lista de equipamentos",
                () => TestePaginaEquipamentos()),
            new("UI-05. A página de técnicos apresenta a lista de técnicos",
                () => TestePaginaTecnicos()),
            new("UI-06. A página de reparações apresenta a lista de reparações",
                () => TestePaginaReparacoes()),
            new("UI-07. A página de relatórios apresenta os resumos",
                () => TestePaginaRelatorios()),
            new("UI-08. A página da base de dados apresenta as informações do ficheiro",
                () => TestePaginaBaseDados()),
            new("UI-09. A ficha do cliente abre com equipamentos e reparações",
                () => TesteFichaCliente()),
            new("UI-10. O detalhe da reparação abre com as intervenções e o total",
                () => TesteDetalheReparacao()),
            new("UI-11. Os formulários de edição abrem com os dados carregados",
                () => TesteFormulariosEdicao()),
            new("UI-12. O layout principal tem menu lateral, barra superior e painel de conteúdo",
                () => TesteLayout())
        };
    }

    // ------------------------------------------------------------------
    // Testes
    // ------------------------------------------------------------------

    private static void TesteJanelaPrincipalAbre()
    {
        // Confirma que a janela abre e que a navegação percorre todas as páginas registadas.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);

        form.Show();
        Application.DoEvents();

        Assercao.Verdadeiro(form.Visible, "A janela principal fica visível");
        Assercao.Verdadeiro(form.Controls.Count > 0, "A janela principal tem controlos");

        // Todas as páginas devem estar registadas e sem erros de construção.
        foreach (string chave in new[] { "Painel", "Clientes", "Equipamentos", "Tecnicos", "Reparacoes", "Relatorios", "BaseDados" })
        {
            Exception? erro = null;
            try
            {
                form.Navegar(chave);
                Application.DoEvents();
            }
            catch (Exception ex)
            {
                erro = ex;
            }
            Assercao.Nulo(erro, $"A página '{chave}' abre sem erros");
        }

        form.Close();
    }

    private static void TestePainelInicial()
    {
        // Verifica a construção das tabelas do painel e a presença dos indicadores esperados.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();

        form.Navegar("Painel");
        Application.DoEvents();

        PaginaPainel pagina = EncontrarPagina<PaginaPainel>(form);

        Assercao.NaoNulo(pagina, "A página do painel inicial foi construída");

        List<DataGridView> grelhas = EncontrarGrelhas(pagina);
        Assercao.Verdadeiro(grelhas.Count >= 2, "O painel apresenta duas tabelas");

        DataGridView? recentes = grelhas.FirstOrDefault(g => TemColuna(g, "numero"));
        DataGridView? estados = grelhas.FirstOrDefault(g => TemColuna(g, "quantidade"));

        Assercao.NaoNulo(recentes, "A tabela das reparações mais recentes existe");
        Assercao.NaoNulo(estados, "A tabela de reparações por estado existe");
        Assercao.Verdadeiro(recentes!.Rows.Count > 0, "A tabela das reparações mais recentes tem linhas");
        Assercao.Igual(5, estados!.Rows.Count, "A tabela por estado apresenta os 5 estados obrigatórios");

        form.Close();
    }

    private static void TestePaginaClientes()
    {
        // Confirma que a página de clientes apresenta registos provenientes da base de dados.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();
        form.Navegar("Clientes");
        Application.DoEvents();

        PaginaClientes pagina = EncontrarPagina<PaginaClientes>(form);
        Assercao.NaoNulo(pagina, "A página de clientes foi construída");

        DataGridView grelha = EncontrarGrelhas(pagina).First();
        Assercao.Verdadeiro(grelha.Rows.Count > 0, "A grelha de clientes apresenta linhas");
        Assercao.Contem(grelha.Rows[0].Cells["nome"].Value?.ToString() ?? "", "Ribeiro",
            "A grelha apresenta o nome do cliente");

        form.Close();
    }

    private static void TestePaginaEquipamentos()
    {
        // Confirma que a grelha da página de equipamentos é preenchida.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();
        form.Navegar("Equipamentos");
        Application.DoEvents();

        PaginaEquipamentos pagina = EncontrarPagina<PaginaEquipamentos>(form);
        Assercao.NaoNulo(pagina, "A página de equipamentos foi construída");

        DataGridView grelha = EncontrarGrelhas(pagina).First();
        Assercao.Verdadeiro(grelha.Rows.Count > 0, "A grelha de equipamentos apresenta linhas");

        form.Close();
    }

    private static void TestePaginaTecnicos()
    {
        // Confirma que a grelha da página de técnicos é preenchida.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();
        form.Navegar("Tecnicos");
        Application.DoEvents();

        PaginaTecnicos pagina = EncontrarPagina<PaginaTecnicos>(form);
        Assercao.NaoNulo(pagina, "A página de técnicos foi construída");

        DataGridView grelha = EncontrarGrelhas(pagina).First();
        Assercao.Verdadeiro(grelha.Rows.Count > 0, "A grelha de técnicos apresenta linhas");

        form.Close();
    }

    private static void TestePaginaReparacoes()
    {
        // Verifica a listagem de reparações e a apresentação monetária do total.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();
        form.Navegar("Reparacoes");
        Application.DoEvents();

        PaginaReparacoes pagina = EncontrarPagina<PaginaReparacoes>(form);
        Assercao.NaoNulo(pagina, "A página de reparações foi construída");

        DataGridView grelha = EncontrarGrelhas(pagina).First();
        Assercao.Verdadeiro(grelha.Rows.Count > 0, "A grelha de reparações apresenta linhas");
        Assercao.Verdadeiro(TemColuna(grelha, "total"), "A grelha apresenta a coluna do valor total");
        Assercao.Contem(grelha.Rows[0].Cells["total"].Value?.ToString() ?? "", "€",
            "O valor total é apresentado em euros");

        form.Close();
    }

    private static void TestePaginaRelatorios()
    {
        // Confirma que a página constrói as tabelas de resumo dos relatórios.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();
        form.Navegar("Relatorios");
        Application.DoEvents();

        PaginaRelatorios pagina = EncontrarPagina<PaginaRelatorios>(form);
        Assercao.NaoNulo(pagina, "A página de relatórios foi construída");

        List<DataGridView> grelhas = EncontrarGrelhas(pagina);
        Assercao.Verdadeiro(grelhas.Count >= 3, "A página de relatórios apresenta várias tabelas");

        form.Close();
    }

    private static void TestePaginaBaseDados()
    {
        // Verifica a apresentação da informação SQLite e do script do esquema.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();
        form.Navegar("BaseDados");
        Application.DoEvents();

        PaginaBaseDados pagina = EncontrarPagina<PaginaBaseDados>(form);
        Assercao.NaoNulo(pagina, "A página da base de dados foi construída");

        List<TextBox> caixas = EncontrarControlo<TextBox>(pagina);
        Assercao.Verdadeiro(caixas.Count >= 2, "A página apresenta as caixas de informação");
        Assercao.Contem(caixas.FirstOrDefault()?.Text ?? "", "SQLite", "As informações indicam o motor da base de dados");
        Assercao.Contem(caixas.Skip(1).FirstOrDefault()?.Text ?? "", "CREATE TABLE", "A página apresenta o script de criação das tabelas");

        form.Close();
    }

    private static void TesteFichaCliente()
    {
        // Confirma que a ficha agrega os equipamentos e reparações do cliente escolhido.
        ContextoAplicacao contexto = CriarContextoComDados();
        Cliente cliente = contexto.Clientes.Listar().First();

        using var ficha = new FichaClienteForm(contexto, cliente.IdCliente);
        ficha.Show();
        Application.DoEvents();

        List<DataGridView> grelhas = EncontrarGrelhas(ficha);
        Assercao.Verdadeiro(grelhas.Count >= 2, "A ficha do cliente apresenta os equipamentos e as reparações");
        Assercao.Verdadeiro(grelhas[0].Rows.Count > 0, "A ficha lista os equipamentos do cliente");
        Assercao.Verdadeiro(grelhas[1].Rows.Count > 0, "A ficha lista as reparações dos equipamentos");

        ficha.Close();
    }

    private static void TesteDetalheReparacao()
    {
        // Verifica as intervenções, o respetivo custo e o total da reparação.
        ContextoAplicacao contexto = CriarContextoComDados();
        Reparacao reparacao = contexto.Reparacoes.Listar().First();

        using var detalhe = new DetalheReparacaoForm(contexto, reparacao);
        detalhe.Show();
        Application.DoEvents();

        DataGridView grelha = EncontrarGrelhas(detalhe).First();
        Assercao.Verdadeiro(grelha.Rows.Count > 0, "O detalhe da reparação lista as intervenções");
        Assercao.Contem(grelha.Columns["custo"]?.HeaderText ?? "", "Custo",
            "A tabela mostra o custo de cada intervenção");

        decimal total = contexto.Intervencoes.CalcularTotalReparacao(reparacao.IdReparacao);
        Assercao.Verdadeiro(total > 0m, "O total da reparação é maior que zero");

        detalhe.Close();
    }

    private static void TesteFormulariosEdicao()
    {
        // Abre formulários de criação e edição para detetar falhas na sua construção.
        ContextoAplicacao contexto = CriarContextoComDados();
        Cliente cliente = contexto.Clientes.Listar().First();
        Equipamento equipamento = contexto.Equipamentos.Listar().First();
        Tecnico tecnico = contexto.Tecnicos.Listar().First();
        Reparacao reparacao = contexto.Reparacoes.Listar().First();

        Exception? erro = null;
        try
        {
            using (var f1 = new FormularioCliente(contexto, cliente)) { f1.Show(); Application.DoEvents(); f1.Close(); }
            using (var f2 = new FormularioCliente(contexto, null)) { f2.Show(); Application.DoEvents(); f2.Close(); }
            using (var f3 = new FormularioEquipamento(contexto, equipamento)) { f3.Show(); Application.DoEvents(); f3.Close(); }
            using (var f4 = new FormularioTecnico(contexto, tecnico)) { f4.Show(); Application.DoEvents(); f4.Close(); }
            using (var f5 = new FormularioReparacao(contexto, reparacao)) { f5.Show(); Application.DoEvents(); f5.Close(); }
            using (var f6 = new FormularioReparacao(contexto, null)) { f6.Show(); Application.DoEvents(); f6.Close(); }
            using (var f7 = new FormularioIntervencao(contexto, reparacao.IdReparacao, null)) { f7.Show(); Application.DoEvents(); f7.Close(); }
            using (var f8 = new AlterarEstadoForm(reparacao)) { f8.Show(); Application.DoEvents(); f8.Close(); }
            using (var f9 = new HistoricoEquipamentoForm(contexto, equipamento)) { f9.Show(); Application.DoEvents(); f9.Close(); }
        }
        catch (Exception ex)
        {
            erro = ex;
        }

        Assercao.Nulo(erro, "Todos os formulários de edição abrem sem erros");
    }

    // ------------------------------------------------------------------
    // Utilitarios
    // ------------------------------------------------------------------

    private static void TesteLayout()
    {
        // Valida dimensões, regiões de navegação, páginas registadas e título ativo.
        ContextoAplicacao contexto = CriarContextoComDados();
        using var form = new MainForm(contexto);
        form.Show();
        Application.DoEvents();

        Assercao.Verdadeiro(form.Width >= 1120, "A janela tem a largura mínima definida");
        Assercao.Verdadeiro(form.Height >= 680, "A janela tem a altura mínima definida");

        // Barra lateral (menu de navegacao) encostado a esquerda.
        Panel? lateral = null;
        foreach (Control controlo in form.Controls)
        {
            if (controlo is Panel p && p.Dock == DockStyle.Left) lateral = p;
        }
        Assercao.NaoNulo(lateral, "Existe a barra lateral de navegação");
        Assercao.Igual(232, lateral!.Width, "A barra lateral tem 232 pixels de largura");

        // Barra superior com o titulo da pagina.
        Panel? superior = null;
        foreach (Control controlo in form.Controls)
        {
            if (controlo is Panel p && p.Dock == DockStyle.Top) superior = p;
        }
        Assercao.NaoNulo(superior, "Existe a barra superior");
        Assercao.Igual(72, superior!.Height, "A barra superior tem 72 pixels de altura");

        // Itens de menu (um por pagina).
        int itensMenu = EncontrarControlo<BotaoMenu>(form).Count;
        Assercao.Igual(7, itensMenu, "O menu lateral tem 7 entradas de navegação");

        // Painel de conteudo com as paginas registadas.
        int paginas = EncontrarControlo<PaginaBase>(form).Count;
        Assercao.Igual(7, paginas, "As 7 páginas estão registadas no painel de conteúdo");

        // O titulo da barra superior acompanha a pagina ativa.
        form.Navegar("Clientes");
        Application.DoEvents();
        Label? titulo = EncontrarControlo<Label>(form).FirstOrDefault(l => l.Text.Contains("clientes"));
        Assercao.NaoNulo(titulo, "A barra superior apresenta o título da página ativa");

        form.Close();
    }

    private static ContextoAplicacao CriarContextoComDados()
    {
        // Fornece a cada teste de interface uma base de dados com conteúdo demonstrativo.
        ContextoAplicacao contexto = SuiteTestes.CriarContexto();
        contexto.DadosDemonstracao.Inserir();
        return contexto;
    }

    private static bool TemColuna(DataGridView grelha, string nome)
        => grelha.Columns.Cast<DataGridViewColumn>().Any(c => c.Name == nome);

    private static T EncontrarPagina<T>(Control raiz) where T : Control
    {
        T? encontrada = ProcurarPagina<T>(raiz);
        if (encontrada is null)
        {
            throw new InvalidOperationException(
                $"A página {typeof(T).Name} não foi encontrada na árvore de controlos da janela.");
        }
        return encontrada;
    }

    private static T? ProcurarPagina<T>(Control raiz) where T : Control
    {
        // Percorre recursivamente a árvore de controlos até encontrar a página pretendida.
        foreach (Control controlo in raiz.Controls)
        {
            if (controlo is T direta) return direta;
            T? encontrada = ProcurarPagina<T>(controlo);
            if (encontrada is not null) return encontrada;
        }
        return null;
    }

    private static List<DataGridView> EncontrarGrelhas(Control raiz)
    {
        var grelhas = new List<DataGridView>();
        Recolher(raiz, grelhas);
        return grelhas;
    }

    private static void Recolher(Control raiz, List<DataGridView> grelhas)
    {
        // Acumula as grelhas encontradas nos descendentes do controlo fornecido.
        foreach (Control controlo in raiz.Controls)
        {
            if (controlo is DataGridView grelha) grelhas.Add(grelha);
            Recolher(controlo, grelhas);
        }
    }

    private static List<T> EncontrarControlo<T>(Control raiz) where T : Control
    {
        var lista = new List<T>();
        RecolherControlo(raiz, lista);
        return lista;
    }

    private static void RecolherControlo<T>(Control raiz, List<T> lista) where T : Control
    {
        // Recolhe controlos do tipo pedido ao longo de toda a árvore visual.
        foreach (Control controlo in raiz.Controls)
        {
            if (controlo is T direto) lista.Add(direto);
            RecolherControlo(controlo, lista);
        }
    }
}
