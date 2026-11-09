using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;
using TechRepair.Services;

namespace TechRepair.Testes;

/// <summary>
/// Suite de testes automatizados sobre a base de dados real (SQLite).
/// Cada teste corre contra uma base de dados nova, criada em pasta temporaria.
/// </summary>
public static class SuiteTestes
{
    private static readonly List<string> FicheirosCriados = new();

    /// <summary>Cria um contexto de aplicacao com uma base de dados nova e vazia.</summary>
    public static ContextoAplicacao CriarContexto()
    {
        // Cria um ficheiro SQLite único por teste para impedir dependências entre casos.
        string pasta = Path.Combine(Path.GetTempPath(), "TechRepairTestes");
        Directory.CreateDirectory(pasta);
        string caminho = Path.Combine(pasta, $"test_{Guid.NewGuid():N}.db");
        FicheirosCriados.Add(caminho);

        var baseDados = new DatabaseContext(caminho);
        DbInitializer.Inicializar(baseDados);
        return new ContextoAplicacao(baseDados);
    }

    /// <summary>Elimina todos os ficheiros de base de dados usados nos testes.</summary>
    public static void Limpar()
    {
        // Apaga os ficheiros temporários no fim da suite, tolerando bloqueios do sistema.
        foreach (string ficheiro in FicheirosCriados)
        {
            try
            {
                if (File.Exists(ficheiro)) File.Delete(ficheiro);
            }
            catch (IOException)
            {
                // Ignorado: ficheiro ainda bloqueado pelo sistema.
            }
        }
        FicheirosCriados.Clear();
    }

    /// <summary>Constrói a suite completa.</summary>
    public static List<CasoTeste> Casos()
    {
        // Descreve os cenários funcionais de persistência, validação, relatórios e integração.
        return new List<CasoTeste>
        {
            new("01. Cria a base de dados e todas as tabelas automaticamente",
                () => TesteCriacaoBaseDados()),
            new("02. Cria um cliente e confirma a persistencia",
                () => TesteCriarCliente()),
            new("03. Edita os dados de um cliente",
                () => TesteEditarCliente()),
            new("04. Pesquisa clientes por nome, NIF, telefone e email",
                () => TestePesquisarCliente()),
            new("05. Cria um equipamento associado a um cliente valido",
                () => TesteCriarEquipamento()),
            new("06. Recusa equipamento sem cliente ou com numero de serie duplicado",
                () => TesteValidacaoEquipamento()),
            new("07. Cria um tecnico e consulta a lista",
                () => TesteCriarTecnico()),
            new("08. Desativa um tecnico: some das atribuicoes novas mas fica no historico",
                () => TesteDesativarTecnico()),
            new("09. Abre uma reparacao e mostra automaticamente o cliente do equipamento",
                () => TesteAbrirReparacao()),
            new("10. Atribui um tecnico a uma reparacao",
                () => TesteAtribuirTecnico()),
            new("11. Regista varias intervencoes numa reparacao",
                () => TesteRegistarIntervencoes()),
            new("12. Calcula corretamente o custo de cada intervencao e o total da reparacao",
                () => TesteCalculoCustos()),
            new("13. Atualiza o total da reparacao apos editar e eliminar intervencoes",
                () => TesteAtualizacaoTotal()),
            new("14. Altera o estado da reparacao e regista a data de conclusao",
                () => TesteAlterarEstado()),
            new("15. Limpa a data de conclusao quando a reparacao deixa de estar concluida",
                () => TesteLimparDataConclusao()),
            new("16. Regista a passagem para 'Entregue ao cliente'",
                () => TesteEstadoEntregue()),
            new("17. Pesquisa reparacoes por cliente, estado e tecnico, combinando filtros",
                () => TestePesquisarReparacoes()),
            new("18. Consulta o historico de reparacoes de um equipamento",
                () => TesteHistoricoEquipamento()),
            new("19. Mantem os dados apos fechar e reabrir a base de dados",
                () => TestePersistencia()),
            new("20. Rejeita campos vazios e valores invalidos nos formularios",
                () => TesteValidacoesCampos()),
            new("21. Impede referencias a registos inexistentes (integridade referencial)",
                () => TesteIntegridadeReferencial()),
            new("22. Impede a eliminacao silenciosa de registos com historico",
                () => TesteEliminacaoComHistorico()),
            new("23. Remove em cascata as intervencoes ao eliminar a reparacao (transacao)",
                () => TesteEliminacaoEmCascata()),
            new("24. Calcula a contagem de reparacoes por estado e o valor total",
                () => TesteRelatorios()),
            new("25. Exporta os resultados para CSV compativel com o Excel",
                () => TesteExportacaoCsv()),
            new("26. Insere os dados de demonstracao sem duplicar na segunda execucao",
                () => TesteDadosDemonstracao()),
            new("27. Calcula os indicadores do painel a partir dos dados reais",
                () => TesteIndicadores()),
            new("28. Grava e le todos os campos de um cliente sem perda de dados",
                () => TesteIdempotenciaGuardar())
        };
    }

    // ------------------------------------------------------------------
    // Implementacao dos casos de teste
    // ------------------------------------------------------------------

    private static void TesteCriacaoBaseDados()
    {
        // Confirma a criação física da base de dados e das tabelas do esquema.
        ContextoAplicacao contexto = CriarContexto();

        List<string> tabelas = DbInitializer.ListarTabelas(contexto.BaseDados);
        Assercao.Contem(string.Join(",", tabelas), "Clientes", "A tabela Clientes foi criada");
        Assercao.Contem(string.Join(",", tabelas), "Equipamentos", "A tabela Equipamentos foi criada");
        Assercao.Contem(string.Join(",", tabelas), "Tecnicos", "A tabela Tecnicos foi criada");
        Assercao.Contem(string.Join(",", tabelas), "Reparacoes", "A tabela Reparacoes foi criada");
        Assercao.Contem(string.Join(",", tabelas), "Intervencoes", "A tabela Intervencoes foi criada");

        // A base de dados foi criada fisicamente no disco.
        Assercao.Verdadeiro(File.Exists(contexto.BaseDados.DatabasePath),
            "O ficheiro techrepair.db foi criado no disco");
    }

    private static void TesteCriarCliente()
    {
        // Verifica a criação de um cliente e a persistência dos campos principais.
        ContextoAplicacao contexto = CriarContexto();

        var cliente = new Cliente
        {
            Nome = "Maria Silva",
            Nif = "123456789",
            Telefone = "912345678",
            Email = "maria.silva@empresa.pt",
            Morada = "Rua do Norte, 10 - Lisboa"
        };

        ResultadoOperacao resultado = contexto.Clientes.Guardar(cliente);
        Assercao.Verdadeiro(resultado.Sucesso, $"O cliente foi criado: {resultado.Mensagem}");
        Assercao.Diferente(0, resultado.Id, "O identificador do cliente foi gerado automaticamente");

        List<Cliente> clientes = contexto.Clientes.Listar();
        Assercao.Igual(1, clientes.Count, "A listagem devolve 1 cliente");
        Assercao.Igual("Maria Silva", clientes[0].Nome, "O nome foi gravado corretamente");
        Assercao.Igual("maria.silva@empresa.pt", clientes[0].Email, "O email foi gravado corretamente");
        Assercao.Igual(DateTime.Today, clientes[0].DataRegisto.Date, "A data de registo foi assumida como hoje");
    }

    private static void TesteEditarCliente()
    {
        // Confirma que guardar um cliente existente atualiza o registo sem duplicação.
        ContextoAplicacao contexto = CriarContexto();

        ResultadoOperacao criacao = contexto.Clientes.Guardar(new Cliente { Nome = "Nome Antigo" });
        Assercao.Verdadeiro(criacao.Sucesso, "Cliente criado");

        Cliente? cliente = contexto.Clientes.Obter(criacao.Id!.Value);
        Assercao.NaoNulo(cliente, "O cliente foi lido da base de dados");

        cliente!.Nome = "Nome Novo";
        cliente.Email = "novo@empresa.pt";
        ResultadoOperacao alteracao = contexto.Clientes.Guardar(cliente);
        Assercao.Verdadeiro(alteracao.Sucesso, "O cliente foi atualizado");

        Cliente? depois = contexto.Clientes.Obter(criacao.Id!.Value);
        Assercao.Igual("Nome Novo", depois!.Nome, "O nome foi atualizado");
        Assercao.Igual("novo@empresa.pt", depois.Email, "O email foi atualizado");
        Assercao.Igual(1, contexto.Clientes.Listar().Count, "Nao foi criado um registo duplicado");
    }

    private static void TestePesquisarCliente()
    {
        // Valida a pesquisa de clientes pelos campos de identificação e contacto.
        ContextoAplicacao contexto = CriarContexto();

        contexto.Clientes.Guardar(new Cliente
        {
            Nome = "Joao Pereira", Nif = "123456789", Telefone = "911111111", Email = "joao@empresa.pt"
        });
        contexto.Clientes.Guardar(new Cliente
        {
            Nome = "Ana Costa", Nif = "234567899", Telefone = "922222222", Email = "ana@empresa.pt"
        });

        Assercao.Igual(1, contexto.Clientes.Listar("Joao").Count, "Pesquisa por nome");
        Assercao.Igual(1, contexto.Clientes.Listar("123456789").Count, "Pesquisa por NIF");
        Assercao.Igual(1, contexto.Clientes.Listar("911111111").Count, "Pesquisa por telefone");
        Assercao.Igual(1, contexto.Clientes.Listar("ana@empresa.pt").Count, "Pesquisa por email");
        Assercao.Igual(2, contexto.Clientes.Listar().Count, "Sem pesquisa devolve todos");
        Assercao.Igual(0, contexto.Clientes.Listar("Inexistente").Count, "Pesquisa sem resultados");

        // Um NIF com digito de controlo invalido e recusado.
        Assercao.Falso(contexto.Clientes.Guardar(new Cliente { Nome = "Nif Errado", Nif = "234567891" }).Sucesso,
            "Cliente com NIF invalido e recusado");
    }

    private static void TesteCriarEquipamento()
    {
        // Verifica a criação de equipamento e a associação ao nome do cliente.
        ContextoAplicacao contexto = CriarContexto();
        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente Teste" });

        var equipamento = new Equipamento
        {
            IdCliente = cliente.Id!.Value,
            TipoEquipamento = "Computador portátil",
            Marca = "Lenovo",
            Modelo = "ThinkPad T480",
            NumeroSerie = "SN-TEST-001",
            Descricao = "Equipamento de teste"
        };

        ResultadoOperacao resultado = contexto.Equipamentos.Guardar(equipamento);
        Assercao.Verdadeiro(resultado.Sucesso, $"O equipamento foi criado: {resultado.Mensagem}");

        List<Equipamento> lista = contexto.Equipamentos.Listar();
        Assercao.Igual(1, lista.Count, "A listagem devolve 1 equipamento");
        Assercao.Igual("Cliente Teste", lista[0].NomeCliente, "O cliente proprietario e obtido por JOIN");
        Assercao.Igual("Lenovo", lista[0].Marca, "A marca foi gravada");
    }

    private static void TesteValidacaoEquipamento()
    {
        // Confirma que são rejeitados equipamentos sem dados obrigatórios ou com série duplicada.
        ContextoAplicacao contexto = CriarContexto();
        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente Teste" });

        ResultadoOperacao semCliente = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = 0, TipoEquipamento = "Monitor", Marca = "Dell"
        });
        Assercao.Falso(semCliente.Sucesso, "Equipamento sem cliente e recusado");
        Assercao.Contem(semCliente.Mensagem, "cliente", "A mensagem explica a ausencia de cliente");

        ResultadoOperacao semMarca = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value, TipoEquipamento = "Monitor", Marca = "  "
        });
        Assercao.Falso(semMarca.Sucesso, "Equipamento sem marca e recusado");

        contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value, TipoEquipamento = "Monitor", Marca = "Dell", NumeroSerie = "DUP-1"
        });

        ResultadoOperacao duplicado = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value, TipoEquipamento = "Monitor", Marca = "HP", NumeroSerie = "DUP-1"
        });
        Assercao.Falso(duplicado.Sucesso, "Numero de serie duplicado e recusado");
        Assercao.Contem(duplicado.Mensagem, "serie", "A mensagem identifica o numero de serie");
    }

    private static void TesteCriarTecnico()
    {
        // Verifica a gravação, listagem e pesquisa de um técnico ativo.
        ContextoAplicacao contexto = CriarContexto();

        ResultadoOperacao resultado = contexto.Tecnicos.Guardar(new Tecnico
        {
            Nome = "Luis Teixeira",
            Telefone = "961234567",
            Email = "luis@techrepair.pt",
            Especialidade = "Hardware",
            Ativo = true
        });

        Assercao.Verdadeiro(resultado.Sucesso, $"O tecnico foi criado: {resultado.Mensagem}");
        Assercao.Igual(1, contexto.Tecnicos.Listar().Count, "A listagem devolve 1 tecnico");
        Assercao.Igual(1, contexto.Tecnicos.Listar(somenteAtivos: true).Count, "O tecnico ativo e listado");
        Assercao.Igual(1, contexto.Tecnicos.Listar("Hardware").Count, "Pesquisa por especialidade");
    }

    private static void TesteDesativarTecnico()
    {
        // Garante que a desativação preserva o histórico e impede novas atribuições.
        ContextoAplicacao contexto = CriarContexto();

        ResultadoOperacao tecnico = contexto.Tecnicos.Guardar(new Tecnico
        {
            Nome = "Tecnico Inativo", Ativo = true
        });
        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente" });
        ResultadoOperacao equipamento = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value, TipoEquipamento = "PC", Marca = "Asus"
        });

        // Fluxo natural: a reparacao e aberta com o tecnico ainda ativo.
        ResultadoOperacao reparacao = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipamento.Id!.Value,
            IdTecnico = tecnico.Id,
            DataEntrada = DateTime.Today.AddDays(-5),
            DescricaoAvaria = "Avaria historica"
        });
        Assercao.Verdadeiro(reparacao.Sucesso, "A reparacao foi registada com o tecnico ativo");

        // Desativacao do tecnico: o historico anterior mantem a identificacao.
        ResultadoOperacao desativar = contexto.Tecnicos.DefinirAtivo(tecnico.Id!.Value, false);
        Assercao.Verdadeiro(desativar.Sucesso, "O tecnico foi desativado");

        Assercao.Igual(0, contexto.Tecnicos.Listar(somenteAtivos: true).Count,
            "O tecnico desativado nao aparece nas atribuicoes novas");
        Assercao.Igual(1, contexto.Tecnicos.Listar().Count,
            "O tecnico desativado continua visivel na listagem geral");

        Reparacao? consultada = contexto.Reparacoes.Obter(reparacao.Id!.Value);
        Assercao.Igual("Tecnico Inativo", consultada!.NomeTecnico,
            "O tecnico desativado continua identificado no historico");

        // Nao e possivel atribuir um tecnico desativado a uma nova reparacao.
        ResultadoOperacao novaReparacao = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipamento.Id!.Value,
            IdTecnico = tecnico.Id,
            DataEntrada = DateTime.Today,
            DescricaoAvaria = "Avaria nova"
        });
        Assercao.Falso(novaReparacao.Sucesso, "Um tecnico desativado nao recebe novas atribuicoes");

        // A reatribuicao forcada tambem e recusada.
        ResultadoOperacao atribuicaoForcada = contexto.Reparacoes.AtribuirTecnico(reparacao.Id!.Value, tecnico.Id);
        Assercao.Falso(atribuicaoForcada.Sucesso,
            "Nao e possivel forcar a atribuicao a um tecnico desativado");
    }

    private static void TesteAbrirReparacao()
    {
        // Confirma a abertura da reparação com dados derivados do equipamento associado.
        ContextoAplicacao contexto = CriarContexto();

        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente Reparacao" });
        ResultadoOperacao equipamento = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value, TipoEquipamento = "Servidor", Marca = "Dell", Modelo = "PowerEdge"
        });

        ResultadoOperacao reparacao = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipamento.Id!.Value,
            DataEntrada = DateTime.Today,
            DescricaoAvaria = "Servidor nao arranca apos corte de energia."
        });

        Assercao.Verdadeiro(reparacao.Sucesso, $"A reparacao foi aberta: {reparacao.Mensagem}");
        Assercao.Nulo(reparacao.Id == 0 ? "id" : null, "O identificador foi gerado");

        Reparacao? consultada = contexto.Reparacoes.Obter(reparacao.Id!.Value);
        Assercao.Igual("Cliente Reparacao", consultada!.NomeCliente, "O cliente e apresentado automaticamente");
        Assercao.Contem(consultada.EquipamentoDescricao, "Dell", "O equipamento e apresentado");
        Assercao.Igual(EstadoReparacao.AguardarDiagnostico, consultada.Estado, "O estado inicial e 'A aguardar diagnóstico'");
        Assercao.Nulo(consultada.DataConclusao, "Nao existe data de conclusao numa reparacao nova");
        Assercao.Contem(consultada.Numero, "REP-", "O numero da reparacao e apresentado");
    }

    private static void TesteAtribuirTecnico()
    {
        // Verifica a atribuição posterior de um técnico a uma reparação existente.
        ContextoAplicacao contexto = CriarContexto();

        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente" });
        ResultadoOperacao equipamento = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value, TipoEquipamento = "PC", Marca = "HP"
        });
        ResultadoOperacao reparacao = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipamento.Id!.Value, DataEntrada = DateTime.Today, DescricaoAvaria = "Avaria"
        });

        Reparacao? antes = contexto.Reparacoes.Obter(reparacao.Id!.Value);
        Assercao.Igual("Por atribuir", antes!.TecnicoTexto, "Inicialmente a reparacao esta por atribuir");

        ResultadoOperacao tecnico = contexto.Tecnicos.Guardar(new Tecnico { Nome = "Tecnico Atribuido" });
        ResultadoOperacao atribuicao = contexto.Reparacoes.AtribuirTecnico(reparacao.Id!.Value, tecnico.Id);
        Assercao.Verdadeiro(atribuicao.Sucesso, "O tecnico foi atribuido");

        Reparacao? depois = contexto.Reparacoes.Obter(reparacao.Id!.Value);
        Assercao.Igual("Tecnico Atribuido", depois!.TecnicoTexto, "O tecnico aparece na reparacao");
    }

    private static void TesteRegistarIntervencoes()
    {
        // Confirma que várias intervenções podem ser associadas à mesma reparação.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        ResultadoOperacao i1 = base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao,
            DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Substituicao do disco HDD por SSD",
            PecasUtilizadas = "SSD 500 GB",
            TempoTrabalhoHoras = 1.5,
            CustoPecas = 75.00m,
            CustoMaoObra = 40.00m
        });
        ResultadoOperacao i2 = base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao,
            DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Reinstalacao do sistema operativo",
            PecasUtilizadas = null,
            TempoTrabalhoHoras = 2.0,
            CustoPecas = 0m,
            CustoMaoObra = 50.00m
        });

        Assercao.Verdadeiro(i1.Sucesso, $"Primeira intervencao registada: {i1.Mensagem}");
        Assercao.Verdadeiro(i2.Sucesso, $"Segunda intervencao registada: {i2.Mensagem}");

        List<Intervencao> intervencoes = base1.Contexto.Intervencoes.Listar(base1.IdReparacao);
        Assercao.Igual(2, intervencoes.Count, "A reparacao tem 2 intervencoes");
    }

    private static void TesteCalculoCustos()
    {
        // Valida os custos individuais e a soma das intervenções da reparação.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Troca de memoria RAM", PecasUtilizadas = "2x 8 GB DDR4",
            TempoTrabalhoHoras = 0.5, CustoPecas = 42.30m, CustoMaoObra = 25.00m
        });
        base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Limpeza e teste de impressao", PecasUtilizadas = "Toner compativel",
            TempoTrabalhoHoras = 1.0, CustoPecas = 30.00m, CustoMaoObra = 30.00m
        });

        decimal total = base1.Contexto.Intervencoes.CalcularTotalReparacao(base1.IdReparacao);
        Assercao.Igual(127.30m, total, "O total da reparacao e a soma dos custos das intervencoes");

        Reparacao? reparacao = base1.Contexto.Reparacoes.Obter(base1.IdReparacao);
        Assercao.Igual(127.30m, reparacao!.CustoTotal, "A listagem mostra o mesmo total");
        Assercao.Igual(2, reparacao.TotalIntervencoes, "A listagem mostra o numero de intervencoes");

        // Custo de uma intervencao = pecas + mao de obra.
        List<Intervencao> intervencoes = base1.Contexto.Intervencoes.Listar(base1.IdReparacao);
        Assercao.Igual(67.30m, intervencoes[0].CustoTotal, "Custo da primeira intervencao");
        Assercao.Igual(60.00m, intervencoes[1].CustoTotal, "Custo da segunda intervencao");
    }

    private static void TesteAtualizacaoTotal()
    {
        // Confirma que o total é recalculado após editar ou eliminar uma intervenção.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        ResultadoOperacao criacao = base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Intervencao inicial", TempoTrabalhoHoras = 1,
            CustoPecas = 100m, CustoMaoObra = 50m
        });
        Assercao.Igual(150m, base1.Contexto.Intervencoes.CalcularTotalReparacao(base1.IdReparacao), "Total inicial");

        Intervencao? intervencao = base1.Contexto.Intervencoes.Obter(criacao.Id!.Value);
        intervencao!.CustoPecas = 200m;
        base1.Contexto.Intervencoes.Guardar(intervencao);
        Assercao.Igual(250m, base1.Contexto.Intervencoes.CalcularTotalReparacao(base1.IdReparacao),
            "O total e atualizado apos editar a intervencao");

        base1.Contexto.Intervencoes.Eliminar(criacao.Id!.Value);
        Assercao.Igual(0m, base1.Contexto.Intervencoes.CalcularTotalReparacao(base1.IdReparacao),
            "O total e atualizado apos eliminar a intervencao");
    }

    private static void TesteAlterarEstado()
    {
        // Verifica a transição para concluída e o registo da respetiva data.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        ResultadoOperacao alteracao = contexto.Reparacoes.AlterarEstado(base1.IdReparacao, EstadoReparacao.Concluida);
        Assercao.Verdadeiro(alteracao.Sucesso, $"O estado foi alterado: {alteracao.Mensagem}");

        Reparacao? reparacao = contexto.Reparacoes.Obter(base1.IdReparacao);
        Assercao.Igual(EstadoReparacao.Concluida, reparacao!.Estado, "O estado e 'Concluída'");
        Assercao.NaoNulo(reparacao.DataConclusao, "A data de conclusao foi registada");
        Assercao.Igual(DateTime.Today, reparacao.DataConclusao!.Value.Date, "A data de conclusao e hoje");
    }

    private static void TesteLimparDataConclusao()
    {
        // Confirma que reabrir uma reparação remove a data de conclusão anterior.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        contexto.Reparacoes.AlterarEstado(base1.IdReparacao, EstadoReparacao.Concluida);
        Assercao.NaoNulo(contexto.Reparacoes.Obter(base1.IdReparacao)!.DataConclusao, "Existe data de conclusao");

        ResultadoOperacao reabertura = contexto.Reparacoes.AlterarEstado(base1.IdReparacao, EstadoReparacao.EmReparacao);
        Assercao.Verdadeiro(reabertura.Sucesso, "A reparacao voltou ao estado 'Em reparação'");

        Reparacao? reparacao = contexto.Reparacoes.Obter(base1.IdReparacao);
        Assercao.Nulo(reparacao!.DataConclusao, "A data de conclusao foi limpa");
        Assercao.Igual(EstadoReparacao.EmReparacao, reparacao.Estado, "O estado foi atualizado");
    }

    private static void TesteEstadoEntregue()
    {
        // Verifica a transição de concluída para entregue sem perder a data de conclusão.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        contexto.Reparacoes.AlterarEstado(base1.IdReparacao, EstadoReparacao.Concluida);
        ResultadoOperacao entrega = contexto.Reparacoes.AlterarEstado(base1.IdReparacao, EstadoReparacao.EntregueAoCliente);
        Assercao.Verdadeiro(entrega.Sucesso, "A passagem para 'Entregue ao cliente' foi registada");

        Reparacao? reparacao = contexto.Reparacoes.Obter(base1.IdReparacao);
        Assercao.Igual(EstadoReparacao.EntregueAoCliente, reparacao!.Estado, "O estado e 'Entregue ao cliente'");
        Assercao.Igual("Entregue ao cliente", reparacao.EstadoTexto, "O texto do estado corresponde ao exigido");
        Assercao.NaoNulo(reparacao.DataConclusao, "A data de conclusao mantem-se registada");
    }

    private static void TestePesquisarReparacoes()
    {
        // Exercita filtros independentes e combinados sobre cliente, estado, técnico, texto e datas.
        ContextoAplicacao contexto = CriarContexto();

        ResultadoOperacao clienteA = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente Alfa" });
        ResultadoOperacao clienteB = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente Beta" });

        ResultadoOperacao equipA = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = clienteA.Id!.Value, TipoEquipamento = "PC", Marca = "Dell", Modelo = "OptiPlex"
        });
        ResultadoOperacao equipB = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = clienteB.Id!.Value, TipoEquipamento = "Impressora", Marca = "Canon"
        });

        ResultadoOperacao tecnico = contexto.Tecnicos.Guardar(new Tecnico { Nome = "Tecnico Um" });

        ResultadoOperacao repA = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipA.Id!.Value, IdTecnico = tecnico.Id,
            DataEntrada = DateTime.Today.AddDays(-10), DescricaoAvaria = "Nao arranca"
        });
        ResultadoOperacao repB = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipB.Id!.Value,
            DataEntrada = DateTime.Today.AddDays(-2), DescricaoAvaria = "Nao imprime"
        });

        contexto.Reparacoes.AlterarEstado(repB.Id!.Value, EstadoReparacao.Concluida);

        // Pesquisa por cliente
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao { ClienteId = clienteA.Id }).Count,
            "Pesquisa por cliente");
        Assercao.Igual(2, contexto.Reparacoes.Listar().Count, "Listagem sem filtros");

        // Pesquisa por estado
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao { Estado = EstadoReparacao.Concluida }).Count,
            "Pesquisa por estado");
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao { Estado = EstadoReparacao.AguardarDiagnostico }).Count,
            "Pesquisa por estado 'A aguardar diagnóstico'");

        // Pesquisa por tecnico
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao { TecnicoId = tecnico.Id }).Count,
            "Pesquisa por tecnico");

        // Pesquisa por numero da reparacao
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao { Texto = repA.Id!.Value.ToString() }).Count,
            "Pesquisa por numero de reparacao");
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao { Texto = "REP-" + repA.Id.Value.ToString("0000") }).Count,
            "Pesquisa por numero no formato REP-0000");

        // Filtro por intervalo de datas
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao
        {
            DataDe = DateTime.Today.AddDays(-5),
            DataAte = DateTime.Today
        }).Count, "Filtro por intervalo de datas");

        // Combinacao de filtros
        Assercao.Igual(1, contexto.Reparacoes.Listar(new FiltroReparacao
        {
            ClienteId = clienteA.Id,
            Estado = EstadoReparacao.AguardarDiagnostico,
            TecnicoId = tecnico.Id
        }).Count, "Combinacao de filtros (cliente + estado + tecnico)");

        Assercao.Igual(0, contexto.Reparacoes.Listar(new FiltroReparacao
        {
            ClienteId = clienteA.Id,
            Estado = EstadoReparacao.Concluida
        }).Count, "Combinacao de filtros sem resultados");
    }

    private static void TesteHistoricoEquipamento()
    {
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        // Confirma que o histórico e o filtro devolvem as reparações do equipamento.
        base1.Contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = base1.IdEquipamento, DataEntrada = DateTime.Today.AddDays(-20),
            DescricaoAvaria = "Primeira avaria"
        });
        base1.Contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = base1.IdEquipamento, DataEntrada = DateTime.Today.AddDays(-5),
            DescricaoAvaria = "Segunda avaria"
        });

        List<Reparacao> historico = base1.Contexto.Equipamentos.Historico(base1.IdEquipamento);
        Assercao.Igual(3, historico.Count, "O historico do equipamento tem 3 reparacoes (1 inicial + 2 registadas)");
        Assercao.Igual(3, base1.Contexto.Reparacoes.Listar(new FiltroReparacao { EquipamentoId = base1.IdEquipamento }).Count,
            "O filtro por equipamento devolve as 3 reparacoes do equipamento");
        Assercao.Igual(0, base1.Contexto.Reparacoes.Listar(new FiltroReparacao { EquipamentoId = 9999 }).Count,
            "O filtro por equipamento inexistente nao devolve resultados");
    }

    private static void TestePersistencia()
    {
        // Verifica que os dados continuam disponíveis após criar um novo contexto de ligação.
        ContextoAplicacao contexto = CriarContexto();
        string caminho = contexto.BaseDados.DatabasePath;

        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente
        {
            Nome = "Cliente Persistente", Email = "persistente@empresa.pt"
        });

        // Simula o fecho e a reabertura da aplicacao.
        ContextoAplicacao reaberto = new(new DatabaseContext(caminho));
        Cliente? lido = reaberto.Clientes.Obter(cliente.Id!.Value);

        Assercao.NaoNulo(lido, "O cliente continua na base de dados apos reabrir a aplicacao");
        Assercao.Igual("Cliente Persistente", lido!.Nome, "O nome foi preservado");
        Assercao.Igual("persistente@empresa.pt", lido.Email, "O email foi preservado");
    }

    private static void TesteValidacoesCampos()
    {
        ContextoAplicacao contexto = CriarContexto();

        // Exercita a rejeição de campos obrigatórios ausentes e valores fora dos limites.
        Assercao.Falso(contexto.Clientes.Guardar(new Cliente { Nome = "  " }).Sucesso,
            "Cliente sem nome e recusado");
        Assercao.Falso(contexto.Clientes.Guardar(new Cliente { Nome = "X", Email = "email-invalido" }).Sucesso,
            "Cliente com email invalido e recusado");
        Assercao.Falso(contexto.Clientes.Guardar(new Cliente { Nome = "X", Nif = "12345" }).Sucesso,
            "Cliente com NIF invalido e recusado");

        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente" });
        ResultadoOperacao equipamento = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value, TipoEquipamento = "PC", Marca = "HP"
        });

        Assercao.Falso(contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipamento.Id!.Value, DataEntrada = DateTime.Today, DescricaoAvaria = "  "
        }).Sucesso, "Reparacao sem descricao da avaria e recusada");

        ResultadoOperacao reparacao = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipamento.Id!.Value, DataEntrada = DateTime.Today, DescricaoAvaria = "Avaria"
        });

        Assercao.Falso(contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = reparacao.Id!.Value, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Trabalho", TempoTrabalhoHoras = -1, CustoPecas = 10m, CustoMaoObra = 5m
        }).Sucesso, "Intervencao com tempo negativo e recusada");

        Assercao.Falso(contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = reparacao.Id!.Value, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Trabalho", TempoTrabalhoHoras = 1, CustoPecas = -10m, CustoMaoObra = 5m
        }).Sucesso, "Intervencao com custo de pecas negativo e recusada");

        Assercao.Falso(contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = reparacao.Id!.Value, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Trabalho", TempoTrabalhoHoras = 1, CustoPecas = 10m, CustoMaoObra = -5m
        }).Sucesso, "Intervencao com custo de mao de obra negativo e recusada");

        Assercao.Falso(contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = reparacao.Id!.Value, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "  ", TempoTrabalhoHoras = 1, CustoPecas = 10m, CustoMaoObra = 5m
        }).Sucesso, "Intervencao sem descricao do trabalho e recusada");
    }

    private static void TesteIntegridadeReferencial()
    {
        // Confirma que tanto o SQLite como a camada de serviço rejeitam referências inexistentes.
        ContextoAplicacao contexto = CriarContexto();

        // Insercao direta de uma reparacao com equipamento inexistente.
        Assercao.Lanca<SqliteException>(() =>
        {
            using SqliteConnection ligacao = contexto.BaseDados.OpenConnection();
            using SqliteCommand comando = ligacao.CreateCommand();
            comando.CommandText = @"
                INSERT INTO Reparacoes (IdEquipamento, DataEntrada, DescricaoAvaria, Estado)
                VALUES (99999, '2026-01-01', 'Teste', 'A aguardar diagnóstico');";
            comando.ExecuteNonQuery();
        }, "A base de dados rejeita uma reparacao com equipamento inexistente");

        // Insercao direta de um equipamento com cliente inexistente.
        Assercao.Lanca<SqliteException>(() =>
        {
            using SqliteConnection ligacao = contexto.BaseDados.OpenConnection();
            using SqliteCommand comando = ligacao.CreateCommand();
            comando.CommandText = @"
                INSERT INTO Equipamentos (IdCliente, TipoEquipamento, Marca)
                VALUES (99999, 'PC', 'HP');";
            comando.ExecuteNonQuery();
        }, "A base de dados rejeita um equipamento com cliente inexistente");

        // A camada de servico tambem recusa referencias inexistentes.
        Assercao.Falso(contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = 99999, TipoEquipamento = "PC", Marca = "HP"
        }).Sucesso, "O servico recusa um cliente inexistente");
    }

    private static void TesteEliminacaoComHistorico()
    {
        // Verifica que o histórico protege registos associados e que dados sem histórico podem ser removidos.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        ResultadoOperacao eliminarCliente = base1.Contexto.Clientes.Eliminar(base1.IdCliente);
        Assercao.Falso(eliminarCliente.Sucesso, "O cliente com historico nao pode ser eliminado");
        Assercao.Contem(eliminarCliente.Mensagem, "equipamento", "A mensagem explica o motivo do bloqueio");
        Assercao.NaoNulo(base1.Contexto.Clientes.Obter(base1.IdCliente), "O cliente continua na base de dados");

        ResultadoOperacao eliminarEquipamento = base1.Contexto.Equipamentos.Eliminar(base1.IdEquipamento);
        Assercao.Falso(eliminarEquipamento.Sucesso, "O equipamento com reparacoes nao pode ser eliminado");

        ResultadoOperacao tecnico = base1.Contexto.Tecnicos.Guardar(new Tecnico { Nome = "Tecnico com reparacoes" });
        base1.Contexto.Reparacoes.AtribuirTecnico(base1.IdReparacao, tecnico.Id);
        ResultadoOperacao eliminarTecnico = base1.Contexto.Tecnicos.Eliminar(tecnico.Id!.Value);
        Assercao.Falso(eliminarTecnico.Sucesso, "O tecnico com reparacoes atribuidas nao pode ser eliminado");
        Assercao.Contem(eliminarTecnico.Mensagem, "desativacao", "A mensagem sugere a desativacao");

        // Sem historico, a eliminacao e permitida.
        ResultadoOperacao equipSemHistorico = base1.Contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = base1.IdCliente, TipoEquipamento = "Teclado", Marca = "Logitech"
        });
        ResultadoOperacao eliminacaoOk = base1.Contexto.Equipamentos.Eliminar(equipSemHistorico.Id!.Value);
        Assercao.Verdadeiro(eliminacaoOk.Sucesso, "Um equipamento sem historico pode ser eliminado");
    }

    private static void TesteEliminacaoEmCascata()
    {
        // Confirma que remover uma reparação elimina as intervenções dependentes.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Intervencao 1", TempoTrabalhoHoras = 1, CustoPecas = 10m, CustoMaoObra = 10m
        });
        base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Intervencao 2", TempoTrabalhoHoras = 1, CustoPecas = 20m, CustoMaoObra = 20m
        });
        Assercao.Igual(2, base1.Contexto.Intervencoes.Listar(base1.IdReparacao).Count, "Existem 2 intervencoes");

        ResultadoOperacao eliminacao = base1.Contexto.Reparacoes.Eliminar(base1.IdReparacao);
        Assercao.Verdadeiro(eliminacao.Sucesso, "A reparacao foi eliminada");
        Assercao.Igual(0, base1.Contexto.Intervencoes.Listar(base1.IdReparacao).Count,
            "As intervencoes foram removidas na mesma transacao");
        Assercao.Nulo(base1.Contexto.Reparacoes.Obter(base1.IdReparacao), "A reparacao nao existe mais");
    }

    private static void TesteRelatorios()
    {
        // Verifica totais e agrupamentos de reparações por estado e técnico.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Trabalho", TempoTrabalhoHoras = 1, CustoPecas = 100m, CustoMaoObra = 50m
        });
        base1.Contexto.Reparacoes.AlterarEstado(base1.IdReparacao, EstadoReparacao.Concluida);

        List<ContagemPorEstado> contagem = base1.Contexto.Relatorios.ContagemPorEstado();
        Assercao.Igual(5, contagem.Count, "Sao apresentados os 5 estados obrigatorios");

        ContagemPorEstado concluida = contagem.First(c => c.Estado == EstadoReparacao.Concluida);
        Assercao.Igual(1, concluida.Quantidade, "Uma reparacao concluida");
        Assercao.Igual(150m, concluida.ValorTotal, "O valor da reparacao concluida");

        Assercao.Igual(150m, base1.Contexto.Relatorios.ValorTotal(null, null), "O valor total de todas as reparacoes");
        Assercao.Igual(0m, base1.Contexto.Relatorios.ValorTotal(DateTime.Today.AddDays(-10), DateTime.Today.AddDays(-5)),
            "O valor total fora do intervalo de datas");

        ResultadoOperacao tecnico = base1.Contexto.Tecnicos.Guardar(new Tecnico { Nome = "Tecnico de Relatorio" });
        base1.Contexto.Reparacoes.AtribuirTecnico(base1.IdReparacao, tecnico.Id);

        List<(int IdTecnico, string Nome, int Reparacoes, decimal Valor)> porTecnico =
            base1.Contexto.Relatorios.ValorPorTecnico();
        Assercao.Verdadeiro(porTecnico.Count >= 1, "A listagem por tecnico devolve resultados");

        List<(int IdTecnico, string Nome, int Reparacoes, decimal Valor)> porTecnicoAtribuido =
            base1.Contexto.Relatorios.ValorPorTecnico();
        var linha = porTecnicoAtribuido.First(t => t.IdTecnico == tecnico.Id);
        Assercao.Igual(1, linha.Reparacoes, "O tecnico tem 1 reparacao atribuida");
        Assercao.Igual(150m, linha.Valor, "O valor atribuido ao tecnico e o total da reparacao");
    }

    private static void TesteExportacaoCsv()
    {
        // Valida conteúdo, separador e codificação do ficheiro exportado.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Trabalho", TempoTrabalhoHoras = 1, CustoPecas = 100m, CustoMaoObra = 50m
        });

        List<Reparacao> reparacoes = base1.Contexto.Reparacoes.Listar();
        string ficheiro = Path.Combine(Path.GetTempPath(), $"techrepair_teste_{Guid.NewGuid():N}.csv");
        try
        {
            base1.Contexto.Relatorios.ExportarReparacoesCsv(ficheiro, reparacoes);
            Assercao.Verdadeiro(File.Exists(ficheiro), "O ficheiro CSV foi criado");

            string conteudo = File.ReadAllText(ficheiro);
            Assercao.Contem(conteudo, "Nº Reparação", "O cabecalho contem os titulos das colunas");
            Assercao.Contem(conteudo, "150,00", "O valor total aparece formatado em euros");
            Assercao.Contem(conteudo, "REP-", "O numero da reparacao aparece no ficheiro");

            byte[] bytes = File.ReadAllBytes(ficheiro);
            bool temBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            Assercao.Verdadeiro(temBom, "O ficheiro tem marcador UTF-8 (BOM) para o Excel");
            Assercao.Contem(conteudo, ";", "O ficheiro usa ';' como separador (convencao do Excel em portugues)");
        }
        finally
        {
            if (File.Exists(ficheiro)) File.Delete(ficheiro);
        }
    }

    private static void TesteDadosDemonstracao()
    {
        // Confirma a carga inicial dos dados demonstrativos e a prevenção de duplicados.
        ContextoAplicacao contexto = CriarContexto();

        ResultadoOperacao primeira = contexto.DadosDemonstracao.Inserir();
        Assercao.Verdadeiro(primeira.Sucesso, $"Os dados de demonstracao foram inseridos: {primeira.Mensagem}");
        Assercao.Igual(3, contexto.Clientes.Listar().Count, "Foram criados 3 clientes");
        Assercao.Igual(4, contexto.Equipamentos.Listar().Count, "Foram criados 4 equipamentos");
        Assercao.Igual(3, contexto.Tecnicos.Listar().Count, "Foram criados 3 tecnicos");
        Assercao.Igual(4, contexto.Reparacoes.Listar().Count, "Foram criadas 4 reparacoes");

        int totalIntervencoes = contexto.Reparacoes.Listar().Sum(r => r.TotalIntervencoes);
        Assercao.Igual(4, totalIntervencoes, "Foram criadas 4 intervencoes");

        ResultadoOperacao segunda = contexto.DadosDemonstracao.Inserir();
        Assercao.Falso(segunda.Sucesso, "A segunda execucao e recusada para evitar duplicados");
        Assercao.Igual(3, contexto.Clientes.Listar().Count, "Nao foram criados clientes duplicados");
        Assercao.Igual(4, contexto.Reparacoes.Listar().Count, "Nao foram criadas reparacoes duplicadas");
    }

    private static void TesteIndicadores()
    {
        // Compara os indicadores do painel com os registos e custos preparados para o cenário.
        ContextoAplicacao contexto = CriarContexto();
        Cenario base1 = PrepararReparacao(contexto);

        // Compara os indicadores e a lista recente do painel com um cenário conhecido.
        base1.Contexto.Intervencoes.Guardar(new Intervencao
        {
            IdReparacao = base1.IdReparacao, DataIntervencao = DateTime.Today,
            DescricaoTrabalho = "Trabalho", TempoTrabalhoHoras = 1, CustoPecas = 80m, CustoMaoObra = 20m
        });

        IndicadoresPainel indicadores = base1.Contexto.Dashboard.ObterIndicadores();
        Assercao.Igual(1, indicadores.TotalClientes, "Total de clientes");
        Assercao.Igual(1, indicadores.TotalEquipamentos, "Total de equipamentos");
        Assercao.Igual(1, indicadores.ReparacoesEmCurso, "Reparacoes em curso");
        Assercao.Igual(0, indicadores.ReparacoesAguardarPecas, "Reparacoes a aguardar pecas");
        Assercao.Igual(0, indicadores.ReparacoesConcluidas, "Reparacoes concluidas");
        Assercao.Igual(100m, indicadores.ValorTotalReparacoes, "Valor total das reparacoes");

        List<Reparacao> recentes = base1.Contexto.Dashboard.ObterReparacoesRecentes(5);
        Assercao.Igual(1, recentes.Count, "A tabela das reparacoes mais recentes devolve a reparacao");
    }

    private static void TesteIdempotenciaGuardar()
    {
        // Verifica que a gravação e leitura preservam todos os campos do cliente.
        ContextoAplicacao contexto = CriarContexto();

        var original = new Cliente
        {
            Nome = "Cliente Completo",
            Nif = "123456789",
            Telefone = "912345678",
            Email = "completo@empresa.pt",
            Morada = "Rua A, 1 - Lisboa",
            DataRegisto = new DateTime(2026, 1, 15)
        };

        ResultadoOperacao criacao = contexto.Clientes.Guardar(original);
        Assercao.Verdadeiro(criacao.Sucesso, "Cliente gravado");

        Cliente? lido = contexto.Clientes.Obter(criacao.Id!.Value);
        Assercao.Igual("Cliente Completo", lido!.Nome, "Nome preservado");
        Assercao.Igual("123456789", lido.Nif, "NIF preservado");
        Assercao.Igual("912345678", lido.Telefone, "Telefone preservado");
        Assercao.Igual("completo@empresa.pt", lido.Email, "Email preservado");
        Assercao.Igual("Rua A, 1 - Lisboa", lido.Morada, "Morada preservada");
        Assercao.Igual(new DateTime(2026, 1, 15), lido.DataRegisto.Date, "Data de registo preservada");
    }

    // ------------------------------------------------------------------
    // Utilitarios
    // ------------------------------------------------------------------

    /// <summary>Cenario de teste com os identificadores dos registos criados.</summary>
    private sealed class Cenario
    {
        // Agrupa o contexto e os identificadores reutilizados pelos testes de reparação.
        public ContextoAplicacao Contexto { get; init; } = null!;
        public int IdReparacao { get; init; }
        public int IdEquipamento { get; init; }
        public int IdCliente { get; init; }
    }

    /// <summary>Cria um cliente, um equipamento e uma reparacao, devolvendo os identificadores.</summary>
    private static Cenario PrepararReparacao(ContextoAplicacao contexto)
    {
        // Monta a cadeia cliente-equipamento-reparação partilhada pelos testes relacionados.
        ResultadoOperacao cliente = contexto.Clientes.Guardar(new Cliente { Nome = "Cliente de Teste" });
        ResultadoOperacao equipamento = contexto.Equipamentos.Guardar(new Equipamento
        {
            IdCliente = cliente.Id!.Value,
            TipoEquipamento = "Computador de secretária",
            Marca = "HP",
            Modelo = "EliteDesk"
        });
        ResultadoOperacao reparacao = contexto.Reparacoes.Guardar(new Reparacao
        {
            IdEquipamento = equipamento.Id!.Value,
            DataEntrada = DateTime.Today,
            DescricaoAvaria = "Avaria de teste"
        });

        return new Cenario
        {
            Contexto = contexto,
            IdReparacao = reparacao.Id!.Value,
            IdEquipamento = equipamento.Id!.Value,
            IdCliente = cliente.Id!.Value
        };
    }
}
