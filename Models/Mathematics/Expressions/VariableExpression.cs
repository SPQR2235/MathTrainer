namespace MathTrainer.Models.Mathematics.Expressions;

class VariableExpression(char symbol, int value) : Expression
{
    private readonly char _symbol = symbol;
    private readonly int _value = value;
    public override int Result => Calculate();

    public char Symbol => _symbol;
    public int Value => _value;
    public override int Calculate()
    {
        return Value;
    }

    public override string ToString()
    {
        return Symbol.ToString();
    }

    public override string DebugView()
    {
        return $"Variable({Symbol}, {Value})";
    }
}