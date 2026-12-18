using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите выражение (например 5 + 3 - 2): ");
        string input = Console.ReadLine();

        input = input.Replace(" ", "");

        double result = 0;
        int sign = 1;          
        string number = "";    

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (c == '+')
            {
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
                number = number + c;
            }
        }

        if (number != "")
        {
            result = result + sign * Convert.ToDouble(number);
        }

        Console.WriteLine("Результат: " + result);
    }
}
