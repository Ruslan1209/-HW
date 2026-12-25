using System;

// ================= Задание 4 =================
// Абстрактный класс Worker с методом Print().
// Производные классы: President, Security, Manager, Engineer
// переопределяют Print() для вывода информации о каждом работнике.

namespace Homework6
{
    // Абстрактный базовый класс
    abstract class Worker
    {
        protected string name;

        public Worker(string name)
        {
            this.name = name;
        }

        // Абстрактный метод вывода информации
        public abstract void Print();
    }

    class President : Worker
    {
        public President(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — президент компании. Руководит стратегией и принимает ключевые решения.");
        }
    }

    class Security : Worker
    {
        public Security(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — охранник. Обеспечивает безопасность офиса и сотрудников.");
        }
    }

    class Manager : Worker
    {
        public Manager(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — менеджер. Управляет командой и координирует проекты.");
        }
    }

    class Engineer : Worker
    {
        public Engineer(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — инженер. Разрабатывает технические решения и поддерживает оборудование.");
        }
    }

    class Zadanie4
    {
        static void Main(string[] args)
        {
            Worker[] workers =
            {
                new President("Иван Петрович"),
                new Security("Алексей Смирнов"),
                new Manager("Мария Иванова"),
                new Engineer("Дмитрий Соколов")
            };

            foreach (Worker w in workers)
            {
                w.Print();
            }
        }
    }
}
