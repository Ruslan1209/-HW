// Задание 3. Базовый класс "Музыкальный инструмент" и производные классы
// У каждого инструмента есть имя и характеристики,
// а также методы Sound, Show, Desc и History

using System;

// Базовый класс
class MusicalInstrument
{
    protected string name; // название инструмента
    protected string desc; // характеристики

    // Конструктор задаёт имя и характеристики
    public MusicalInstrument(string name, string desc)
    {
        this.name = name;
        this.desc = desc;
    }

    // Показывает название инструмента
    public virtual void Show()
    {
        Console.WriteLine("Инструмент: " + name);
    }

    // Показывает характеристики
    public virtual void Desc()
    {
        Console.WriteLine("Описание: " + desc);
    }
}

// Скрипка
class Violin : MusicalInstrument
{
    public Violin() : base("Скрипка", "Струнный смычковый инструмент, 4 струны") { }

    public void Sound()
    {
        Console.WriteLine("Скрипка звучит: ля-ля-ля!");
    }

    public void History()
    {
        Console.WriteLine("Скрипка появилась в Италии в 16 веке.");
    }
}

// Тромбон
class Trombone : MusicalInstrument
{
    public Trombone() : base("Тромбон", "Медный духовой инструмент с кулисой") { }

    public void Sound()
    {
        Console.WriteLine("Тромбон звучит: бууу-бууу!");
    }

    public void History()
    {
        Console.WriteLine("Тромбон появился в Европе в 15 веке.");
    }
}

// Укулеле
class Ukulele : MusicalInstrument
{
    public Ukulele() : base("Укулеле", "Маленькая гавайская гитара, 4 струны") { }

    public void Sound()
    {
        Console.WriteLine("Укулеле звучит: динь-динь-динь!");
    }

    public void History()
    {
        Console.WriteLine("Укулеле появилась на Гавайях в 19 веке.");
    }
}

// Виолончель
class Cello : MusicalInstrument
{
    public Cello() : base("Виолончель", "Большой смычковый инструмент, играют сидя") { }

    public void Sound()
    {
        Console.WriteLine("Виолончель звучит: дууум-дууум!");
    }

    public void History()
    {
        Console.WriteLine("Виолончель появилась в Италии в 16 веке.");
    }
}

class Program
{
    static void Main()
    {
        Violin violin = new Violin();
        Trombone trombone = new Trombone();
        Ukulele ukulele = new Ukulele();
        Cello cello = new Cello();

        // Показываем каждый инструмент: название, звук, описание, историю
        violin.Show();
        violin.Sound();
        violin.Desc();
        violin.History();
        Console.WriteLine();

        trombone.Show();
        trombone.Sound();
        trombone.Desc();
        trombone.History();
        Console.WriteLine();

        ukulele.Show();
        ukulele.Sound();
        ukulele.Desc();
        ukulele.History();
        Console.WriteLine();

        cello.Show();
        cello.Sound();
        cello.Desc();
        cello.History();

        Console.ReadKey();
    }
}
