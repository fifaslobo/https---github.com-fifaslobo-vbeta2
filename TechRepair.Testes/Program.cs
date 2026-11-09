using TechRepair.Testes;

namespace TechRepair.Testes;

/// <summary>
/// Ponto de entrada da suite de testes.
/// Executa os casos sobre uma base de dados SQLite real e devolve um codigo
/// de saida diferente de zero caso exista alguma falha.
/// </summary>
internal static class Program
{
    private static int Main()
    {
        // Configura a saída e a interface para os testes de janelas reais.
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Console.WriteLine("TechRepair - Suite de testes automatizados");
        Console.WriteLine(new string('=', 78));
        Console.WriteLine();

        Assercao.Reiniciar();
        // Junta os testes de domínio e os testes de interface numa única execução.
        List<CasoTeste> casos = SuiteTestes.Casos();
        casos.AddRange(SuiteTestesUI.Casos());

        int codigo;
        try
        {
            codigo = Executor.Executar(casos);
        }
        finally
        {
            // Remove os ficheiros temporários mesmo quando um caso termina com falha.
            SuiteTestes.Limpar();
        }

        Console.WriteLine();
        Console.WriteLine(codigo == 0
            ? "RESULTADO: Todos os testes passaram."
            : $"RESULTADO: {Assercao.Falhas} verificacao(oes) falharam.");

        return codigo;
    }
}
