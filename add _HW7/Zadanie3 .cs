using System;

// ================= Задание 3 =================
// Базовый класс MusicalInstrument (Музыкальный инструмент)
// и производные классы: Скрипка, Тромбон, Укулеле, Виолончель.
// У каждого инструмента: Sound, Show, Desc, History.

namespace Homework6
{
    // Базовый класс
    public class MusicalInstrument
    {
        protected string name;
        protected string characteristics;

        public MusicalInstrument(string name, string characteristics)
        {
            this.name = name;
            this.characteristics = characteristics;
        }

        // Издает звук инструмента
        public virtual void Sound()
        {
            Console.WriteLine($"{name}: издает звук");
        }

        // Отображает название инструмента
        public virtual void Show()
        {
            Console.WriteLine($"Название: {name}");
        }

        // Отображает описание инструмента
        public virtual void Desc()
        {
            Console.WriteLine($"{name}: {characteristics}");
        }
    }

    // Скрипка
    public class Violin : MusicalInstrument
    {
        public Violin() : base("Скрипка", "Смычковый инструмент, 4 струны, диапазон до 4 октав") { }

        public override void Sound()
        {
            Console.WriteLine("Скрипка: ля-ля-ля... (тихий высокий звонкий звук)");
        }

        public void History()
        {
            Console.WriteLine("История: скрипка в современном виде сложилась в Италии к XVI веку; знаменитые мастера — Андреа Амати, Антонио Страдивари, Джузеппе Гварнери.");
        }
    }

    // Тромбон
    public class Trombone : MusicalInstrument
    {
        public Trombone() : base("Тромбон", "Медный духовой инструмент с выдвижной кулисой") { }

        public override void Sound()
        {
            Console.WriteLine("Тромбон: бух-бух... (мощный грудной звук)");
        }

        public void History()
        {
            Console.WriteLine("История: тромбон появился в XV веке в Европе и практически не изменился с тех пор; был популярен в церковной музыке.");
        }
    }

    // Укулеле
    public class Ukulele : MusicalInstrument
    {
        public Ukulele() : base("Укулеле", "4 струны, малые размеры, родилась с гавайского языка") { }

        public override void Sound()
        {
            Console.WriteLine("Укулеле: дзынь-дзынь (легкий радостный перебор)");
        }

        public void History()
        {
            Console.WriteLine("История: укулеле появилась на Гавайях в 1880-х годах на основе португальской гитары брагиньо.");
        }
    }

    // Виолончель
    public class Cello : MusicalInstrument
    {
        public Cello() : base("Виолончель", "Смычковый инструмент, 4 струны, играют сидя") { }

        public override void Sound()
        {
            Console.WriteLine("Виолончель: ду-у-ум... (глубокий мягкий голос)");
        }

        public void History()
        {
            Console.WriteLine("История: виолончель возникла в Италии в XVI веке как басовый вариант скрипичного семейства.");
        }
    }

    class Zadanie3
    {
        static void Main(string[] args)
        {
            Violin violin = new Violin();
            violin.Show();
            violin.Sound();
            violin.Desc();
            violin.History();
            Console.WriteLine();

            Trombone trombone = new Trombone();
            trombone.Show();
            trombone.Sound();
            trombone.Desc();
            trombone.History();
            Console.WriteLine();

            Ukulele ukulele = new Ukulele();
            ukulele.Show();
            ukulele.Sound();
            ukulele.Desc();
            ukulele.History();
            Console.WriteLine();

            Cello cello = new Cello();
            cello.Show();
            cello.Sound();
            cello.Desc();
            cello.History();
            Console.WriteLine();

            Console.ReadLine();
        }
    }
}
