namespace TechRepair.Models;

/// <summary>
/// Lista fechada de tipos de equipamento aceite pelo sistema.
/// </summary>
public static class TiposEquipamento
{
    // Lista controlada partilhada pela aplicação para evitar categorias divergentes.
    public static readonly IReadOnlyList<string> Todos = new[]
    {
        "Computador portátil",
        "Computador de secretária",
        "Servidor",
        "Impressora",
        "Scanner",
        "Monitor",
        "Tablet",
        "Telemóvel",
        "Consola de jogos",
        "Equipamento de rede",
        "Periférico",
        "Outro"
    };
}
