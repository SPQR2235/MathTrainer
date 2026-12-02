namespace MathTrainer.Models.Mathematics.Expressions;

class EquationExpression(Expression left, Expression right, int result) : Expression
{
    private readonly Expression _left = left;
    private readonly Expression _right = right;
    private readonly int _result = result;

    public Expression Left => _left;
    
    public Expression Right => _right;
    public override int Result => _result;

    public override int Calculate()
    {
        if (_left.Calculate() != _right.Calculate())
            throw new ArgumentException("Left and right parts not equals.");

        return _left.Calculate();
    }

    public override string ToString() 
    {
        return $"{Left} = {Right}";
    }

    public override string DebugView()
    {
        return $"({_left.DebugView()} Equals {_right.DebugView()})";
    }
}