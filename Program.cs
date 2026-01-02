using System;
using TuringMachine.Models;
using TuringMachine.Programs;
using TuringMachine.Utils;

class Program
{
    static void Main()
    {
        bool exit = false;
        
        while (!exit)
        {
            ConsoleHelper.PrintHeader();
            
            Console.WriteLine("Виберіть задачу:");
            Console.WriteLine("1. Заміна кожної другої 1 на 0");
            Console.WriteLine("2. Зупинка на останньому символі послідовності 011");
            Console.WriteLine("3. Інверсія всіх 0 та 1");
            Console.WriteLine("0. Вийти");
            Console.Write("\nВаш вибір: ");
            
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    RunFirstTask();
                    break;
                case "2":
                    RunSecondTask();
                    break;
                case "3":
                    RunThirdTask();
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine("До побачення!");
                    break;
                default:
                    Console.WriteLine("Некоректний вибір!");
                    ConsoleHelper.WaitForContinue();
                    break;
            }
        }
    }
    
    static void RunFirstTask()
    {
        ConsoleHelper.PrintHeader();
        Console.WriteLine(FirstTaskProgram.GetDescription());
        
        string input = ConsoleHelper.ReadInput("Введіть вхідний рядок (0 і 1)", "11110111");
        
        var machine = new TuringMachineEngine(input);
        machine.AddCommands(FirstTaskProgram.GetCommands());
        
        Console.WriteLine("\nЗапуск машини Тьюрінга...");
        machine.Run();
        
        Console.WriteLine("\nРезультат: " + input + " → " + GetResultString(machine.Tape));
        ConsoleHelper.WaitForContinue();
    }
    
    static void RunSecondTask()
    {
        ConsoleHelper.PrintHeader();
        Console.WriteLine(SecondTaskProgram.GetDescription());
        
        string input = ConsoleHelper.ReadInput("Введіть вхідний рядок", "001011001");
        
        var machine = new TuringMachineEngine(input);
        machine.AddCommands(SecondTaskProgram.GetCommands());
        
        Console.WriteLine("\nЗапуск машини Тьюрінга...");
        machine.Run();
        
        Console.WriteLine($"\nЗупинка на позиції: {machine.Tape.HeadPosition}");
        Console.WriteLine($"Символ в позиції зупинки: '{machine.Tape.CurrentSymbol}'");
        ConsoleHelper.WaitForContinue();
    }
    
    static void RunThirdTask()
    {
        ConsoleHelper.PrintHeader();
        Console.WriteLine(ThirdTaskProgram.GetDescription());
        
        string input = ConsoleHelper.ReadInput("Введіть вхідний рядок:", "1011001");
        
        var machine = new TuringMachineEngine(input);
        machine.AddCommands(ThirdTaskProgram.GetCommands());
        
        Console.WriteLine("\nЗапуск машини Тьюрінга...");
        machine.Run();
        
        Console.WriteLine("\nРезультат: " + input + " → " + GetResultString(machine.Tape));
        ConsoleHelper.WaitForContinue();
    }
    
    static string GetResultString(Tape tape)
    {
        System.Text.StringBuilder result = new System.Text.StringBuilder();
        int pos = 0;
        
        while (true)
        {
            char symbol = tape.GetCell(pos);
            if (symbol == '_' && pos > 20) break;
            
            if (symbol != '_')
            {
                result.Append(symbol);
            }
            pos++;
        }
        
        return result.ToString();
    }
}