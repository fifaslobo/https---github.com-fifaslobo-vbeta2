using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechTechRepair.Models;

public enum EstadoReparacao
{
    AguardarDiagnostico = 1,
    EmReparacao = 2,
    AguardarPecas = 3,
    Concluida = 4,
    Entregue = 5
}

public class Tecnico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O Nome do técnico é obrigatório.")]
    [StringLength(100, ErrorMessage = "O Nome não pode exceder 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "A Especialidade não pode exceder 50 caracteres.")]
    public string? Especialidade { get; set; }

    [StringLength(15, ErrorMessage = "O Telefone não pode exceder 15 caracteres.")]
    [RegularExpression(@"^\+?\d{9,15}$", ErrorMessage = "O Telefone deve ter entre 9 e 15 dígitos.")]
    public string? Telefone { get; set; }

    [EmailAddress(ErrorMessage = "O Email não é válido.")]
    [StringLength(100, ErrorMessage = "O Email não pode exceder 100 caracteres.")]
    public string? Email { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Reparacao> Reparacoes { get; set; } = new List<Reparacao>();
}

public class Reparacao
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O Equipamento é obrigatório.")]
    public int EquipamentoId { get; set; }

    [Required(ErrorMessage = "A Descrição da avaria é obrigatória.")]
    [StringLength(1000, ErrorMessage = "A Descrição da avaria não pode exceder 1000 caracteres.")]
    public string DescricaoAvaria { get; set; } = string.Empty;

    [Required(ErrorMessage = "A Data de entrada é obrigatória.")]
    public DateTime DataEntrada { get; set; } = DateTime.Now;

    public int? TecnicoId { get; set; }

    [Required(ErrorMessage = "O Estado é obrigatório.")]
    public EstadoReparacao Estado { get; set; } = EstadoReparacao.AguardarDiagnostico;

    public DateTime? DataConclusao { get; set; }

    [StringLength(1000, ErrorMessage = "As Observações não podem exceder 1000 caracteres.")]
    public string? Observacoes { get; set; }

    public Equipamento Equipamento { get; set; } = null!;
    public Tecnico? Tecnico { get; set; }

    public ICollection<Intervencao> Intervencoes { get; set; } = new List<Intervencao>();

    [NotMapped]
    public decimal CustoTotal => Intervencoes.Sum(i => i.CustoTotal);
}

public class Intervencao
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A Reparação é obrigatória.")]
    public int ReparacaoId { get; set; }

    [Required(ErrorMessage = "A Data da intervenção é obrigatória.")]
    public DateTime DataIntervencao { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "A Descrição do trabalho é obrigatória.")]
    [StringLength(1000, ErrorMessage = "A Descrição do trabalho não pode exceder 1000 caracteres.")]
    public string DescricaoTrabalho { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "As Peças utilizadas não podem exceder 500 caracteres.")]
    public string? PecasUtilizadas { get; set; }

    [Required(ErrorMessage = "O Tempo de trabalho é obrigatório.")]
    [Range(0, 999, ErrorMessage = "O Tempo de trabalho deve ser entre 0 e 999 horas.")]
    public decimal TempoTrabalho { get; set; }

    [Required(ErrorMessage = "O Custo das peças é obrigatório.")]
    [Range(0, 999999, ErrorMessage = "O Custo das peças não pode ser negativo.")]
    public decimal CustoPecas { get; set; }

    [Required(ErrorMessage = "O Custo da mão de obra é obrigatório.")]
    [Range(0, 999999, ErrorMessage = "O Custo da mão de obra não pode ser negativo.")]
    public decimal CustoMaoObra { get; set; }

    [StringLength(1000, ErrorMessage = "As Observações não podem exceder 1000 caracteres.")]
    public string? Observacoes { get; set; }

    public Reparacao Reparacao { get; set; } = null!;

    [NotMapped]
    public decimal CustoTotal => CustoPecas + CustoMaoObra;
}
