using System;

class Zadanie2
{
    // Метод возвращает true, если число - палиндром
    static bool IsPalindrome(int number)
    {
        string text = number.ToString();        

        // идём с двух концов строки навстречу друг другу
        for (int i = 0; i < text.Length / 2; i++)
        {
            if (text[i] != text[text.Length - 1 - i])
            {
                return false;                  
            }
        }
        return true;                          
    }

    static void Main()
    {
        Console.Write("Введите число: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (IsPalindrome(number))
        {
            Console.WriteLine("Это палиндром");
        }
        else
        {
            Console.WriteLine("Это не палиндром");
        }
    }
}
