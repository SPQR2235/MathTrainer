using MathTrainer.Models.Mathematics.Expressions;

namespace MathTrainer.Models.Problems.Math.LinearEquation;

public static class Generator
{
    public static Expression Simple(
        int max = 100, 
        bool add = true,
        bool negative = false)
    {
        //EXAMPLE 
        //if add
        //  nx + a = b,
        //else 
        //  nx - a = b
        int maxN = max * 2;

        int variable = Random.Shared.Next(1, max + 1);
        int result = negative ? -variable : variable;

        int maxCoefficient = (maxN - 1) / variable;

        if (maxCoefficient < 1)
            return Simple(max, add, negative);

        int n = Random.Shared.Next(1, maxCoefficient + 1);
        int target = n * variable;

        int a, b;

        if (!negative)
        {
            if (add)
            {
                b = Random.Shared.Next(target, maxN + 1);
                a = b - target;
            }
            else
            {
                if (target < 2)
                    return Simple(max, add, negative);

                b = Random.Shared.Next(1, target);
                a = target - b;
            }
        }
        else
        {
            if (add)
            {
                b = Random.Shared.Next(0, maxN - target + 1);
                a = target + b;
            }
            else
            {
                a = Random.Shared.Next(1, maxN - target + 1);
                b = -(target + a);
            }
        }

        return new EquationExpression(
            new BinaryExpression(
                new BinaryExpression(
                    new NumberExpression(n),
                    new VariableExpression('x', result),
                    Mathematics.Operation.Multiply
                ),
                new NumberExpression(a),
                add ? Mathematics.Operation.Add : Mathematics.Operation.Subtract
            ),
            new NumberExpression(b),
            result
        );
    }

    public static Expression VariableOnBothSides(
        int max = 100,
        bool leftAdd = true,
        bool rightAdd = false,
        bool negative = false)
    {
        //EXAMPLE
        //if leftAdd && !rightAdd
        //  nx + a = bx - c 
        //else if leftAdd && rightAdd 
        //  nx + a = bx + c
        //else if !leftAdd && !rightAdd
        //  nx - a = bx - c
        //else if !leftAdd && rightAdd
        //  nx - a = bx + c
        int maxN = max * 2;
        int variable = Random.Shared.Next(1, max + 1);
        int result = negative ? -variable : variable;

        int maxCoefficient = maxN / variable;

        if (maxCoefficient < 2)
            if (Random.Shared.Next(2) == 0)
                return VariableOnBothSides(max, leftAdd, rightAdd, negative);

        int n = Random.Shared.Next(1, maxCoefficient + 1);
        int b = Random.Shared.Next(1, maxCoefficient);

        if (b >= n) b++;

        bool nGreater;

        if (leftAdd != rightAdd)
            nGreater = negative == leftAdd;
        else
            nGreater = Random.Shared.Next(2) == 0;

        if ((nGreater && n < b) || (!nGreater && n > b))
            (n, b) = (b, n);

        int target = System.Math.Abs(b - n) * variable;

        int a, c;

        if (leftAdd != rightAdd)
        {

            if (target < 2)
                return VariableOnBothSides(max, leftAdd, rightAdd, negative);

            a = Random.Shared.Next(1, maxN + 1);
            c = target - a;
        }
        else
        {
            bool differentPositive = nGreater != negative;

            if (leftAdd)
            {
                if (differentPositive)
                {
                    a = Random.Shared.Next(1, maxN + 1);
                    c = target + a;
                }
                else
                {
                    c = Random.Shared.Next(1, maxN + 1);
                    a = target + c;
                }
            }
            else
            {
                if (differentPositive)
                {
                    c = Random.Shared.Next(1, maxN + 1);
                    a = target + c;
                }
                else
                {
                    a = Random.Shared.Next(1, maxN + 1);
                    c = target + a;
                }
            }
        }

        Expression leftPart =
            new BinaryExpression(
                new BinaryExpression(
                    new NumberExpression(n),
                    new VariableExpression('x', variable),
                    Mathematics.Operation.Multiply
                ),
                new NumberExpression(a),
                leftAdd ? Mathematics.Operation.Add : Mathematics.Operation.Subtract
            );

        Expression rightPart =
            new BinaryExpression(
                new BinaryExpression(
                    new NumberExpression(b),
                    new VariableExpression('x', variable),
                    Mathematics.Operation.Multiply
                ),
                new NumberExpression(c),
                rightAdd ? Mathematics.Operation.Add : Mathematics.Operation.Subtract
            );

        return new EquationExpression(
            leftPart,
            rightPart,
            result
        );
    }
}