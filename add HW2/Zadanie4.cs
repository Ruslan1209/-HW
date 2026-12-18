using System;

class Program
{
    // Ввод матрицы с клавиатуры
    static double[,] InputMatrix(int rows, int cols, string name)
    {
        double[,] matrix = new double[rows, cols];
        Console.WriteLine("Заполните матрицу " + name + ":");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(name + "[" + i + "," + j + "] = ");
                matrix[i, j] = Convert.ToDouble(Console.ReadLine());
            }
        }
        return matrix;
    }

    // Вывод матрицы на экран
    static void PrintMatrix(double[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }

    // Умножение матрицы на число
    static double[,] MultiplyByNumber(double[,] matrix, double number)
    {
        double[,] result = new double[matrix.GetLength(0), matrix.GetLength(1)];
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                result[i, j] = matrix[i, j] * number;
            }
        }
        return result;
    }

    // Сложение матриц (они должны быть одинакового размера)
    static double[,] AddMatrices(double[,] a, double[,] b)
    {
        double[,] result = new double[a.GetLength(0), a.GetLength(1)];
        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
            {
                result[i, j] = a[i, j] + b[i, j];
            }
        }
        return result;
    }

    // Произведение матриц (число столбцов A = числу строк B)
    static double[,] MultiplyMatrices(double[,] a, double[,] b)
    {
        double[,] result = new double[a.GetLength(0), b.GetLength(1)];
        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < b.GetLength(1); j++)
            {
                result[i, j] = 0;
                for (int k = 0; k < a.GetLength(1); k++)
                {
                    result[i, j] = result[i, j] + a[i, k] * b[k, j];
                }
            }
        }
        return result;
    }

    static void Main()
    {
        // Вводим две квадратные матрицы 2 на 2, чтобы всё было просто
        double[,] a = InputMatrix(2, 2, "A");
        Console.WriteLine();
        double[,] b = InputMatrix(2, 2, "B");

        Console.WriteLine();
        Console.Write("Введите число для умножения матрицы A: ");
        double number = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("Матрица A, умноженная на число:");
        PrintMatrix(MultiplyByNumber(a, number));

        Console.WriteLine();
        Console.WriteLine("Сумма матриц A + B:");
        PrintMatrix(AddMatrices(a, b));

        Console.WriteLine();
        Console.WriteLine("Произведение матриц A * B:");
        PrintMatrix(MultiplyMatrices(a, b));
    }
}
