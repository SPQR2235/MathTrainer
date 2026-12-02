using MathTrainer.Models.Mathematics.Expressions;

namespace MathTrainer.Models.Problems.Math.LinearEquation;

public static class Generator
{
    public static Expression Simple(int max = 100, bool add = true)
    {
        //EXAMPLE 
        //if add
        //  nx + a = b,
        //else 
        //  nx - a = b
        int maxN = max * 5 / 3;
        int variable = Random.Shared.Next(1, max + 1);
        int n = Random.Shared.Next(1, (maxN / variable) + 1);
        int b = Random.Shared.Next(
            add ? variable * n
                : 1,
            add ? maxN + 1
                : variable * n);
        int a = add? b - (variable * n):
            variable * n - b;

        // Result = variable.ToString();
        return new EquationExpression(
            new BinaryExpression(
                new BinaryExpression(
                    new NumberExpression(n),
                    new VariableExpression('x', variable),
                    Mathematics.Operation.Multiply
                ),
                new NumberExpression(a),
                add? Mathematics.Operation.Add : Mathematics.Operation.Subtract
            ),
            new NumberExpression(b),
            variable
        );
    }

    public static Expression VariableOnBothSides(int max = 100, bool add = true)
    {
        //EXAMPLE
        //if add
        //  nx + a = bx - c 
        //else 
        //  nx - a = bx + c
        int maxN = max * 5 / 3;
        int variable = Random.Shared.Next(1, max + 1);

        int n = Random.Shared.Next(1, (maxN / variable) + 1);
        int b = Random.Shared.Next(1, (maxN / variable) + 1);
        
        if (n == b) n++;
        if ((add && n > b) ||(!add && n < b)) (n,b) = (b,n);

        int d = System.Math.Abs(b - n);
        int target = d * variable;

        int a = Random.Shared.Next(1, System.Math.Max(2, target));  
        int c = target - a;


        Expression leftPart = 
            new BinaryExpression(
                new BinaryExpression(
                    new NumberExpression(n),
                    new VariableExpression('x', variable),
                    Mathematics.Operation.Multiply
                ),
                new NumberExpression(a),
                add? Mathematics.Operation.Add : Mathematics.Operation.Subtract
            );

        Expression rightPart = 
            new BinaryExpression(
                new BinaryExpression(
                    new NumberExpression(b),
                    new VariableExpression('x', variable),
                    Mathematics.Operation.Multiply   
                ),
                new NumberExpression(c),
                add? Mathematics.Operation.Subtract : Mathematics.Operation.Add
            );

        return new EquationExpression(
            leftPart,
            rightPart,
            variable
        );
    }
}

