using System;

class Program
{
    static void Main()
    {
        // 1) Одномерный массив A из 5 чисел
        int[] A = new int[5];

        // Заполняем массив A числами с клавиатуры
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write("Введите " + (i + 1) + "-е число массива A: ");
            A[i] = Convert.ToInt32(Console.ReadLine());
        }

        // 2) Двумерный массив B из 3 строк и 4 столбцов
        double[,] B = new double[3, 4];
        Random rnd = new Random();

        // Заполняем массив B случайными числами
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                B[i, j] = rnd.Next(-100, 101); // случайное число от -100 до 100
            }
        }

        // 3) Выводим массив A в одну строку
        Console.WriteLine();
        Console.WriteLine("Массив A:");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write(A[i] + " ");
        }
        Console.WriteLine();

        // 4) Выводим массив B в виде матрицы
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

        // 5) Ищем общий максимум, минимум, сумму и произведение
        double max = A[0];
        double min = A[0];
        double sum = 0;
        double product = 1;

        // проходим по массиву A
        for (int i = 0; i < A.Length; i++)
        {
            if (A[i] > max) max = A[i];
            if (A[i] < min) min = A[i];
            sum = sum + A[i];
            product = product * A[i];
        }

        // проходим по массиву B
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

        // 6) Сумма чётных элементов массива A
        int sumEvenA = 0;
        for (int i = 0; i < A.Length; i++)
        {
            if (A[i] % 2 == 0) sumEvenA = sumEvenA + A[i];
        }

        // 7) Сумма нечётных столбцов массива B (столбцы 1 и 3, считая с 1)
        double sumOddColumnsB = 0;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if ((j + 1) % 2 == 1) sumOddColumnsB = sumOddColumnsB + B[i, j];
            }
        }

        // 8) Выводим все результаты
        Console.WriteLine();
        Console.WriteLine("Общий максимум: " + max);
        Console.WriteLine("Общий минимум: " + min);
        Console.WriteLine("Общая сумма всех элементов: " + sum);
        Console.WriteLine("Общее произведение всех элементов: " + product);
        Console.WriteLine("Сумма чётных элементов массива A: " + sumEvenA);
        Console.WriteLine("Сумма нечётных столбцов массива B: " + sumOddColumnsB);
    }
}
