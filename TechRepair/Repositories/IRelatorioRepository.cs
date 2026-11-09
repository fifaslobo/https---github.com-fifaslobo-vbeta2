using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Consulta agregada de valores e contagens para o modulo de relatorios.</summary>
public interface IRelatorioRepository
{
    /// <summary>Contagem de reparacoes e valor total agrupados por estado.</summary>
    List<ContagemPorEstado> ListarContagemPorEstado();

    /// <summary>Valor total e numero de reparacoes agrupados por tecnico.</summary>
    List<(int IdTecnico, string Nome, int Reparacoes, decimal Valor)> ListarValorPorTecnico();

    /// <summary>Valor total e numero de reparacoes agrupados por cliente.</summary>
    List<(int IdCliente, string Nome, int Equipamentos, int Reparacoes, decimal Valor)> ListarValorPorCliente();

    /// <summary>Valor total das reparacoes no intervalo de datas indicado.</summary>
    decimal CalcularValorTotal(DateTime? dataDe, DateTime? dataAte);
}
