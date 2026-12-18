using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите текст: ");
        string text = Console.ReadLine();

        string result = "";
        bool newSentence = true; // мы в начале предложения?

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (newSentence && char.IsLetter(c))
            {
                // первая буква предложения — делаем заглавной
                result = result + char.ToUpper(c);
                newSentence = false;
            }
            else
            {
                result = result + c;
            }

            // точка, вопросительный или восклицательный знак = конец предложения
            if (c == '.' || c == '!' || c == '?')
            {
                newSentence = true;
            }
        }

        Console.WriteLine("Результат:");
        Console.WriteLine(result);
    }
}
