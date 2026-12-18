using System;

class Program
{
    static void Main()
    {
        int[,] array = new int[5, 5];
        Random rnd = new Random();

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                array[i, j] = rnd.Next(-100, 101);
            }
        }
        Console.WriteLine("Массив:");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write(array[i, j] + "\t");
            }
            Console.WriteLine();
        }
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

        int sum = 0;
        bool between = false;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                int value = array[i, j];

                if (value == min || value == max)
                {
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
