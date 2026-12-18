using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите текст: ");
        string text = Console.ReadLine();

        string result = "";
        bool newSentence = true;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (newSentence && char.IsLetter(c))
            {
                result = result + char.ToUpper(c);
                newSentence = false;
            }
            else
            {
                result = result + c;
            }

            if (c == '.' || c == '!' || c == '?')
            {
                newSentence = true;
            }
        }

        Console.WriteLine("Результат:");
        Console.WriteLine(result);
    }
}
