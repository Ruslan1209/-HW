using System;

abstract class Worker
{
    public abstract void Print();
}

class President : Worker
{
    public override void Print()
    {
        Console.WriteLine("Президент: руководит компанией, подписывает важные документы");
    }
}

class Security : Worker
{
    public override void Print()
    {
        Console.WriteLine("Охранник: следит за порядком на объекте");
    }
}

class Manager : Worker
{
    public override void Print()
    {
        Console.WriteLine("Менеджер: ведёт клиентов и управляет отделом");
    }
}

class Engineer : Worker
{
    public override void Print()
    {
        Console.WriteLine("Инженер: проектирует и разрабатывает технику");
    }
}

class Program
{
    static void Main()
    {
        Worker[] workers = new Worker[4];
        workers[0] = new President();
        workers[1] = new Security();
        workers[2] = new Manager();
        workers[3] = new Engineer();

        foreach (Worker w in workers)
        {
            w.Print();
        }
    }
}
