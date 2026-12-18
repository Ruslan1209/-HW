using System;

class Program
{
    // Метод шифрует строку шифром Цезаря со сдвигом shift
    static string Encrypt(string text, int shift)
    {
        string result = "";

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            // Сдвигаем только английские буквы, остальные оставляем как есть
            if (c >= 'a' && c <= 'z')
            {
                c = (char)('a' + (c - 'a' + shift + 26) % 26);
            }
            else if (c >= 'A' && c <= 'Z')
            {
                c = (char)('A' + (c - 'A' + shift + 26) % 26);
            }

            result = result + c;
        }

        return result;
    }

    // Метод расшифровывает строку — сдвигаем назад
    static string Decrypt(string text, int shift)
    {
        return Encrypt(text, -shift);
    }

    static void Main()
    {
        Console.Write("Введите строку: ");
        string text = Console.ReadLine();

        Console.Write("Введите сдвиг (например 3): ");
        int shift = Convert.ToInt32(Console.ReadLine());

        string encrypted = Encrypt(text, shift);
        Console.WriteLine("Зашифрованная строка: " + encrypted);

        string decrypted = Decrypt(encrypted, shift);
        Console.WriteLine("Расшифрованная строка: " + decrypted);
    }
}
