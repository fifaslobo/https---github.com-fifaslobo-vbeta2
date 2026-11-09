using System.Diagnostics;

namespace TechRepair.Testes;

/// <summary>Micro-quadro de assercoes usado pela suite de testes.</summary>
public static class Assercao
{
    private static int _total;
    private static int _falhas;
    private static readonly List<string> _detalheFalhas = new();

    public static int Total => _total;
    public static int Falhas => _falhas;
    public static IReadOnlyList<string> DetalheFalhas => _detalheFalhas;

    public static void Reiniciar()
    {
        // Repõe a contagem e os detalhes antes de iniciar uma nova execução da suite.
        _total = 0;
        _falhas = 0;
        _detalheFalhas.Clear();
    }

    public static void Verdadeiro(bool condicao, string descricao)
    {
        // Centraliza a contagem e o registo de falhas de todas as asserções.
        _total++;
        if (!condicao)
        {
            _falhas++;
            _detalheFalhas.Add(descricao);
            Console.WriteLine($"      [FALHA] {descricao}");
        }
    }

    public static void Falso(bool condicao, string descricao) => Verdadeiro(!condicao, descricao);

    public static void Igual<T>(T esperado, T real, string descricao)
    {
        bool iguais = EqualityComparer<T>.Default.Equals(esperado, real);
        Verdadeiro(iguais, iguais ? descricao : $"{descricao} (esperado: {esperado}, obtido: {real})");
    }

    public static void Diferente<T>(T valor, T real, string descricao)
    {
        bool diferentes = !EqualityComparer<T>.Default.Equals(valor, real);
        Verdadeiro(diferentes, diferentes ? descricao : $"{descricao} (valor inesperado: {real})");
    }

    public static void NaoNulo(object? valor, string descricao)
        => Verdadeiro(valor is not null, descricao);

    public static void Nulo(object? valor, string descricao)
        => Verdadeiro(valor is null, descricao);

    public static void Contem(string texto, string fragmento, string descricao)
        => Verdadeiro(texto.Contains(fragmento, StringComparison.OrdinalIgnoreCase),
            $"{descricao} (texto: '{texto}')");

    public static void Lanca<TExcecao>(Action acao, string descricao) where TExcecao : Exception
    {
        // Considera sucesso apenas a exceção esperada; regista ausência ou tipo inesperado.
        _total++;
        try
        {
            acao();
            _falhas++;
            _detalheFalhas.Add($"{descricao} - nao foi lancada a excecao {typeof(TExcecao).Name}");
            Console.WriteLine($"      [FALHA] {descricao} - nao foi lancada a excecao {typeof(TExcecao).Name}");
        }
        catch (TExcecao)
        {
            // Comportamento esperado.
        }
        catch (Exception ex)
        {
            _falhas++;
            _detalheFalhas.Add($"{descricao} - excecao inesperada {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"      [FALHA] {descricao} - excecao inesperada {ex.GetType().Name}: {ex.Message}");
        }
    }
}

/// <summary>Execucao de um caso de teste com medicao de tempo.</summary>
public sealed class CasoTeste
{
    public CasoTeste(string nome, Action teste)
    {
        Nome = nome;
        Teste = teste;
    }

    public string Nome { get; }
    public Action Teste { get; }
}

/// <summary>Executor da suite de testes.</summary>
public static class Executor
{
    public static int Executar(IEnumerable<CasoTeste> casos)
    {
        // Executa todos os casos isoladamente e agrega o tempo e as falhas da suite.
        int indice = 0;
        int total = casos.Count();
        Stopwatch cronometro = Stopwatch.StartNew();

        foreach (CasoTeste caso in casos)
        {
            indice++;
            Console.WriteLine($"  {indice,2}/{total}  {caso.Nome}");
            int falhasAntes = Assercao.Falhas;
            try
            {
                caso.Teste();
            }
            catch (Exception ex)
            {
                Assercao.Verdadeiro(false, $"Excecao nao tratada no teste '{caso.Nome}': {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine($"      [ERRO]  {ex.GetType().Name}: {ex.Message}");
            }

            if (Assercao.Falhas == falhasAntes)
            {
                Console.WriteLine("      [OK]");
            }
        }

        cronometro.Stop();
        Console.WriteLine();
        Console.WriteLine(new string('-', 78));
        Console.WriteLine($"Casos de teste: {total}   Assercoes: {Assercao.Total}   " +
                          $"Falhas: {Assercao.Falhas}   Tempo: {cronometro.ElapsedMilliseconds} ms");
        Console.WriteLine(new string('-', 78));

        if (Assercao.Falhas > 0)
        {
            // Apresenta os motivos acumulados para facilitar a análise das falhas.
            Console.WriteLine();
            Console.WriteLine("Detalhe das falhas:");
            foreach (string falha in Assercao.DetalheFalhas)
            {
                Console.WriteLine($"  - {falha}");
            }
        }

        return Assercao.Falhas == 0 ? 0 : 1;
    }
}
