// Задание 1. Калькулятор перевода чисел между системами счисления
// Меню: 1 - из 10-й в 2-ю, 2 - из 2-й в 10-ю,
//       3 - из 10-й в 8-ю, 4 - из 8-й в 10-ю,
//       5 - из 10-й в 16-ю, 6 - из 16-й в 10-ю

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

    // baseFrom - из какой системы, baseTo - в какую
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
        // Переводим введённый текст в число
        int number = Convert.ToInt32(input, baseFrom);

        // Переводим число в нужную систему счисления
        string result = Convert.ToString(number, baseTo);

        Console.WriteLine("Результат: " + result);
    }
    catch (FormatException)
    {
        // Число не подходит для выбранной системы (например, "2" в двоичной)
        Console.WriteLine("Ошибка: это не число в выбранной системе счисления!");
    }
    catch (OverflowException)
    {
        // Число слишком большое или слишком маленькое для типа int
        Console.WriteLine("Ошибка: число выходит за границы типа int!");
    }

    Console.WriteLine();
}
