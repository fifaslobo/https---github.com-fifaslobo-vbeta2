namespace TechRepair.Models;

/// <summary>Cliente da empresa.</summary>
public class Cliente
{
    // Dados persistidos de identificação, contacto e registo do cliente.
    public int IdCliente { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Nif { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Morada { get; set; }
    public DateTime DataRegisto { get; set; }

    /// <summary>Preenchido apenas nas consultas que juntam o total de equipamentos.</summary>
    public int TotalEquipamentos { get; set; }

    /// <summary>Preenchido apenas nas consultas que juntam o total de reparacoes.</summary>
    public int TotalReparacoes { get; set; }
}
