using MathTrainer.Models.Mathematics.Expressions;
using MathTrainer.Models.Settings;

namespace MathTrainer.Models.Problems.Math.LinearEquation;

class LinearEquationProblem : Problem
{
    protected override Setting Setting { get; set; }
    private readonly Expression _expression;

    public override string Value { get; protected set; }
    public override string Result { get; protected set; }
    public override ProblemType Type { get; protected set; } = ProblemType.LinearEquation;

    public LinearEquationProblem(Setting settings)
    {
        Setting = settings;

        bool simple = RandomBool();
        bool negative = RandomBool();

        _expression = simple
            ? Generator.Simple(
                add: RandomBool(), 
                negative: negative)
                
            : Generator.VariableOnBothSides(
                leftAdd: RandomBool(),
                rightAdd: RandomBool(),
                negative: negative
                );

        Value = _expression.ToString();
        Result = _expression.Result.ToString();
    }

    private static bool RandomBool() => Random.Shared.Next(0, 2) == 0;
}