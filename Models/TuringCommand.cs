namespace TuringMachine.Models
{
    public class TuringCommand
    {
        public int CurrentState { get; }
        public char ReadSymbol { get; }
        public int NewState { get; }
        public char WriteSymbol { get; }
        public char Direction { get; }
        
        public TuringCommand(int currentState, char readSymbol, int newState, char writeSymbol, char direction)
        {
            CurrentState = currentState;
            ReadSymbol = readSymbol;
            NewState = newState;
            WriteSymbol = writeSymbol;
            Direction = direction;
        }
        
        public override string ToString()
        {
            return $"({CurrentState}, '{ReadSymbol}') → ({NewState}, '{WriteSymbol}', {Direction})";
        }
    }
}