using System;

class Money
{
    public int Dollars;
    public int Cents;

    public void SetValue(int dollars, int cents)
    {
        Dollars = dollars;
        Cents = cents;
    }

    public void Print()
    {
        Console.WriteLine(Dollars + "," + Cents.ToString("D2") + " доллара");
    }
}

class Product : Money
{
    public string Name;

    public void SetInfo(string name, int dollars, int cents)
    {
        Name = name;
        SetValue(dollars, cents);
    }

    public void DecreasePrice(int cents)
    {
        int total = Dollars * 100 + Cents - cents;
        if (total < 0)
        {
            Console.WriteLine("Ошибка: цена не может быть меньше нуля");
            return;
        }
        Dollars = total / 100;
        Cents = total % 100;
    }
}

class Program
{
    static void Main()
    {
        Product p = new Product();
        p.SetInfo("Хлеб", 2, 50);
        Console.WriteLine("Товар: " + p.Name);
        p.Print();
        p.DecreasePrice(80);
        Console.WriteLine("После снижения цены:");
        p.Print();
        p.DecreasePrice(500);
    }
}
