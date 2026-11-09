namespace TechRepair.Models;

/// <summary>Tecnico da equipa de assistencia tecnica.</summary>
public class Tecnico
{
    public int IdTecnico { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Especialidade { get; set; }
    /// <summary>Controla novas atribuições; a desativação não apaga o histórico existente.</summary>
    public bool Ativo { get; set; } = true;

    /// <summary>Total de reparacoes atribuidas (resultado de JOIN nas consultas).</summary>
    public int TotalReparacoes { get; set; }

    /// <summary>Descricao do estado ativo/inativo para as listagens.</summary>
    public string EstadoTexto => Ativo ? "Ativo" : "Inativo";
}
