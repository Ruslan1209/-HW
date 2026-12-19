// Задание 4. Логическое выражение
// Пользователь вводит строку типа "3 > 2", программа выводит true или false

while (true)
{
    Console.WriteLine("=== ЛОГИЧЕСКОЕ ВЫРАЖЕНИЕ ===");
    Console.Write("Введите выражение (или exit для выхода): ");
    string input = Console.ReadLine();

    if (input == "exit")
    {
        break;
    }

    try
    {
        int result = Evaluate(input);
        Console.WriteLine("Результат: " + (result == 1 ? "true" : "false"));
    }
    catch (FormatException)
    {
        // Число введено неправильно
        Console.WriteLine("Ошибка: неправильное число!");
    }
    catch (OverflowException)
    {
        // Число слишком большое для типа int
        Console.WriteLine("Ошибка: число выходит за границы типа int!");
    }
    catch (ArgumentException ex)
    {
        // Нет оператора или пустая строка
        Console.WriteLine("Ошибка: " + ex.Message);
    }

    Console.WriteLine();
}

// Функция разбивает строку и сравнивает числа
int Evaluate(string expression)
{
    // Сначала ищем двухсимвольные операторы,
    // чтобы "3 <= 5" не принять за "3 < 5"
    string[] twoCharOps = { "<=", ">=", "==", "!=" };
    string[] oneCharOps = { "<", ">" };

    foreach (string op in twoCharOps)
    {
        int pos = expression.IndexOf(op);
        if (pos >= 0)
        {
            string left = expression.Substring(0, pos).Trim();
            string right = expression.Substring(pos + op.Length).Trim();
            int a = int.Parse(left);
            int b = int.Parse(right);

            if (op == "<=") return a <= b ? 1 : 0;
            if (op == ">=") return a >= b ? 1 : 0;
            if (op == "==") return a == b ? 1 : 0;
            if (op == "!=") return a != b ? 1 : 0;
        }
    }

    foreach (string op in oneCharOps)
    {
        int pos = expression.IndexOf(op);
        if (pos >= 0)
        {
            string left = expression.Substring(0, pos).Trim();
            string right = expression.Substring(pos + op.Length).Trim();
            int a = int.Parse(left);
            int b = int.Parse(right);

            if (op == "<") return a < b ? 1 : 0;
            if (op == ">") return a > b ? 1 : 0;
        }
    }

    throw new ArgumentException("В строке нет оператора <, >, <=, >=, == или !=!");
}
