using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите выражение (например 5 + 3 - 2): ");
        string input = Console.ReadLine();

        // Убираем все пробелы, чтобы было проще считать
        input = input.Replace(" ", "");

        double result = 0;
        int sign = 1;          // знак текущего числа: 1 = плюс, -1 = минус
        string number = "";    // набираем цифры текущего числа

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (c == '+')
            {
                // число закончилось — добавляем его к результату
                if (number != "")
                {
                    result = result + sign * Convert.ToDouble(number);
                    number = "";
                }
                sign = 1;
            }
            else if (c == '-')
            {
                if (number != "")
                {
                    result = result + sign * Convert.ToDouble(number);
                    number = "";
                }
                sign = -1;
            }
            else
            {
                // это цифра или точка — добавляем к текущему числу
                number = number + c;
            }
        }

        // добавляем самое последнее число
        if (number != "")
        {
            result = result + sign * Convert.ToDouble(number);
        }

        Console.WriteLine("Результат: " + result);
    }
}
