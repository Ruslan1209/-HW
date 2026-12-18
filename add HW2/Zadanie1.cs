using System;

class Program
{
    static void Main()
    {
        int[] A = new int[5];

        for (int i = 0; i < A.Length; i++)
        {
            Console.Write("Введите " + (i + 1) + "-е число массива A: ");
            A[i] = Convert.ToInt32(Console.ReadLine());
        }

        double[,] B = new double[3, 4];
        Random rnd = new Random();

        // Заполняем массив B случайными числами
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                B[i, j] = rnd.Next(-100, 101); 
            }
        }

        Console.WriteLine();
        Console.WriteLine("Массив A:");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write(A[i] + " ");
        }
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine("Массив B:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write(B[i, j] + "\t");
            }
            Console.WriteLine();
        }

        double max = A[0];
        double min = A[0];
        double sum = 0;
        double product = 1;

        for (int i = 0; i < A.Length; i++)
        {
            if (A[i] > max) max = A[i];
            if (A[i] < min) min = A[i];
            sum = sum + A[i];
            product = product * A[i];
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (B[i, j] > max) max = B[i, j];
                if (B[i, j] < min) min = B[i, j];
                sum = sum + B[i, j];
                product = product * B[i, j];
            }
        }

        int sumEvenA = 0;
        for (int i = 0; i < A.Length; i++)
        {
            if (A[i] % 2 == 0) sumEvenA = sumEvenA + A[i];
        }

        double sumOddColumnsB = 0;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if ((j + 1) % 2 == 1) sumOddColumnsB = sumOddColumnsB + B[i, j];
            }
        }

        Console.WriteLine();
        Console.WriteLine("Общий максимум: " + max);
        Console.WriteLine("Общий минимум: " + min);
        Console.WriteLine("Общая сумма всех элементов: " + sum);
        Console.WriteLine("Общее произведение всех элементов: " + product);
        Console.WriteLine("Сумма чётных элементов массива A: " + sumEvenA);
        Console.WriteLine("Сумма нечётных столбцов массива B: " + sumOddColumnsB);
    }
}
