using System.Text;
using TechRepair.Database;
using TechRepair.Forms;
using TechRepair.Helpers;
using TechRepair.Services;

namespace TechRepair;

/// <summary>Ponto de entrada da aplicacao TechRepair.</summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Prepara o ambiente gráfico e a tipografia antes de criar qualquer janela.
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetDefaultFont(Tema.Fonte(9f));
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        // Tratamento global de erros: a aplicacao nunca termina de forma abrupta.
        Application.ThreadException += (_, args) => Ui.TratarExcecaoGlobal(args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception excecao)
            {
                Ui.TratarExcecaoGlobal(excecao);
            }
        };

        try
        {
            // Resolve o ficheiro persistente, garante o esquema e injeta os serviços na janela principal.
            var baseDados = new DatabaseContext(DbInitializer.ResolveDatabasePath());
            DbInitializer.Inicializar(baseDados);

            var contexto = new ContextoAplicacao(baseDados);

            Application.Run(new MainForm(contexto));
        }
        catch (Exception ex)
        {
            // Apresenta a falha de arranque e indica ao utilizador a causa operacional mais provável.
            Ui.TratarExcecaoGlobal(ex);
            MessageBox.Show(
                "A aplicação não foi able de ser iniciada.\n\n" +
                "Verifique se a pasta da aplicação tem permissão de escrita para criar a base de dados.",
                "TechRepair", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
