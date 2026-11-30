using System.CodeDom.Compiler;
using System.ComponentModel.DataAnnotations;
using MathTrainer.Models.Mathematics;
using MathTrainer.Models.Mathematics.Expressions;
using MathTrainer.Models.Settings;

namespace MathTrainer.Models.Problems.Math;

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
        Result = string.Empty;

        _expression = GenerateProblem();
        Value = _expression.ToString() + "\nx = ";
    }


    public Expression GenerateProblem()
    {
        Expression leftPart;
        Expression rightPart;

        int result = GetRandomNumber(GetDigitsCount());


        int a = Random.Shared.Next(1, result);
        int variable = result - a;
        
        leftPart = new BinaryExpression(
            new NumberExpression(a),
            new VariableExpression('x', variable),
            Operation.Add);
        rightPart = new NumberExpression(result);

        Result = variable.ToString();
        return new EquationExpression(leftPart, rightPart);
    }



    private int GetDigitsCount() => Setting.FixedDigits
        ? Setting.MaxDigits
        : Random.Shared.Next(1, Setting.MaxDigits + 1);

    private int GetPartsCount() => Setting.FixedOperations
        ? System.Math.Max(2, Setting.MaxOperations)
        : Random.Shared.Next(2, System.Math.Max(2, Setting.MaxOperations) + 1);

    private Operation GetNextOperatorMode(ref int advancedStreak)
    {
        int chance = 1 << (advancedStreak + 1);

        bool advanced = Random.Shared.Next(chance) == 0;

        if (advanced)
        {
            advancedStreak++;

            return Random.Shared.Next(2) == 0
                ? Operation.Multiply
                : Operation.Divide;
        }

        advancedStreak = 0;

        return Random.Shared.Next(2) == 0
            ? Operation.Add
            : Operation.Subtract;
    }

    private Operation GetRandomMode(bool additiveOperations = false)
    {
        if (additiveOperations)
            return (Operation)Random.Shared.Next(
                (int)Operation.Add,
                (int)Operation.Subtract + 1);

        return (Operation)Random.Shared.Next(1, Enum.GetValues<Operation>().Length + 1);
    }

    private int GetRandomNumber(int digits)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(digits, 1);

        int min = digits == 1
            ? 1
            : (int)System.Math.Pow(10, digits - 1);

        int max = (int)System.Math.Pow(10, digits) - 1;

        return Random.Shared.Next(min, max + 1);
    }

    private int GetMaxNumber() => (int)System.Math.Pow(10, Setting.MaxDigits) - 1;
}