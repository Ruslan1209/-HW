// Задание 1. Класс Money (деньги) и класс Product (товар)
// Money - базовый класс: хранит целую часть (доллары) и копейки
// Product - класс-наследник: товар, у которого можно снизить цену

using System;

class Money
{
    // Поля класса: целая часть денег и копейки
    protected int dollars; // целая часть (доллары)
    protected int cents;   // копейки

    // Метод задаёт значения для частей
    public void SetMoney(int dollars, int cents)
    {
        this.dollars = dollars;
        this.cents = cents;
    }

    // Метод выводит сумму на экран
    public void Print()
    {
        Console.WriteLine(dollars + "," + cents.ToString("D2") + "$");
    }
}

// Класс Product наследуется от Money (у товара есть цена)
class Product : Money
{
    private string name; // название товара

    // Конструктор задаёт название и цену товара
    public Product(string name, int dollars, int cents)
    {
        this.name = name;
        SetMoney(dollars, cents);
    }

    // Метод уменьшает цену на заданное число
    public void DecreasePrice(int d, int c)
    {
        cents = cents - c;
        if (cents < 0)          // если копеек стало меньше нуля,
        {                       // занимаем у долларов
            cents = cents + 100;
            dollars = dollars - 1;
        }
        dollars = dollars - d;
    }

    // Метод выводит название и цену товара
    public void PrintProduct()
    {
        Console.Write(name + ": ");
        Print();
    }
}

class Program
{
    static void Main()
    {
        // Создаём товар ценой 10 долларов 50 центов
        Product p = new Product("Хлеб", 10, 50);

        Console.WriteLine("Изначальная цена:");
        p.PrintProduct();

        // Уменьшаем цену на 2 доллара 75 центов
        p.DecreasePrice(2, 75);

        Console.WriteLine("Цена после снижения:");
        p.PrintProduct();

        Console.ReadKey();
    }
}
