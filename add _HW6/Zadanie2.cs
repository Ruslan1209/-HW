using System;

// ================= Задание 2 =================
// Базовый класс "Устройство" и производные классы:
// Чайник, Микроволновка, Автомобиль, Пароход.

namespace Homework6
{
    // Базовый класс
    class Device
    {
        protected string name;
        protected string description;

        // Конструктор устанавливает имя устройства и его характеристики
        public Device(string name, string description)
        {
            this.name = name;
            this.description = description;
        }

        // Издает звук устройства
        public virtual void Sound()
        {
            Console.WriteLine("*Звук устройства*");
        }

        // Отображает название устройства
        public virtual void Show()
        {
            Console.WriteLine($"Название: {name}");
        }

        // Отображает описание устройства
        public virtual void Desc()
        {
            Console.WriteLine($"Описание: {description}");
        }
    }

    class Teapot : Device
    {
        public Teapot(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} свистит: Пшшшш!");
        }
    }

    class Microwave : Device
    {
        public Microwave(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} гудит: Вжжж-брррр!");
        }
    }

    class Car : Device
    {
        public Car(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} заводится: Врум-врум!");
        }
    }

    class Ship : Device
    {
        public Ship(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} гудит: Ууу-ууу!");
        }
    }

    class Zadanie2
    {
        static void Main(string[] args)
        {
            Device[] devices =
            {
                new Teapot("Чайник Bosch", "Электрический чайник, 1.7 л, 2200 Вт"),
                new Microwave("Микроволновка Samsung", "СВЧ-печь, 800 Вт, с грилем"),
                new Car("Автомобиль Toyota", "Седан, 1.8 л, бензин, 140 л.с."),
                new Ship("Пароход Титаник", "Пассажирский лайнер, 269 м длиной")
            };

            foreach (Device d in devices)
            {
                d.Show();
                d.Desc();
                d.Sound();
                Console.WriteLine();
            }
        }
    }
}
