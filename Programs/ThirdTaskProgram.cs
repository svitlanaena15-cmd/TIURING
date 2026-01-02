using TuringMachine.Models;
using System.Collections.Generic;

namespace TuringMachine.Programs
{
    public static class ThirdTaskProgram
    {
        public static List<TuringCommand> GetCommands()
        {
            return new List<TuringCommand>
            {
                new TuringCommand(0, '0', 0, '0', 'L'),
                new TuringCommand(0, '1', 0, '1', 'L'),
                new TuringCommand(0, '_', 1, '_', 'R'),
                
                new TuringCommand(1, '0', 1, '1', 'R'),
                new TuringCommand(1, '1', 1, '0', 'R'),
                new TuringCommand(1, '_', 2, '_', 'S'),
                
            };
        }
        
        public static string GetDescription()
        {
            return "Задача 3: Інвертувати всі 0 і 1 в послідовності.\n" +
                   "Приклад: 101100 в 010011";
        }
    }
}