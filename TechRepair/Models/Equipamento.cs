namespace TechRepair.Models;

/// <summary>Equipamento informatico registado e associado a um cliente.</summary>
public class Equipamento
{
    // Identificação do equipamento e ligação ao respetivo proprietário.
    public int IdEquipamento { get; set; }
    public int IdCliente { get; set; }
    public string TipoEquipamento { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string? Modelo { get; set; }
    public string? NumeroSerie { get; set; }
    public string? Descricao { get; set; }
    public DateTime DataRegisto { get; set; }

    // Valores complementares preenchidos pelas consultas para apresentação e resumo.
    /// <summary>Nome do cliente proprietario (resultado de JOIN nas consultas).</summary>
    public string NomeCliente { get; set; } = string.Empty;

    /// <summary>Total de reparacoes registadas para este equipamento.</summary>
    public int TotalReparacoes { get; set; }

    /// <summary>Descricao curta para listagens: "Marca Modelo (Tipo)".</summary>
    public string DescricaoCompleta
        => string.IsNullOrWhiteSpace(Modelo) ? $"{Marca} ({TipoEquipamento})" : $"{Marca} {Modelo} ({TipoEquipamento})";
}
