// Задание 2. Базовый класс "Устройство" и производные классы
// У каждого устройства есть имя и характеристики,
// а также методы Sound, Show и Desc

using System;

// Базовый класс
class Device
{
    protected string name; // имя устройства
    protected string desc; // описание (характеристики)

    // Конструктор задаёт имя и описание
    public Device(string name, string desc)
    {
        this.name = name;
        this.desc = desc;
    }

    // Показывает название устройства
    public virtual void Show()
    {
        Console.WriteLine("Устройство: " + name);
    }

    // Показывает описание устройства
    public virtual void Desc()
    {
        Console.WriteLine("Описание: " + desc);
    }
}

// Чайник
class Kettle : Device
{
    public Kettle() : base("Чайник", "Электрический, 2 литра, 2000 Вт") { }

    // Издаёт звук устройства
    public void Sound()
    {
        Console.WriteLine("Чайник шипит: пшшшш!");
    }
}

// Микроволновка
class Microwave : Device
{
    public Microwave() : base("Микроволновка", "Мощность 800 Вт, есть гриль") { }

    public void Sound()
    {
        Console.WriteLine("Микроволновка гудит: вууум, динь!");
    }
}

// Автомобиль
class Car : Device
{
    public Car() : base("Автомобиль", "Бензиновый, 150 лошадиных сил") { }

    public void Sound()
    {
        Console.WriteLine("Автомобиль сигналит: биип-биип!");
    }
}

// Пароход
class Steamship : Device
{
    public Steamship() : base("Пароход", "Грузовой, скорость 30 км/ч") { }

    public void Sound()
    {
        Console.WriteLine("Пароход гудит: ууу-ууу!");
    }
}

class Program
{
    static void Main()
    {
        Kettle kettle = new Kettle();
        Microwave microwave = new Microwave();
        Car car = new Car();
        Steamship steamship = new Steamship();

        // Показываем каждое устройство: название, звук, описание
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

        steamship.Show();
        steamship.Sound();
        steamship.Desc();

        Console.ReadKey();
    }
}
