using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите текст: ");
        string text = Console.ReadLine();

        Console.Write("Введите недопустимое слово: ");
        string badWord = Console.ReadLine();

        int count = 0;  
        string result = "";
        string word = ""; 

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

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
