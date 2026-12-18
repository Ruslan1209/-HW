using System;

class Zadanie1
{
    // Метод рисует квадрат из символа
    static void DrawSquare(int side, char symbol)
    {
        for (int i = 0; i < side; i++)          // строки
        {
            for (int j = 0; j < side; j++)      // столбцы
            {
                Console.Write(symbol);
            }
            Console.WriteLine();                // переход на новую строку
        }
    }

    static void Main()
    {
        Console.Write("Введите длину стороны: ");
        int side = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите символ: ");
        char symbol = Convert.ToChar(Console.ReadLine());

        DrawSquare(side, symbol);
    }
}
