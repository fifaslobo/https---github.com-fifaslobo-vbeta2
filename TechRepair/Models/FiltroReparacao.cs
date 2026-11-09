namespace TechRepair.Models;

/// <summary>
/// Filtro combinado utilizado na listagem de reparacoes e no modulo de relatorios.
/// Todos os criterios sao opcionais e podem ser combinados entre si.
/// </summary>
public class FiltroReparacao
{
    /// <summary>Pesquisa livre: numero da reparacao, cliente, equipamento ou avaria.</summary>
    public string? Texto { get; set; }

    /// <summary>Filtra por cliente especifico.</summary>
    public int? ClienteId { get; set; }

    /// <summary>Filtra por tecnico especifico.</summary>
    public int? TecnicoId { get; set; }

    /// <summary>Filtra por estado da reparacao.</summary>
    public EstadoReparacao? Estado { get; set; }

    /// <summary>Data de entrada minima (inclusive).</summary>
    public DateTime? DataDe { get; set; }

    /// <summary>Data de entrada maxima (inclusive).</summary>
    public DateTime? DataAte { get; set; }

    /// <summary>Filtra o historico de um equipamento especifico.</summary>
    public int? EquipamentoId { get; set; }

    /// <summary>Indica se existe pelo menos um criterio definido.</summary>
    public bool TemFiltros =>
        !string.IsNullOrWhiteSpace(Texto) || ClienteId.HasValue || TecnicoId.HasValue ||
        Estado.HasValue || DataDe.HasValue || DataAte.HasValue || EquipamentoId.HasValue;

    /// <summary>Limpa todos os criterios.</summary>
    public void Limpar()
    {
        Texto = null;
        ClienteId = null;
        TecnicoId = null;
        Estado = null;
        DataDe = null;
        DataAte = null;
        EquipamentoId = null;
    }
}
