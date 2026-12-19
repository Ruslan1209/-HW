using System;

class Device
{
    protected string Name;
    protected string Description;

    public Device(string name, string description)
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
        Console.WriteLine("Устройство: " + Name);
    }

    public void Desc()
    {
        Console.WriteLine("Описание: " + Description);
    }
}

class Kettle : Device
{
    public Kettle() : base("Чайник", "Электрический чайник, 2 литра, 2000 Вт")
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Чайник: буль-буль");
    }
}

class Microwave : Device
{
    public Microwave() : base("Микроволновка", "Микроволновая печь, 800 Вт")
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Микроволновка: вжжж");
    }
}

class Car : Device
{
    public Car() : base("Автомобиль", "Легковой автомобиль, 150 лошадиных сил")
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Автомобиль: вр-р-р");
    }
}

class Ship : Device
{
    public Ship() : base("Пароход", "Пассажирский пароход, 10000 тонн")
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Пароход: гудок");
    }
}

class Program
{
    static void Main()
    {
        Kettle kettle = new Kettle();
        Microwave microwave = new Microwave();
        Car car = new Car();
        Ship ship = new Ship();

        kettle.Show();
        kettle.Sound();
        kettle.Desc();
        Console.WriteLine();

        microwave.Show();
        microwave.Sound();
        microwave.Desc();
        Console.WriteLine();

        car.Show();
        car.Sound();
        car.Desc();
        Console.WriteLine();

        ship.Show();
        ship.Sound();
        ship.Desc();
    }
}

