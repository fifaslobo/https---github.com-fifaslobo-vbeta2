namespace TechRepair.Models;

/// <summary>Indicadores apresentados no painel inicial, calculados a partir da base de dados.</summary>
public class IndicadoresPainel
{
    // Contagens operacionais e valores agregados apresentados no painel inicial.
    public int TotalClientes { get; set; }
    public int TotalEquipamentos { get; set; }
    public int TecnicosAtivos { get; set; }
    public int TotalTecnicos { get; set; }
    public int ReparacoesEmCurso { get; set; }
    public int ReparacoesAguardarPecas { get; set; }
    public int ReparacoesConcluidas { get; set; }
    public int ReparacoesEntregues { get; set; }
    public int TotalReparacoes { get; set; }
    public decimal ValorTotalReparacoes { get; set; }
    public decimal ValorEmCurso { get; set; }
}

/// <summary>Contagem de reparacoes por estado, usada nos relatorios.</summary>
public class ContagemPorEstado
{
    public EstadoReparacao Estado { get; set; }
    public string EstadoTexto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal ValorTotal { get; set; }
}

/// <summary>Ficha completa de um cliente com os respetivos equipamentos e reparacoes.</summary>
public class ClienteDetalhe
{
    public Cliente Cliente { get; set; } = new();
    public List<Equipamento> Equipamentos { get; set; } = new();
    public List<Reparacao> Reparacoes { get; set; } = new();
    public decimal ValorTotalReparacoes { get; set; }
}
