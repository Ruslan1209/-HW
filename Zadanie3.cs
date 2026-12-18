using System;

class Zadanie3
{
    // Метод убирает из оригинального массива все числа из массива фильтра
    static int[] FilterArray(int[] original, int[] filter)
    {
        // 1) считаем, сколько чисел останется
        int count = 0;
        for (int i = 0; i < original.Length; i++)
        {
            bool found = false;
            for (int j = 0; j < filter.Length; j++)
            {
                if (original[i] == filter[j])
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                count++;
            }
        }

        // 2) создаём новый массив нужного размера и заполняем его
        int[] result = new int[count];
        int index = 0;
        for (int i = 0; i < original.Length; i++)
        {
            bool found = false;
            for (int j = 0; j < filter.Length; j++)
            {
                if (original[i] == filter[j])
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                result[index] = original[i];
                index++;
            }
        }
        return result;
    }

    static void Main()
    {
        int[] original = { 1, 2, 6, -1, 88, 7, 6 };
        int[] filter = { 6, 88, 7 };

        int[] result = FilterArray(original, filter);

        Console.WriteLine("Результат:");
        for (int i = 0; i < result.Length; i++)
        {
            Console.Write(result[i] + " ");
        }
    }
}
