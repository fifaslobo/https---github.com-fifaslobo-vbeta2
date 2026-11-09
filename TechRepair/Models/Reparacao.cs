namespace TechRepair.Models;

/// <summary>Ordem de reparacao de um equipamento.</summary>
public class Reparacao
{
    // Dados persistidos da ordem, incluindo equipamento, técnico e estado do fluxo.
    public int IdReparacao { get; set; }
    public int IdEquipamento { get; set; }
    public int? IdTecnico { get; set; }
    public DateTime DataEntrada { get; set; }
    /// <summary>Data preenchida quando o estado da reparação é final.</summary>
    public DateTime? DataConclusao { get; set; }
    public string DescricaoAvaria { get; set; } = string.Empty;
    public string? Diagnostico { get; set; }
    /// <summary>Estado cujo texto oficial é convertido pelo EstadoReparacaoHelper.</summary>
    public EstadoReparacao Estado { get; set; } = EstadoReparacao.AguardarDiagnostico;
    public string? Observacoes { get; set; }

    // ---- Campos de apresentacao preenchidos por JOIN nas consultas ----

    public string NomeCliente { get; set; } = string.Empty;
    public string EquipamentoDescricao { get; set; } = string.Empty;
    public string? NomeTecnico { get; set; }
    public string? NumeroSerie { get; set; }

    /// <summary>Soma dos custos das intervencoes associados (calculada pela aplicacao).</summary>
    public decimal CustoTotal { get; set; }

    /// <summary>Numero de intervencoes registadas na reparacao.</summary>
    public int TotalIntervencoes { get; set; }

    /// <summary>Numero oficial da reparacao, tal como apresentado ao utilizador.</summary>
    public string Numero => $"REP-{IdReparacao:0000}";

    /// <summary>Texto do estado, para apresentacao.</summary>
    public string EstadoTexto => EstadoReparacaoHelper.Texto(Estado);

    /// <summary>Tecnico atribuido ou aviso de nao atribuido.</summary>
    public string TecnicoTexto => string.IsNullOrWhiteSpace(NomeTecnico) ? "Por atribuir" : NomeTecnico;
}
