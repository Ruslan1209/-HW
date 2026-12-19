// Задание 4. Абстрактный класс Worker и его наследники
// У Worker есть абстрактный метод Print(), каждый работник
// выводит свою информацию по-своему (переопределяет метод)

using System;

// Абстрактный базовый класс
abstract class Worker
{
    // Абстрактный метод: в базовом классе тела нет,
    // каждый наследник обязан написать его сам
    public abstract void Print();
}

// Президент
class President : Worker
{
    private string name;

    public President(string name)
    {
        this.name = name;
    }

    // Переопределяем метод Print
    public override void Print()
    {
        Console.WriteLine(name + " - президент компании. Руководит всей компанией.");
    }
}

// Охранник
class Security : Worker
{
    private string name;

    public Security(string name)
    {
        this.name = name;
    }

    public override void Print()
    {
        Console.WriteLine(name + " - охранник. Охраняет офис и следит за порядком.");
    }
}

// Менеджер
class Manager : Worker
{
    private string name;

    public Manager(string name)
    {
        this.name = name;
    }

    public override void Print()
    {
        Console.WriteLine(name + " - менеджер. Управляет командой и решает задачи.");
    }
}

// Инженер
class Engineer : Worker
{
    private string name;

    public Engineer(string name)
    {
        this.name = name;
    }

    public override void Print()
    {
        Console.WriteLine(name + " - инженер. Разрабатывает технические решения.");
    }
}

class Program
{
    static void Main()
    {
        // Создаём четырёх работников
        Worker president = new President("Иван Петров");
        Worker security = new Security("Сергей Смирнов");
        Worker manager = new Manager("Анна Иванова");
        Worker engineer = new Engineer("Дмитрий Соколов");

        // Вызываем Print у каждого
        president.Print();
        security.Print();
        manager.Print();
        engineer.Print();

        Console.ReadKey();
    }
}
