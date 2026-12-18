using System;

class Program
{
    static void Main()
    {
        // Создаём массив 5 на 5 и заполняем случайными числами от -100 до 100
        int[,] array = new int[5, 5];
        Random rnd = new Random();

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                array[i, j] = rnd.Next(-100, 101);
            }
        }

        // Выводим массив, чтобы было видно, с чем работаем
        Console.WriteLine("Массив:");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write(array[i, j] + "\t");
            }
            Console.WriteLine();
        }

        // Ищем минимальный и максимальный элементы
        int min = array[0, 0];
        int max = array[0, 0];

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (array[i, j] < min) min = array[i, j];
                if (array[i, j] > max) max = array[i, j];
            }
        }

        Console.WriteLine();
        Console.WriteLine("Минимальный элемент: " + min);
        Console.WriteLine("Максимальный элемент: " + max);

        // Складываем элементы, которые стоят между минимумом и максимумом
        // (идём по массиву по порядку и считаем только те, что строго между)
        int sum = 0;
        bool between = false; // переключатель: мы между минимумом и максимумом?

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                int value = array[i, j];

                if (value == min || value == max)
                {
                    // это граница — переключаем режим и сами её не суммируем
                    between = !between;
                }
                else if (between)
                {
                    sum = sum + value;
                }
            }
        }

        Console.WriteLine("Сумма элементов между минимумом и максимумом: " + sum);
    }
}
