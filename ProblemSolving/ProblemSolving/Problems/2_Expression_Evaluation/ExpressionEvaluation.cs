using System;
using System.Collections.Generic;

public class ExpressionEvaluation
{
    private static List<string> InfixToPostfix(string strExpression)
    {
        Stack<char> operators = new Stack<char>();
        List<string> postfix = new List<string>();
        int nIndex = 0;

        while (nIndex < strExpression.Length)
        {
            char cCurrent = strExpression[nIndex];

            if (char.IsWhiteSpace(cCurrent))
            {
                nIndex++;
                continue;
            }

            if ((strExpression[nIndex] >= '0' && strExpression[nIndex] <= '9') || cCurrent == '.')
            {
                string strNumber = "";
                while (nIndex < strExpression.Length && ((strExpression[nIndex] >= '0' && strExpression[nIndex] <= '9') || strExpression[nIndex] == '.'))
                {
                    strNumber += strExpression[nIndex];
                    nIndex++;
                }
                postfix.Add(strNumber);
                continue;
            }

            if (cCurrent == '(')
            {
                operators.Push(cCurrent);
            }
            else if (cCurrent == ')')
            {
                while (operators.Count > 0 && operators.Peek() != '(')
                {
                    postfix.Add(operators.Pop().ToString());
                }
                if (operators.Count == 0)
                {
                    throw new ArgumentException("Parantheses Error");
                }
                operators.Pop();
            }
            else if (IsOperator(cCurrent))
            {
                while (operators.Count > 0 && Precedence(operators.Peek()) >= Precedence(cCurrent))
                {
                    postfix.Add(operators.Pop().ToString());
                }
                operators.Push(cCurrent);
            }

            nIndex++;
        }
        while (operators.Count > 0)
        {
            char op = operators.Pop();
            if (op == '(' || op == ')')
                throw new ArgumentException("Parentheses Error");
            postfix.Add(op.ToString());
        }

        return postfix;
    }

    private static bool IsOperator(char c)
    {
        return c == '+' || c == '-' || c == '*' || c == '/';
    }

    private static int Precedence(char op)
    {
        switch (op)
        {
            case '+':
                return 1;
            case '-':
                return 1;
            case '*':
                return 2;
            case '/':
                return 2;
            default:
                return 0;
        }
    }
    private static double EvaluatePostfix(List<string> postfix)
    {
        Stack<double> stack = new Stack<double>();

        foreach (string item in postfix)
        {
            if (double.TryParse(item, out double number))
            {
                stack.Push(number);
            }
            else
            {
                double b = stack.Pop();
                double a = stack.Pop();

                switch (item)
                {
                    case "+": stack.Push(a + b); break;
                    case "-": stack.Push(a - b); break;
                    case "*": stack.Push(a * b); break;
                    case "/": stack.Push(a / b); break;
                }
            }
        }

        return stack.Pop();
    }

    public static double Expression(string strExpression)
    {

        List<string> strPostfix = InfixToPostfix(strExpression);

        double dResult = EvaluatePostfix(strPostfix);

        return dResult;
    }
}