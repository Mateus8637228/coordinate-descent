using System;
using System.Collections.Generic;
using System.Globalization;

namespace coordinate_descent
{
    /// <summary>
    /// Рекурсивный парсер и вычислитель математических выражений от двух переменных f(x, y).
    /// Поддерживает арифметику (+, -, *, /, ^), неявное умножение (2x, 3(x+1)),
    /// константы (pi, e) и основные математические функции.
    /// </summary>
    public class MathExpressionParser
    {
        private enum TokenType
        {
            Number,
            Identifier,
            Plus,
            Minus,
            Multiply,
            Divide,
            Power,
            LeftParen,
            RightParen,
            Comma,
            End
        }

        private struct Token
        {
            public TokenType Type;
            public string Text;
            public double NumberValue;
            public int Position;
        }

        private abstract class ExprNode
        {
            public abstract double Evaluate(double x, double y);
        }

        private sealed class NumberNode : ExprNode
        {
            private readonly double _value;
            public NumberNode(double value) { _value = value; }
            public override double Evaluate(double x, double y) { return _value; }
        }

        private sealed class VariableNode : ExprNode
        {
            private readonly bool _isX;
            public VariableNode(bool isX) { _isX = isX; }
            public override double Evaluate(double x, double y) { return _isX ? x : y; }
        }

        private sealed class UnaryNode : ExprNode
        {
            private readonly bool _negate;
            private readonly ExprNode _operand;
            public UnaryNode(bool negate, ExprNode operand)
            {
                _negate = negate;
                _operand = operand;
            }
            public override double Evaluate(double x, double y)
            {
                double v = _operand.Evaluate(x, y);
                return _negate ? -v : v;
            }
        }

        private sealed class BinaryNode : ExprNode
        {
            private readonly TokenType _op;
            private readonly ExprNode _left;
            private readonly ExprNode _right;
            public BinaryNode(TokenType op, ExprNode left, ExprNode right)
            {
                _op = op;
                _left = left;
                _right = right;
            }

            public override double Evaluate(double x, double y)
            {
                double l = _left.Evaluate(x, y);
                double r = _right.Evaluate(x, y);
                switch (_op)
                {
                    case TokenType.Plus: return l + r;
                    case TokenType.Minus: return l - r;
                    case TokenType.Multiply: return l * r;
                    case TokenType.Divide: return l / r;
                    case TokenType.Power: return Math.Pow(l, r);
                    default: throw new InvalidOperationException("Неизвестный оператор.");
                }
            }
        }

        private sealed class FunctionNode : ExprNode
        {
            private readonly string _name;
            private readonly List<ExprNode> _args;
            public FunctionNode(string name, List<ExprNode> args)
            {
                _name = name;
                _args = args;
            }

            public override double Evaluate(double x, double y)
            {
                double a = _args[0].Evaluate(x, y);
                switch (_name)
                {
                    case "sin": return Math.Sin(a);
                    case "cos": return Math.Cos(a);
                    case "tan":
                    case "tg": return Math.Tan(a);
                    case "cot":
                    case "ctg": return 1.0 / Math.Tan(a);
                    case "asin":
                    case "arcsin": return Math.Asin(a);
                    case "acos":
                    case "arccos": return Math.Acos(a);
                    case "atan":
                    case "arctg": return Math.Atan(a);
                    case "sinh":
                    case "sh": return Math.Sinh(a);
                    case "cosh":
                    case "ch": return Math.Cosh(a);
                    case "tanh":
                    case "th": return Math.Tanh(a);
                    case "exp": return Math.Exp(a);
                    case "ln":
                    case "log":
                        if (_args.Count == 2)
                        {
                            double b = _args[1].Evaluate(x, y);
                            return Math.Log(a, b);
                        }
                        return Math.Log(a);
                    case "log10":
                    case "lg": return Math.Log10(a);
                    case "sqrt": return Math.Sqrt(a);
                    case "abs": return Math.Abs(a);
                    case "sign": return Math.Sign(a);
                    case "pow": return Math.Pow(a, _args[1].Evaluate(x, y));
                    case "min": return Math.Min(a, _args[1].Evaluate(x, y));
                    case "max": return Math.Max(a, _args[1].Evaluate(x, y));
                    default:
                        throw new InvalidOperationException("Неизвестная функция: " + _name);
                }
            }
        }

        private List<Token> _tokens;
        private int _pos;
        private ExprNode _root;

        public string Expression { get; private set; }

        public MathExpressionParser(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                throw new FormatException("Выражение функции f(x, y) не может быть пустым.");
            }

            Expression = expression.Trim();
            _tokens = Tokenize(Expression);
            _tokens = InsertImplicitMultiplication(_tokens);
            _pos = 0;
            _root = ParseAddSub();

            if (Current.Type != TokenType.End)
            {
                if (Current.Type == TokenType.Comma)
                {
                    throw new FormatException(string.Format(
                        "Неожиданная запятая «,» в позиции {0}. Для дробных чисел в формуле используйте точку (например, 1.5), а запятую — только для аргументов функций pow(a, b), min(a, b), max(a, b).",
                        Current.Position + 1));
                }
                throw new FormatException(string.Format(
                    "Неожиданный символ «{0}» в позиции {1}. Возможно, пропущен арифметический оператор (+, -, *, /, ^).",
                    Current.Text, Current.Position + 1));
            }
        }

        public double Evaluate(double x, double y)
        {
            return _root.Evaluate(x, y);
        }

        private Token Current
        {
            get { return _tokens[_pos]; }
        }

        private Token Consume()
        {
            Token t = _tokens[_pos];
            if (_pos < _tokens.Count - 1)
            {
                _pos++;
            }
            return t;
        }

        private static List<Token> Tokenize(string input)
        {
            List<Token> result = new List<Token>();
            int i = 0;
            int n = input.Length;

            while (i < n)
            {
                char c = input[i];
                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                if (char.IsDigit(c) || c == '.')
                {
                    int start = i;
                    bool hasDot = (c == '.');
                    i++;
                    while (i < n && (char.IsDigit(input[i]) || (!hasDot && input[i] == '.')))
                    {
                        if (input[i] == '.') hasDot = true;
                        i++;
                    }
                    // Научная нотация (например, 1e-5 или 2.5E+3)
                    if (i < n && (input[i] == 'e' || input[i] == 'E'))
                    {
                        int expPos = i;
                        i++;
                        if (i < n && (input[i] == '+' || input[i] == '-'))
                        {
                            i++;
                        }
                        if (i < n && char.IsDigit(input[i]))
                        {
                            while (i < n && char.IsDigit(input[i]))
                            {
                                i++;
                            }
                        }
                        else
                        {
                            // Это была не экспонента, а, например, 2e (2 * e)
                            i = expPos;
                        }
                    }

                    string numStr = input.Substring(start, i - start);
                    double value;
                    if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    {
                        throw new FormatException(string.Format(
                            "Некорректное число «{0}» в позиции {1}.", numStr, start + 1));
                    }
                    result.Add(new Token
                    {
                        Type = TokenType.Number,
                        Text = numStr,
                        NumberValue = value,
                        Position = start
                    });
                    continue;
                }

                if (char.IsLetter(c) || c == '_')
                {
                    int start = i;
                    i++;
                    while (i < n && (char.IsLetterOrDigit(input[i]) || input[i] == '_'))
                    {
                        i++;
                    }
                    string ident = input.Substring(start, i - start).ToLowerInvariant();
                    result.Add(new Token
                    {
                        Type = TokenType.Identifier,
                        Text = ident,
                        Position = start
                    });
                    continue;
                }

                int pos = i;
                i++;
                switch (c)
                {
                    case '+':
                        result.Add(new Token { Type = TokenType.Plus, Text = "+", Position = pos });
                        break;
                    case '-':
                    case '−':
                        result.Add(new Token { Type = TokenType.Minus, Text = "-", Position = pos });
                        break;
                    case '*':
                    case '·':
                    case '×':
                        result.Add(new Token { Type = TokenType.Multiply, Text = "*", Position = pos });
                        break;
                    case '/':
                        result.Add(new Token { Type = TokenType.Divide, Text = "/", Position = pos });
                        break;
                    case '^':
                        result.Add(new Token { Type = TokenType.Power, Text = "^", Position = pos });
                        break;
                    case '(':
                        result.Add(new Token { Type = TokenType.LeftParen, Text = "(", Position = pos });
                        break;
                    case ')':
                        result.Add(new Token { Type = TokenType.RightParen, Text = ")", Position = pos });
                        break;
                    case ',':
                    case ';':
                        result.Add(new Token { Type = TokenType.Comma, Text = ",", Position = pos });
                        break;
                    default:
                        throw new FormatException(string.Format(
                            "Недопустимый символ «{0}» в позиции {1}.", c, pos + 1));
                }
            }

            result.Add(new Token { Type = TokenType.End, Text = "", Position = n });
            return result;
        }

        private static bool IsKnownFunction(string name)
        {
            switch (name)
            {
                case "sin":
                case "cos":
                case "tan":
                case "tg":
                case "cot":
                case "ctg":
                case "asin":
                case "arcsin":
                case "acos":
                case "arccos":
                case "atan":
                case "arctg":
                case "sinh":
                case "sh":
                case "cosh":
                case "ch":
                case "tanh":
                case "th":
                case "exp":
                case "ln":
                case "log":
                case "log10":
                case "lg":
                case "sqrt":
                case "abs":
                case "sign":
                case "pow":
                case "min":
                case "max":
                    return true;
                default:
                    return false;
            }
        }

        private static List<Token> InsertImplicitMultiplication(List<Token> tokens)
        {
            List<Token> output = new List<Token>(tokens.Count);
            for (int i = 0; i < tokens.Count; i++)
            {
                Token curr = tokens[i];
                output.Add(curr);

                if (i + 1 >= tokens.Count) break;
                Token next = tokens[i + 1];

                // Запрещаем два числа подряд через пробел (например, "1 3 1 3 5")
                if (curr.Type == TokenType.Number && next.Type == TokenType.Number)
                {
                    throw new FormatException(string.Format(
                        "Пропущен оператор между числами «{0}» и «{1}» (позиция {2}).",
                        curr.Text, next.Text, next.Position + 1));
                }

                // Запрещаем переменную/скобку сразу перед числом (например, "x 2" или "(x) 3")
                if ((curr.Type == TokenType.RightParen ||
                     (curr.Type == TokenType.Identifier && !IsKnownFunction(curr.Text))) &&
                    next.Type == TokenType.Number)
                {
                    throw new FormatException(string.Format(
                        "Пропущен оператор между «{0}» и числом «{1}» (позиция {2}).",
                        curr.Text, next.Text, next.Position + 1));
                }

                // Разрешаем неявное умножение только в стандартных математических записях:
                // 2x, 2sin(x), 2(x+1), (x-1)(y+2), (x-1)sin(y)
                bool allowImplicitMul =
                    (curr.Type == TokenType.Number &&
                     (next.Type == TokenType.Identifier || next.Type == TokenType.LeftParen)) ||
                    (curr.Type == TokenType.RightParen &&
                     (next.Type == TokenType.LeftParen || next.Type == TokenType.Identifier));

                if (allowImplicitMul)
                {
                    output.Add(new Token
                    {
                        Type = TokenType.Multiply,
                        Text = "*",
                        Position = next.Position
                    });
                }
            }
            return output;
        }

        private ExprNode ParseAddSub()
        {
            ExprNode node = ParseMulDiv();
            while (Current.Type == TokenType.Plus || Current.Type == TokenType.Minus)
            {
                TokenType op = Consume().Type;
                ExprNode right = ParseMulDiv();
                node = new BinaryNode(op, node, right);
            }
            return node;
        }

        private ExprNode ParseMulDiv()
        {
            ExprNode node = ParseUnary();
            while (Current.Type == TokenType.Multiply || Current.Type == TokenType.Divide)
            {
                TokenType op = Consume().Type;
                ExprNode right = ParseUnary();
                node = new BinaryNode(op, node, right);
            }
            return node;
        }

        private ExprNode ParseUnary()
        {
            if (Current.Type == TokenType.Plus)
            {
                Consume();
                return ParseUnary();
            }
            if (Current.Type == TokenType.Minus)
            {
                Consume();
                return new UnaryNode(true, ParseUnary());
            }
            return ParsePower();
        }

        private ExprNode ParsePower()
        {
            ExprNode baseNode = ParsePrimary();
            if (Current.Type == TokenType.Power)
            {
                Consume();
                // Правоассоциативность: 2^3^2 = 2^(3^2), а -x^2 = -(x^2)
                ExprNode expNode = ParseUnary();
                return new BinaryNode(TokenType.Power, baseNode, expNode);
            }
            return baseNode;
        }

        private ExprNode ParsePrimary()
        {
            Token t = Current;

            if (t.Type == TokenType.Number)
            {
                Consume();
                return new NumberNode(t.NumberValue);
            }

            if (t.Type == TokenType.Identifier)
            {
                Consume();
                if (t.Text == "x") return new VariableNode(true);
                if (t.Text == "y") return new VariableNode(false);
                if (t.Text == "pi") return new NumberNode(Math.PI);
                if (t.Text == "e") return new NumberNode(Math.E);

                if (IsKnownFunction(t.Text))
                {
                    if (Current.Type != TokenType.LeftParen)
                    {
                        throw new FormatException(string.Format(
                            "После функции «{0}» ожидается открывающая скобка «(» (позиция {1}).",
                            t.Text, Current.Position + 1));
                    }
                    Consume(); // '('

                    List<ExprNode> args = new List<ExprNode>();
                    if (Current.Type == TokenType.RightParen)
                    {
                        throw new FormatException(string.Format(
                            "Функция «{0}» требует аргументы (позиция {1}).",
                            t.Text, t.Position + 1));
                    }

                    args.Add(ParseAddSub());
                    while (Current.Type == TokenType.Comma)
                    {
                        Consume();
                        args.Add(ParseAddSub());
                    }

                    if (Current.Type != TokenType.RightParen)
                    {
                        throw new FormatException(string.Format(
                            "Ожидается закрывающая скобка «)» для функции «{0}» (позиция {1}).",
                            t.Text, Current.Position + 1));
                    }
                    Consume(); // ')'

                    ValidateFunctionArgCount(t.Text, args.Count, t.Position);
                    return new FunctionNode(t.Text, args);
                }

                throw new FormatException(string.Format(
                    "Неизвестный идентификатор «{0}» в позиции {1}. Используйте переменные x, y, константы pi, e или стандартные функции.",
                    t.Text, t.Position + 1));
            }

            if (t.Type == TokenType.LeftParen)
            {
                Consume();
                ExprNode inner = ParseAddSub();
                if (Current.Type != TokenType.RightParen)
                {
                    throw new FormatException(string.Format(
                        "Не найдена закрывающая скобка «)» в позиции {0}.",
                        Current.Position + 1));
                }
                Consume();
                return inner;
            }

            throw new FormatException(string.Format(
                "Неожиданный токен «{0}» в позиции {1}.",
                string.IsNullOrEmpty(t.Text) ? "конец выражения" : t.Text,
                t.Position + 1));
        }

        private static void ValidateFunctionArgCount(string name, int count, int pos)
        {
            if (name == "pow" || name == "min" || name == "max")
            {
                if (count != 2)
                {
                    throw new FormatException(string.Format(
                        "Функция «{0}» принимает ровно 2 аргумента (позиция {1}).", name, pos + 1));
                }
            }
            else if (name == "log" || name == "ln")
            {
                if (count < 1 || count > 2)
                {
                    throw new FormatException(string.Format(
                        "Функция «{0}» принимает 1 или 2 аргумента (позиция {1}).", name, pos + 1));
                }
            }
            else if (count != 1)
            {
                throw new FormatException(string.Format(
                    "Функция «{0}» принимает ровно 1 аргумент (позиция {1}).", name, pos + 1));
            }
        }
    }
}
