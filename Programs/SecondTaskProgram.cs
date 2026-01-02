using TuringMachine.Models;
using System.Collections.Generic;

namespace TuringMachine.Programs
{
    public static class SecondTaskProgram
    {
        public static List<TuringCommand> GetCommands()
        {
            return new List<TuringCommand>
            {
                new TuringCommand(0, '0', 1, '0', 'R'),
                new TuringCommand(0, '1', 0, '1', 'R'),
                new TuringCommand(0, '_', 6, '_', 'S'),
            
                new TuringCommand(1, '0', 0, '0', 'R'),
                new TuringCommand(1, '1', 2, '1', 'R'),
                new TuringCommand(1, '_', 6, '_', 'S'),
                
                new TuringCommand(2, '0', 0, '0', 'R'),
                new TuringCommand(2, '1', 3, '1', 'R'),
                new TuringCommand(2, '_', 6, '_', 'S'),
                
                new TuringCommand(3, '0', 4, '0', 'L'),
                new TuringCommand(3, '1', 5, '1', 'L'),
                new TuringCommand(3, '_', 5, '_', 'L'),
                
                new TuringCommand(4, '1', 0, '1', 'R'),
                
                new TuringCommand(5, '1', 6, '1', 'S'),
                
            };
        }
        
        public static string GetDescription()
        {
            return "Завдання 2: Машина рухається вправо і зупиняється на останньому символі послідовності 011.\n" +
                   "Приклад: 0010110 → зупитися на третій 1 в '011'";
        }
    }
}