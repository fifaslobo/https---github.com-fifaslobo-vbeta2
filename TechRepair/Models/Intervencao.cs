namespace TechRepair.Models;

/// <summary>Intervencao tecnica realizada dentro de uma reparacao.</summary>
public class Intervencao
{
    public int IdIntervencao { get; set; }
    public int IdReparacao { get; set; }
    public DateTime DataIntervencao { get; set; }
    public string DescricaoTrabalho { get; set; } = string.Empty;
    public string? PecasUtilizadas { get; set; }
    // O tempo é registado em horas; os custos monetários usam decimal.
    public double TempoTrabalhoHoras { get; set; }
    public decimal CustoPecas { get; set; }
    public decimal CustoMaoObra { get; set; }
    public string? Observacoes { get; set; }

    /// <summary>Custo da intervencao = custo das pecas + custo da mao de obra.</summary>
    public decimal CustoTotal => CustoPecas + CustoMaoObra;
}
