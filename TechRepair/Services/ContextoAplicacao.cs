using TechRepair.Database;
using TechRepair.Repositories;

namespace TechRepair.Services;

/// <summary>
/// Composicao da aplicacao: liga a base de dados aos repositorios e aos servicos.
/// Funciona como ponto unico de injecao de dependencias, sem necessidade de
/// um framework externo.
/// </summary>
public sealed class ContextoAplicacao
{
    public ContextoAplicacao(DatabaseContext baseDados)
    {
        BaseDados = baseDados;

        // Cria uma instância de cada repositório, todas ligadas à mesma fábrica de ligações.
        var clientes = new ClienteRepository(baseDados);
        var equipamentos = new EquipamentoRepository(baseDados);
        var tecnicos = new TecnicoRepository(baseDados);
        var reparacoes = new ReparacaoRepository(baseDados);
        var intervencoes = new IntervencaoRepository(baseDados);
        var dashboard = new DashboardRepository(baseDados);
        var relatorios = new RelatorioRepository(baseDados);

        ClienteRepository = clientes;
        EquipamentoRepository = equipamentos;
        TecnicoRepository = tecnicos;
        ReparacaoRepository = reparacoes;
        IntervencaoRepository = intervencoes;
        DashboardRepository = dashboard;
        RelatorioRepository = relatorios;

        // Injeta os repositórios nos serviços que aplicam as regras da aplicação.
        Clientes = new ClienteService(clientes, equipamentos, reparacoes);
        Equipamentos = new EquipamentoService(equipamentos, clientes, reparacoes);
        Tecnicos = new TecnicoService(tecnicos, reparacoes);
        Reparacoes = new ReparacaoService(reparacoes, equipamentos, tecnicos);
        Intervencoes = new IntervencaoService(intervencoes, reparacoes);
        Dashboard = new DashboardService(dashboard);
        Relatorios = new RelatorioService(relatorios, reparacoes);
        DadosDemonstracao = new DadosDemonstracaoService(this);
    }

    public DatabaseContext BaseDados { get; }

    public IClienteRepository ClienteRepository { get; }
    public IEquipamentoRepository EquipamentoRepository { get; }
    public ITecnicoRepository TecnicoRepository { get; }
    public IReparacaoRepository ReparacaoRepository { get; }
    public IIntervencaoRepository IntervencaoRepository { get; }
    public IDashboardRepository DashboardRepository { get; }
    public IRelatorioRepository RelatorioRepository { get; }

    public ClienteService Clientes { get; }
    public EquipamentoService Equipamentos { get; }
    public TecnicoService Tecnicos { get; }
    public ReparacaoService Reparacoes { get; }
    public IntervencaoService Intervencoes { get; }
    public DashboardService Dashboard { get; }
    public RelatorioService Relatorios { get; }
    public DadosDemonstracaoService DadosDemonstracao { get; }
}
