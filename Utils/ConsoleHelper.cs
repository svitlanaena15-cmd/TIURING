using System;

namespace TuringMachine.Utils
{
    public static class ConsoleHelper
    {
        public static void PrintHeader()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("       МАШИНА ТЬЮРІНГА - ДИСКРЕТНІ СТРУКТУРИ");
            Console.WriteLine("       Світлана Єна F2-25-1-ПІ 7 варіант ");
            Console.WriteLine("═══════════════════════════════════════════════════\n");
        }
        
        public static string ReadInput(string prompt, string defaultValue = "")
        {
            Console.Write($"{prompt} [{defaultValue}]: ");
            string input = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(input) && !string.IsNullOrWhiteSpace(defaultValue))
            {
                return defaultValue;
            }
            
            return input;
        }
        
        public static void WaitForContinue()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}