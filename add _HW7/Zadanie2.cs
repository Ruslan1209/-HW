using System;

// ================= Задание 2 =================
// Базовый класс Device (Устройство) и производные классы:
// Чайник, Микроволновка, Автомобиль, Пароход.
// Конструктор задает имя и характеристики устройства.

namespace Homework6
{
    // Базовый класс
    public class Device
    {
        protected string name;      // название устройства
        protected string characteristics; // характеристики

        public Device(string name, string characteristics)
        {
            this.name = name;
            this.characteristics = characteristics;
        }

        // Издает звук устройства
        public virtual void Sound()
        {
            Console.WriteLine($"{name}: издает звук");
        }

        // Отображает название устройства
        public virtual void Show()
        {
            Console.WriteLine($"Название: {name}");
        }

        // Отображает описание устройства
        public virtual void Desc()
        {
            Console.WriteLine($"{name}: {characteristics}");
        }
    }

    // Чайник
    public class Kettle : Device
    {
        public Kettle() : base("Чайник", "Электрический, 1.7 л, мощность 2200 Вт") { }

        public override void Sound()
        {
            Console.WriteLine("Чайник: пшшш... свист! Вода закипела!");
        }
    }

    // Микроволновка
    public class Microwave : Device
    {
        public Microwave() : base("Микроволновка", "700 Вт, объем 20 л, таймер до 30 минут") { }

        public override void Sound()
        {
            Console.WriteLine("Микроволновка: вжжж... динь! Еда готова!");
        }
    }

    // Автомобиль
    public class Car : Device
    {
        public Car() : base("Автомобиль", "Седан, двигатель 1.6 л, 110 л.с.") { }

        public override void Sound()
        {
            Console.WriteLine("Автомобиль: врумм-врумм!");
        }
    }

    // Пароход
    public class Ship : Device
    {
        public Ship() : base("Пароход", "Водоизмещение 5000 т, скорость 20 узлов") { }

        public override void Sound()
        {
            Console.WriteLine("Пароход: у-у-у! (гудок) + шум двигателей");
        }
    }

    class Zadanie2
    {
        static void Main(string[] args)
        {
            Device[] devices =
            {
                new Kettle(),
                new Microwave(),
                new Car(),
                new Ship()
            };

            foreach (Device d in devices)
            {
                d.Show();
                d.Sound();
                d.Desc();
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
