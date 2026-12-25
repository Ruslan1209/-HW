using System;

namespace Homework6
{
    public class Money
    {
        private int whole;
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
                if (value < 0 || value > 99)
                {
                    Console.WriteLine("Ошибка: копейки должны быть от 0 до 99");
                    return;
                }
                cents = value;
            }
        }
        public Money() : this(0, 0) { }
        public Money(int whole, int cents)
        {
            this.whole = whole;
            Cents = cents; // используем свойство с проверкой
        }
        public void SetMoney(int whole, int cents)
        {
            Whole = whole;
            Cents = cents;
        }
        public virtual void Print()
        {
            Console.WriteLine($"{Whole}.{Cents:D2}");
        }
    }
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
        }
    }
}
