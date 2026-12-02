using MathTrainer.Models.Mathematics;
using MathTrainer.Models.Mathematics.Expressions;
using MathTrainer.Models.Settings;

namespace MathTrainer.Models.Problems.Math.LinearEquation;

class LinearEquationProblem : Problem
{
    protected override Setting Setting { get; set; }
    private readonly Expression _expression;

    public override string Headline => "Your Problem: ";
    public override string Value { get; protected set; }
    public override string Result { get; protected set; }
    public override ProblemType Type { get; protected set; }  = ProblemType.LinearEquation;

    public LinearEquationProblem(Setting settings)
    {
        Setting = settings;

        _expression = Generator.VariableOnBothSides(max: 100_000_000, add: false);
        Value = _expression.ToString();
        Result = _expression.Result.ToString();
    }
}