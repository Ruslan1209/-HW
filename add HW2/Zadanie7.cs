using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите текст: ");
        string text = Console.ReadLine();

        Console.Write("Введите недопустимое слово: ");
        string badWord = Console.ReadLine();

        int count = 0;   // сколько раз заменили слово
        string result = "";
        string word = ""; // набираем текущее слово

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            // пробел и знаки препинания означают конец слова
            if (c == ' ' || c == ',' || c == '.' || c == '!' || c == '?' || c == ';' || c == ':')
            {
                if (word != "")
                {
                    if (word.ToLower() == badWord.ToLower())
                    {
                        result = result + "***";
                        count++;
                    }
                    else
                    {
                        result = result + word;
                    }
                    word = "";
                }
                result = result + c;
            }
            else
            {
                word = word + c;
            }
        }

        // проверяем последнее слово в конце текста
        if (word != "")
        {
            if (word.ToLower() == badWord.ToLower())
            {
                result = result + "***";
                count++;
            }
            else
            {
                result = result + word;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(result);
        Console.WriteLine();
        Console.WriteLine("Статистика: " + count + " замены(замена) слова " + badWord);
    }
}
