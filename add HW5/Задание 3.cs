using System;

class MusicalInstrument
{
    protected string Name;
    protected string Description;

    public MusicalInstrument(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public virtual void Sound()
    {
        Console.WriteLine("Какой-то звук");
    }

    public void Show()
    {
        Console.WriteLine("Инструмент: " + Name);
    }

    public void Desc()
    {
        Console.WriteLine("Описание: " + Description);
    }

    public void History()
    {
        Console.WriteLine("История: " + HistoryText);
    }

    protected string HistoryText;
}

class Violin : MusicalInstrument
{
    public Violin() : base("Скрипка", "Струнный смычковый инструмент, 4 струны")
    {
        HistoryText = "Скрипка появилась в Италии в 16 веке";
    }

    public override void Sound()
    {
        Console.WriteLine("Скрипка: ии-и-и");
    }
}

class Trombone : MusicalInstrument
{
    public Trombone() : base("Тромбон", "Духовой медный инструмент с кулисой")
    {
        HistoryText = "Тромбон появился в 15 веке в Европе";
    }

    public override void Sound()
    {
        Console.WriteLine("Тромбон: ту-ту-тууу");
    }
}

class Ukulele : MusicalInstrument
{
    public Ukulele() : base("Укулеле", "Гавайская гитара с 4 струнами")
    {
        HistoryText = "Укулеле появилась на Гавайях в 19 веке";
    }

    public override void Sound()
    {
        Console.WriteLine("Укулеле: динь-динь");
    }
}

class Cello : MusicalInstrument
{
    public Cello() : base("Виолончель", "Большой струнный смычковый инструмент")
    {
        HistoryText = "Виолончель появилась в 16 веке в Италии";
    }

    public override void Sound()
    {
        Console.WriteLine("Виолончель: ум-м-м");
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
    }
}
