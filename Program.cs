using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;

namespace Task12
{
    public class MyVector<T>
    {
        private T[] elementData;
        private int elementCount;
        private int capacityIncrement;
        public MyVector(int initialCapacity, int capacityIncrement)
        {
            this.elementData = new T[initialCapacity];
            this.elementCount = 0;
            this.capacityIncrement = capacityIncrement;
        }
        public MyVector(int initialCapacity) : this(initialCapacity, 0) { }
        public MyVector() : this(10, 0) { }
        public MyVector(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            this.elementData = new T[a.Length];
            Array.Copy(a, elementData, a.Length);
            this.elementCount = a.Length;
            this.capacityIncrement = 0;
        }
        public void Add(T e)
        {
            EnsureCapacity(elementCount + 1);
            elementData[elementCount++] = e;
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            EnsureCapacity(elementCount + a.Length);
            foreach (var item in a)
            {
                elementData[elementCount++] = item;
            }
        }

        public void Clear()
        {
            for (int i = 0; i < elementCount; i++)
            {
                elementData[i] = default(T);
            }
            elementCount = 0;
        }
        public bool Contains(object o)
        {
            if (o is T item)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                        return true;
                }
            }
            return false;
        }
        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                if (!Contains(item))
                    return false;
            }
            return true;
        }
        public bool IsEmpty() => elementCount == 0;
        public bool Remove(object o)
        {
            if (o is T item)
            {
                int index = IndexOf(item);
                if (index >= 0)
                {
                    Remove(index);
                    return true;
                }
            }
            return false;
        }

        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                Remove(item);
            }
        }
        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            var retained = new List<T>();
            for (int i = 0; i < elementCount; i++)
            {
                if (Array.IndexOf(a, elementData[i]) >= 0)
                {
                    retained.Add(elementData[i]);
                }
            }
            Clear();
            foreach (var item in retained)
            {
                Add(item);
            }
        }
        public int Size() => elementCount;
        public T[] ToArray()
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null)
                return ToArray();

            if (a.Length < elementCount)
            {
                a = new T[elementCount];
            }

            Array.Copy(elementData, a, elementCount);
            if (a.Length > elementCount)
            {
                a[elementCount] = default(T);
            }
            return a;
        }
        public void Add(int index, T e)
        {
            if (index < 0 || index > elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            EnsureCapacity(elementCount + 1);
            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
            elementData[index] = e;
            elementCount++;
        }
        public void AddAll(int index, T[] a)
        {
            if (index < 0 || index > elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            EnsureCapacity(elementCount + a.Length);
            Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
            Array.Copy(a, 0, elementData, index, a.Length);
            elementCount += a.Length;
        }
        public T Get(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            return elementData[index];
        }

        public int IndexOf(object o)
        {
            if (o is T item)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                        return i;
                }
            }
            return -1;
        }
        public int LastIndexOf(object o)
        {
            if (o is T item)
            {
                for (int i = elementCount - 1; i >= 0; i--)
                {
                    if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                        return i;
                }
            }
            return -1;
        }
        public T Remove(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            T oldValue = elementData[index];
            int numMoved = elementCount - index - 1;
            if (numMoved > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numMoved);
            }
            elementData[--elementCount] = default(T);
            return oldValue;
        }
        public T Set(int index, T e)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            T oldValue = elementData[index];
            elementData[index] = e;
            return oldValue;
        }
        public MyVector<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > elementCount || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException("Некорректный диапазон индексов");

            int length = toIndex - fromIndex;
            T[] subArray = new T[length];
            Array.Copy(elementData, fromIndex, subArray, 0, length);
            return new MyVector<T>(subArray);
        }

        public T FirstElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");

            return elementData[0];
        }
        public T LastElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");

            return elementData[elementCount - 1];
        }
        public void RemoveElementAt(int pos)
        {
            Remove(pos);
        }
        public void RemoveRange(int begin, int end)
        {
            if (begin < 0 || end > elementCount || begin > end)
                throw new ArgumentOutOfRangeException("Некорректный диапазон");

            int rangeLength = end - begin;
            if (rangeLength > 0)
            {
                Array.Copy(elementData, end, elementData, begin, elementCount - end);
                int newElementCount = elementCount - rangeLength;
                Array.Clear(elementData, newElementCount, rangeLength);
                elementCount = newElementCount;
            }
        }
        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity;
                if (capacityIncrement > 0)
                {
                    newCapacity = elementData.Length + capacityIncrement;
                }
                else
                {
                    newCapacity = elementData.Length * 2;
                }

                if (newCapacity < minCapacity)
                {
                    newCapacity = minCapacity;
                }

                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, elementCount);
                elementData = newArray;
            }
        }
        public int Capacity => elementData.Length;
        public override string ToString()
        {
            if (elementCount == 0)
                return "[]";

            string result = "[";
            for (int i = 0; i < elementCount; i++)
            {
                result += elementData[i];
                if (i < elementCount - 1)
                    result += ", ";
            }
            result += "]";
            return result;
        }
    }
    public class MyStack<T> : MyVector<T>
    {
        public MyStack() : base() { }

        public MyStack(int initialCapacity) : base(initialCapacity) { }

        public MyStack(int initialCapacity, int capacityIncrement)
            : base(initialCapacity, capacityIncrement) { }

        public MyStack(T[] a) : base(a) { }

        public void Push(T item)
        {
            Add(item);
        }
        public T Pop()
        {
            if (Empty())
                throw new InvalidOperationException("Стек пуст.");
            return Remove(Size() - 1);
        }
        public T Peek()
        {
            if (Empty())
                throw new InvalidOperationException("Стек пуст.");
            return Get(Size() - 1);
        }
        public bool Empty()
        {
            return IsEmpty();
        }
        public int Search(T item)
        {
            int depth = 1;
            for (int i = Size() - 1; i >= 0; i--)
            {
                T currentItem = Get(i);

                if (EqualityComparer<T>.Default.Equals(currentItem, item))
                    return depth;

                depth++;
            }

            return -1;
        }
        public override string ToString()
        {
            if (Empty())
                return "Стек [пуст]";

            string result = "Стек [";
            for (int i = 0; i < Size(); i++)
            {
                result += Get(i);
                if (i < Size() - 1)
                    result += ", ";
            }
            result += "]";
            return result;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            string expression;
            if (args.Length > 0)
            {
                expression = string.Join(" ", args);
                Console.WriteLine("Выражение из аргументов командной строки:");
                Console.WriteLine(expression);
            }
            else
            {
                Console.WriteLine("Введите выражение:");
                expression = Console.ReadLine();
            }

            MyVector<string> tokens = Tokenize(expression);
            Dictionary<string, double> vars = ReadVal(tokens);
            MyVector<string> rpn = ConvertToRPN(tokens);
            double result = EvaluateRPN(rpn, vars);
            Console.WriteLine("Результат: " + result);
        }

        static MyVector<string> Tokenize(string expr)
        {
            MyVector<string> tokens = new MyVector<string>();
            int i = 0;

            while (i < expr.Length)
            {
                char c = expr[i];
                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }
                if (char.IsDigit(c) || c == '.')
                {
                    int start = i;
                    i++;
                    while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                    {
                        i++;
                    }
                    tokens.Add(expr.Substring(start, i - start));
                    continue;
                }
                if (char.IsLetter(c))
                {
                    int start = i;
                    i++;
                    while (i < expr.Length && char.IsLetter(expr[i]))
                    {
                        i++;
                    }
                    tokens.Add(expr.Substring(start, i - start));
                    continue;
                }
                tokens.Add(c.ToString());
                i++;
            }

            return tokens;
        }

        static Dictionary<string, double> ReadVal(MyVector<string> tokens)
        {
            Dictionary<string, double> values = new Dictionary<string, double>();
            string[] functions = {
                "sqrt", "abs", "sign", "sin", "cos", "tan",
                "ln", "log", "min", "max", "mod", "div", "exp", "trunc"
            };

            string[] operators = { "+", "-", "*", "/", "^", "(", ")", "," };

            for (int i = 0; i < tokens.Size(); i++)
            {
                string token = tokens.Get(i);

                if (IsIdentifier(token))
                {
                    bool isFunction = false;
                    for (int j = 0; j < functions.Length; j++)
                    {
                        if (functions[j].Equals(token, StringComparison.OrdinalIgnoreCase))
                        {
                            isFunction = true;
                            break;
                        }
                    }
                    bool isOperator = false;
                    for (int j = 0; j < operators.Length; j++)
                    {
                        if (operators[j] == token)
                        {
                            isOperator = true;
                            break;
                        }
                    }

                    if (!isFunction && !isOperator && !values.ContainsKey(token))
                    {
                        Console.Write($"Введите значение для переменной {token}: ");
                        string input = Console.ReadLine();
                        if (double.TryParse(input, out double val))
                        {
                            values[token] = val;
                        }
                        else
                        {
                            Console.WriteLine("Некорректное число, используется 0");
                            values[token] = 0;
                        }
                    }
                }
            }

            return values;
        }

        static bool IsIdentifier(string token)
        {
            if (string.IsNullOrEmpty(token)) return false;
            return char.IsLetter(token[0]);
        }
        static MyVector<string> ConvertToRPN(MyVector<string> tokens)
        {
            MyVector<string> output = new MyVector<string>();
            MyStack<string> oper = new MyStack<string>();

            for (int i = 0; i < tokens.Size(); i++)
            {
                string token = tokens.Get(i);

                if (IsNumber(token) || IsVariable(token))
                {
                    output.Add(token);
                }
                else if (IsFunction(token))
                {
                    oper.Push(token);
                }
                else if (token == "(")
                {
                    oper.Push(token);
                }
                else if (token == ")")
                {
                    while (!oper.Empty() && oper.Peek() != "(")
                    {
                        output.Add(oper.Pop());
                    }

                    if (oper.Empty())
                    {
                        throw new Exception("нет второй скобки");
                    }

                    oper.Pop();

                    if (!oper.Empty() && IsFunction(oper.Peek()))
                    {
                        output.Add(oper.Pop());
                    }
                }
                else if (IsOperator(token))
                {
                    while (!oper.Empty() && oper.Peek() != "(" &&
                           GetPrecedence(oper.Peek()) >= GetPrecedence(token))
                    {
                        output.Add(oper.Pop());
                    }
                    oper.Push(token);
                }
                else if (token == ",")
                {
                    while (!oper.Empty() && oper.Peek() != "(")
                    {
                        output.Add(oper.Pop());
                    }
                }
            }

            while (!oper.Empty())
            {
                string op = oper.Pop();
                if (op == "(" || op == ")")
                {
                    throw new Exception("нет второй скобки");
                }
                output.Add(op);
            }

            return output;
        }

        static bool IsNumber(string token)
        {
            return double.TryParse(token, out _);
        }

        static bool IsVariable(string token)
        {
            return IsIdentifier(token) && !IsFunction(token) && !IsOperator(token) &&
                   token != "(" && token != ")" && token != ",";
        }

        static bool IsFunction(string token)
        {
            token = token.ToLower();
            return token == "sqrt" || token == "abs" || token == "sign" ||
                   token == "sin" || token == "cos" || token == "tan" ||
                   token == "ln" || token == "log" || token == "min" ||
                   token == "max" || token == "exp" || token == "trunc";
        }

        static bool IsOperator(string token)
        {
            return token == "+" || token == "-" || token == "*" ||
                   token == "/" || token == "^" || token == "mod" || token == "div";
        }

        static int GetPrecedence(string op)
        {
            if (op == "^") return 4;
            if (op == "*" || op == "/" || op == "mod" || op == "div") return 3;
            if (op == "+" || op == "-") return 2;
            return 0;
        }
        static double EvaluateRPN(MyVector<string> rpn, Dictionary<string, double> vars)
        {
            MyStack<double> stack = new MyStack<double>();

            for (int i = 0; i < rpn.Size(); i++)
            {
                string token = rpn.Get(i);

                if (IsNumber(token))
                {
                    stack.Push(double.Parse(token));
                }
                else if (vars.ContainsKey(token))
                {
                    stack.Push(vars[token]);
                }
                else if (IsFunction(token))
                {
                    Function(stack, token.ToLower());
                }
                else if (IsOperator(token))
                {
                    Operator(stack, token);
                }
            }

            if (stack.Size() != 1)
            {
                throw new Exception("Некорректное выражение");
            }

            return stack.Pop();
        }

        static void Operator(MyStack<double> stack, string op)
        {
            if (stack.Size() < 2)
            {
                throw new Exception($"Недостаточно операндов для операции {op}");
            }

            double b = stack.Pop();
            double a = stack.Pop();
            double result;

            switch (op)
            {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/":
                    if (Math.Abs(b) < 0.0000001)
                        throw new DivideByZeroException("Деление на ноль");
                    result = a / b;
                    break;
                case "^": result = Math.Pow(a, b); break;
                case "mod":
                    if (Math.Abs(b) < 0.0000001)
                        throw new DivideByZeroException("Деление на ноль");
                    result = a % b;
                    break;
                case "div":
                    if (Math.Abs(b) < 0.0000001)
                        throw new DivideByZeroException("Деление на ноль");
                    result = Math.Truncate(a / b);
                    break;
                default: throw new Exception($"Неизвестный оператор: {op}");
            }

            stack.Push(result);
        }

        static void Function(MyStack<double> stack, string func)
        {
            double result;
            if (func == "min" || func == "max" || func == "mod" || func == "div")
            {
                if (stack.Size() < 2)
                {
                    throw new Exception($"Недостаточно аргументов для функции {func}");
                }

                double b = stack.Pop();
                double a = stack.Pop();

                switch (func)
                {
                    case "min": result = Math.Min(a, b); break;
                    case "max": result = Math.Max(a, b); break;
                    case "mod":
                        if (Math.Abs(b) < 0.0000001)
                            throw new DivideByZeroException("Деление на ноль в mod");
                        result = a % b;
                        break;
                    case "div":
                        if (Math.Abs(b) < 0.0000001)
                            throw new DivideByZeroException("Деление на ноль в div");
                        result = Math.Truncate(a / b);
                        break;
                    default: throw new Exception($"Неизвестная функция: {func}");
                }
            }
            else
            {
                if (stack.Size() < 1)
                {
                    throw new Exception($"Недостаточно аргументов для функции {func}");
                }

                double x = stack.Pop();

                switch (func)
                {
                    case "sqrt":
                        if (x < 0) throw new Exception("Квадратный корень из отрицательного числа");
                        result = Math.Sqrt(x);
                        break;
                    case "abs": result = Math.Abs(x); break;
                    case "sign": result = Math.Sign(x); break;
                    case "sin": result = Math.Sin(x); break;
                    case "cos": result = Math.Cos(x); break;
                    case "tan": result = Math.Tan(x); break;
                    case "ln":
                        if (x <= 0) throw new Exception("Логарифм неположительного числа");
                        result = Math.Log(x);
                        break;
                    case "log":
                        if (x <= 0) throw new Exception("Логарифм неположительного числа");
                        result = Math.Log10(x);
                        break;
                    case "exp": result = Math.Exp(x); break;
                    case "trunc": result = Math.Truncate(x); break;
                    default: throw new Exception($"Неизвестная функция: {func}");
                }
            }
            stack.Push(result);
        }
    }
}