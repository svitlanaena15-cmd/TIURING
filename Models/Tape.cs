using System;
using System.Collections.Generic;
using System.Text;

namespace TuringMachine.Models
{
    public class Tape
    {
        private Dictionary<int, char> _cells;
        private int _headPosition;
        private readonly char _emptySymbol;
        
        public int HeadPosition => _headPosition;
        public char CurrentSymbol => GetCell(_headPosition);
        
        public Tape(string initialInput, char emptySymbol = '_')
        {
            _cells = new Dictionary<int, char>();
            _headPosition = 0;
            _emptySymbol = emptySymbol;
            
            for (int i = 0; i < initialInput.Length; i++)
            {
                _cells[i] = initialInput[i];
            }
        }
        
        public char GetCell(int position)
        {
            return _cells.TryGetValue(position, out char symbol) ? symbol : _emptySymbol;
        }
        
        public void Write(char symbol)
        {
            _cells[_headPosition] = symbol;
        }
        
        public void MoveLeft()
        {
            _headPosition--;
        }
        
        public void MoveRight()
        {
            _headPosition++;
        }
        
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            int min = int.MaxValue;
            int max = int.MinValue;
            
            foreach (var pos in _cells.Keys)
            {
                if (pos < min) min = pos;
                if (pos > max) max = pos;
            }
            
            min = Math.Min(min, _headPosition - 3);
            max = Math.Max(max, _headPosition + 3);
            
            for (int i = min; i <= max; i++)
            {
                if (i == _headPosition)
                {
                    sb.Append($"[{GetCell(i)}]");
                }
                else
                {
                    sb.Append($" {GetCell(i)} ");
                }
            }
            
            return sb.ToString();
        }
    }
}