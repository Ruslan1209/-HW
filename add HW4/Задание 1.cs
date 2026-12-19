using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("=== КАЛЬКУЛЯТОР СИСТЕМ СЧИСЛЕНИЯ ===");
            Console.WriteLine("1 - из десятичной в двоичную");
            Console.WriteLine("2 - из двоичной в десятичную");
            Console.WriteLine("3 - из десятичной в восьмеричную");
            Console.WriteLine("4 - из восьмеричной в десятичную");
            Console.WriteLine("5 - из десятичной в шестнадцатеричную");
            Console.WriteLine("6 - из шестнадцатеричной в десятичную");
            Console.WriteLine("0 - выход");
            Console.Write("Выберите пункт меню: ");
            string menu = Console.ReadLine();
            Console.WriteLine();

            if (menu == "0")
            {
                Console.WriteLine("Выход из программы.");
                break;
            }

            int baseFrom = 0;
            int baseTo = 0;

            switch (menu)
            {
                case "1": baseFrom = 10; baseTo = 2; break;
                case "2": baseFrom = 2; baseTo = 10; break;
                case "3": baseFrom = 10; baseTo = 8; break;
                case "4": baseFrom = 8; baseTo = 10; break;
                case "5": baseFrom = 10; baseTo = 16; break;
                case "6": baseFrom = 16; baseTo = 10; break;
                default:
                    Console.WriteLine("Такого пункта в меню нет!\n");
                    continue;
            }

            Console.Write("Введите число в исходной системе счисления: ");
            string input = Console.ReadLine();

            try
            {
                int number = Convert.ToInt32(input, baseFrom);
                string result = Convert.ToString(number, baseTo);
                Console.WriteLine("Результат: " + result);
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: это не число в выбранной системе счисления!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число выходит за границы типа int!");
            }

            Console.WriteLine();
        }
    }
}
