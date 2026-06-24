using BankingApp.UI;
using BankingApp.Logging;

namespace BankingApp
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var logger = FileLogger.Instance;
            logger.LogInfo("Application Executed");

            try
            {
                var consoleUI = new ConsoleUI();
                consoleUI.Run();
            }
            catch (Exception ex)
            {
                logger.LogError("Unhandled critical error at application level.", ex);
                Console.WriteLine();
                Console.WriteLine("An unexpected error occurred. The application is closing.");
            }

            logger.LogInfo("Application finished");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }
    }
}
