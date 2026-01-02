using System;
using System.Collections.Generic;

namespace TuringMachine.Models
{
    public class TuringMachineEngine
    {
        private Tape _tape;
        private int _currentState;
        private Dictionary<(int, char), TuringCommand> _commands;
        private bool _isHalted;
        
        public Tape Tape => _tape;
        public int CurrentState => _currentState;
        public bool IsHalted => _isHalted;
        
        public TuringMachineEngine(string initialInput)
        {
            _tape = new Tape(initialInput);
            _currentState = 0;
            _commands = new Dictionary<(int, char), TuringCommand>();
            _isHalted = false;
        }
        
        public void AddCommand(TuringCommand command)
        {
            _commands[(command.CurrentState, command.ReadSymbol)] = command;
        }
        
        public void AddCommands(IEnumerable<TuringCommand> commands)
        {
            foreach (var command in commands)
            {
                AddCommand(command);
            }
        }
        
        public bool Step()
        {
            if (_isHalted) return false;
            
            char currentSymbol = _tape.CurrentSymbol;
            var key = (_currentState, currentSymbol);
            
            if (!_commands.TryGetValue(key, out var command))
            {
                Console.WriteLine($"Немає команди для стану {_currentState} і символу '{currentSymbol}'");
                _isHalted = true;
                return false;
            }
            
            _tape.Write(command.WriteSymbol);
            _currentState = command.NewState;
            
            switch (command.Direction)
            {
                case 'L':
                    _tape.MoveLeft();
                    break;
                case 'R':
                    _tape.MoveRight();
                    break;
                case 'S':
                    _isHalted = true;
                    break;
                default:
                    throw new InvalidOperationException($"Невідомий напрямок: {command.Direction}");
            }
            
            return !_isHalted;
        }
        
        public void Run(int maxSteps = 1000)
        {
            Console.WriteLine("Начальна конфігурація:");
            Console.WriteLine($"Лента: {_tape}");
            Console.WriteLine($"Стан: q{_currentState}");
            Console.WriteLine(new string('-', 50));
            
            int step = 0;
            while (step < maxSteps && Step())
            {
                step++;
                Console.WriteLine($"Крок {step}:");
                Console.WriteLine($"Лента: {_tape}");
                Console.WriteLine($"Стан: q{_currentState}");
                Console.WriteLine(new string('-', 30));
            }
            
            if (step >= maxSteps)
            {
                Console.WriteLine($"Досягнуто максимальний ліміт кроків ({maxSteps})");
            }
            else
            {
                Console.WriteLine("Машина Зупинилась.");
            }
        }
    }
}