using System;

namespace Homework6
{
    public class Device
    {
        protected string name;    
        protected string characteristics;

        public Device(string name, string characteristics)
        {
            this.name = name;
            this.characteristics = characteristics;
        }

        public virtual void Sound()
        {
            Console.WriteLine($"{name}: издает звук");
        }

        public virtual void Show()
        {
            Console.WriteLine($"Название: {name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"{name}: {characteristics}");
        }
    }

    public class Kettle : Device
    {
        public Kettle() : base("Чайник", "Электрический, 1.7 л, мощность 2200 Вт") { }

        public override void Sound()
        {
            Console.WriteLine("Чайник: пшшш... свист! Вода закипела!");
        }
    }

    public class Microwave : Device
    {
        public Microwave() : base("Микроволновка", "700 Вт, объем 20 л, таймер до 30 минут") { }

        public override void Sound()
        {
            Console.WriteLine("Микроволновка: вжжж... динь! Еда готова!");
        }
    }

    public class Car : Device
    {
        public Car() : base("Автомобиль", "Седан, двигатель 1.6 л, 110 л.с.") { }

        public override void Sound()
        {
            Console.WriteLine("Автомобиль: врумм-врумм!");
        }
    }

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
