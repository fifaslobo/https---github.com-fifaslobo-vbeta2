using TechRepair.Models;

namespace TechRepair.Repositories;

/// <summary>Consulta agregada de valores e contagens para o modulo de relatorios.</summary>
/// <remarks>Define consultas de síntese para apoiar a apresentação de resultados por estado, técnico, cliente e período.</remarks>
public interface IRelatorioRepository
{
    /// <summary>Contagem de reparacoes e valor total agrupados por estado.</summary>
    /// <returns>Contagem e valor agregado de reparações para cada estado.</returns>
    List<ContagemPorEstado> ListarContagemPorEstado();

    /// <summary>Valor total e numero de reparacoes agrupados por tecnico.</summary>
    /// <returns>Para cada técnico, o identificador, nome, número de reparações e valor total associado.</returns>
    List<(int IdTecnico, string Nome, int Reparacoes, decimal Valor)> ListarValorPorTecnico();

    /// <summary>Valor total e numero de reparacoes agrupados por cliente.</summary>
    /// <returns>Para cada cliente, o identificador, nome, número de equipamentos e reparações, e valor total associado.</returns>
    List<(int IdCliente, string Nome, int Equipamentos, int Reparacoes, decimal Valor)> ListarValorPorCliente();

    /// <summary>Valor total das reparacoes no intervalo de datas indicado.</summary>
    /// <param name="dataDe">Início opcional do intervalo; quando indicado, é incluído no cálculo.</param>
    /// <param name="dataAte">Fim opcional do intervalo; quando indicado, é incluído no cálculo.</param>
    /// <returns>Valor agregado das reparações dentro dos limites indicados.</returns>
    decimal CalcularValorTotal(DateTime? dataDe, DateTime? dataAte);
}
