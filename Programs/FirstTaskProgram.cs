using TuringMachine.Models;
using System.Collections.Generic;

namespace TuringMachine.Programs
{
    public static class FirstTaskProgram
    {
        public static List<TuringCommand> GetCommands()
        {
            return new List<TuringCommand>
            {
                new TuringCommand(0, '0', 0, '0', 'R'),
                new TuringCommand(0, '1', 1, '1', 'R'), 
                new TuringCommand(0, '_', 3, '_', 'S'), 
                
                new TuringCommand(1, '0', 1, '0', 'R'),
                new TuringCommand(1, '1', 2, '0', 'R'), 
                new TuringCommand(1, '_', 3, '_', 'S'), 
                
                new TuringCommand(2, '0', 2, '0', 'R'),
                new TuringCommand(2, '1', 1, '1', 'R'), 
                new TuringCommand(2, '_', 3, '_', 'S'), 
                
            };
        }
        
        public static string GetDescription()
        {
            return "Завдання 1: Машина рухається вправо і замінює кожну другу 1 на 0.\n" +
                   "Приклад: 1111 в 1010, 11011 в 10010";
        }
    }
}