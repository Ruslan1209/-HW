using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введите выражение (например, 3 > 2): ");
            string input = Console.ReadLine().Replace(" ", "");

            int pos;
            int leftNumber;
            int rightNumber;
            string op;

            if (input.Contains("<="))
            {
                op = "<=";
                pos = input.IndexOf("<=");
            }
            else if (input.Contains(">="))
            {
                op = ">=";
                pos = input.IndexOf(">=");
            }
            else if (input.Contains("=="))
            {
                op = "==";
                pos = input.IndexOf("==");
            }
            else if (input.Contains("!="))
            {
                op = "!=";
                pos = input.IndexOf("!=");
            }
            else if (input.Contains("<"))
            {
                op = "<";
                pos = input.IndexOf("<");
            }
            else if (input.Contains(">"))
            {
                op = ">";
                pos = input.IndexOf(">");
            }
            else
            {
                throw new ArgumentException("В строке нет оператора сравнения!");
            }

            string leftPart = input.Substring(0, pos);
            string rightPart = input.Substring(pos + op.Length);

            leftNumber = int.Parse(leftPart);
            rightNumber = int.Parse(rightPart);

            bool result = false;

            switch (op)
            {
                case "<": result = leftNumber < rightNumber; break;
                case ">": result = leftNumber > rightNumber; break;
                case "<=": result = leftNumber <= rightNumber; break;
                case ">=": result = leftNumber >= rightNumber; break;
                case "==": result = leftNumber == rightNumber; break;
                case "!=": result = leftNumber != rightNumber; break;
            }

            Console.WriteLine("Результат: " + result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: в выражении должно быть только два целых числа и оператор!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}
