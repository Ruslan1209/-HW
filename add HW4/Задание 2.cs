// Задание 2. Слово в цифру
// Пользователь вводит слово (например five), программа выводит цифру 5

while (true)
{
    Console.WriteLine("=== СЛОВО В ЦИФРУ ===");
    Console.Write("Введите слово - цифру от 0 до 9 (или exit для выхода): ");
    string word = Console.ReadLine();

    if (word == "exit")
    {
        break;
    }

    switch (word)
    {
        case "zero":  Console.WriteLine("0"); break;
        case "one":   Console.WriteLine("1"); break;
        case "two":   Console.WriteLine("2"); break;
        case "three": Console.WriteLine("3"); break;
        case "four":  Console.WriteLine("4"); break;
        case "five":  Console.WriteLine("5"); break;
        case "six":   Console.WriteLine("6"); break;
        case "seven": Console.WriteLine("7"); break;
        case "eight": Console.WriteLine("8"); break;
        case "nine":  Console.WriteLine("9"); break;
        default:
            Console.WriteLine("Ошибка: такого слова нет! Введите слово от zero до nine.");
            break;
    }

    Console.WriteLine();
}
