using System;

// ================= Задание 1 =================
// Класс Money для работы с деньгами (одна валюта),
// на его базе класс Product с уменьшением цены.

namespace Homework6
{
    public class Money
    {
        // Целая часть денег (доллары, евро, гривны и т.д.)
        private int whole;
        // Копейки (центы, евроценты, копейки и т.д.)
        private int cents;

        public int Whole
        {
            get { return whole; }
            set { whole = value; }
        }

        public int Cents
        {
            get { return cents; }
            set
            {
                // Копейки не могут быть отрицательными или больше 99
                if (value < 0 || value > 99)
                {
                    Console.WriteLine("Ошибка: копейки должны быть от 0 до 99");
                    return;
                }
                cents = value;
            }
        }

        // Конструктор по умолчанию
        public Money() : this(0, 0) { }

        // Конструктор с параметрами
        public Money(int whole, int cents)
        {
            this.whole = whole;
            Cents = cents; // используем свойство с проверкой
        }

        // Задать значения частей
        public void SetMoney(int whole, int cents)
        {
            Whole = whole;
            Cents = cents;
        }

        // Вывод суммы на экран
        public virtual void Print()
        {
            Console.WriteLine($"{Whole}.{Cents:D2}");
        }
    }

    // Класс Product на базе Money
    public class Product : Money
    {
        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Product() : base() { }

        public Product(string name, int whole, int cents) : base(whole, cents)
        {
            this.name = name;
        }

        // Метод, позволяющий уменьшить цену на заданное число
        public void DecreasePrice(int whole, int cents)
        {
            int total = Whole * 100 + Cents;
            total -= whole * 100 + cents;
            if (total < 0)
            {
                Console.WriteLine("Ошибка: цена не может стать отрицательной");
                total = 0;
            }
            Whole = total / 100;
            Cents = total % 100;
        }

        public override void Print()
        {
            Console.WriteLine($"{Name}: {Whole}.{Cents:D2}");
        }
    }

    class Zadanie1
    {
        static void Main(string[] args)
        {
            Money money = new Money(10, 50);
            money.Print(); // 10.50

            money.SetMoney(25, 99);
            money.Print(); // 25.99

            Product product = new Product("Хлеб", 45, 30);
            product.Print(); // Хлеб: 45.30

            product.DecreasePrice(5, 40);
            product.Print(); // Хлеб: 39.90

            Console.ReadLine(); // чтобы консоль не закрылась сразу
        }
    }
}
