using System;


namespace Homework6
{
    public abstract class Worker
    {
        protected string name;

        public Worker(string name)
        {
            this.name = name;
        }
        public abstract void Print();
    }

    public class President : Worker
    {
        public President(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — Президент: руководит компанией, принимает стратегические решения.");
        }
    }

    public class Security : Worker
    {
        public Security(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — Охранник: следит за безопасностью объекта и порядком.");
        }
    }

    public class Manager : Worker
    {
        public Manager(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — Менеджер: управляет командой и процессами, ведет переговоры.");
        }
    }

    public class Engineer : Worker
    {
        public Engineer(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"{name} — Инженер: проектирует и развивает технические решения.");
        }
    }

    class Zadanie4
    {
        static void Main(string[] args)
        {
            Worker[] workers =
            {
                new President("Иван Иванов"),
                new Security("Петр Петров"),
                new Manager("Анна Смирнова"),
                new Engineer("Сергей Кузнецов")
            };

            foreach (Worker w in workers)
            {
                w.Print();
            }

            Console.ReadLine();
        }
    }
}
