using System.ComponentModel.DataAnnotations;

namespace TechTechRepair.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O Nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O Nome não pode exceder 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(9, ErrorMessage = "O NIF deve ter 9 dígitos.")]
    [RegularExpression(@"^\d{9}$", ErrorMessage = "O NIF deve conter exatamente 9 dígitos.")]
    public string? Nif { get; set; }

    [StringLength(15, ErrorMessage = "O Telefone não pode exceder 15 caracteres.")]
    [RegularExpression(@"^\+?\d{9,15}$", ErrorMessage = "O Telefone deve ter entre 9 e 15 dígitos.")]
    public string? Telefone { get; set; }

    [EmailAddress(ErrorMessage = "O Email não é válido.")]
    [StringLength(100, ErrorMessage = "O Email não pode exceder 100 caracteres.")]
    public string? Email { get; set; }

    [StringLength(200, ErrorMessage = "A Morada não pode exceder 200 caracteres.")]
    public string? Morada { get; set; }

    [Required(ErrorMessage = "A Data de registo é obrigatória.")]
    public DateTime DataRegisto { get; set; }

    public ICollection<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
}

public class Equipamento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O Cliente é obrigatório.")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "O Tipo de equipamento é obrigatório.")]
    [StringLength(50, ErrorMessage = "O Tipo de equipamento não pode exceder 50 caracteres.")]
    public string TipoEquipamento { get; set; } = string.Empty;

    [Required(ErrorMessage = "A Marca é obrigatória.")]
    [StringLength(50, ErrorMessage = "A Marca não pode exceder 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "O Modelo não pode exceder 50 caracteres.")]
    public string? Modelo { get; set; }

    [StringLength(50, ErrorMessage = "O Número de série não pode exceder 50 caracteres.")]
    public string? NumeroSerie { get; set; }

    [StringLength(500, ErrorMessage = "A Descrição não pode exceder 500 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "A Data de registo é obrigatória.")]
    public DateTime DataRegisto { get; set; }

    public Cliente Cliente { get; set; } = null!;

    public ICollection<Reparacao> Reparacoes { get; set; } = new List<Reparacao>();
}
