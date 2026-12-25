using System;

// ================= Задание 3 =================
// Базовый класс "Музыкальный инструмент" и производные классы:
// Скрипка, Тромбон, Укулеле, Виолончель.

namespace Homework6
{
    // Базовый класс
    class MusicalInstrument
    {
        protected string name;
        protected string description;

        // Конструктор устанавливает имя инструмента и его характеристики
        public MusicalInstrument(string name, string description)
        {
            this.name = name;
            this.description = description;
        }

        // Издает звук инструмента
        public virtual void Sound()
        {
            Console.WriteLine("*Звук инструмента*");
        }

        // Отображает название инструмента
        public virtual void Show()
        {
            Console.WriteLine($"Название: {name}");
        }

        // Отображает описание инструмента
        public virtual void Desc()
        {
            Console.WriteLine($"Описание: {description}");
        }

        // Отображает историю создания инструмента
        public virtual void History()
        {
            Console.WriteLine("История: инструмент создан давно.");
        }
    }

    class Violin : MusicalInstrument
    {
        public Violin(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} звучит: Ла-ла-лааа!");
        }

        public override void History()
        {
            Console.WriteLine("История: скрипка сложилась в современном виде в Италии в XVI веке, классическую форму ей придал Антонио Страдивари.");
        }
    }

    class Trombone : MusicalInstrument
    {
        public Trombone(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} звучит: Пау-ууу!");
        }

        public override void History()
        {
            Console.WriteLine("История: тромбон появился в XV веке из средневековой трубы с кулисой для изменения высоты звука.");
        }
    }

    class Ukulele : MusicalInstrument
    {
        public Ukulele(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} звучит: Дзынь-дзынь!");
        }

        public override void History()
        {
            Console.WriteLine("История: укулеле появилась в 1880-х годах на Гавайях на основе португальской маленькой гитары.");
        }
    }

    class Cello : MusicalInstrument
    {
        public Cello(string name, string description)
            : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine($"{name} звучит: Дууум-дуууум!");
        }

        public override void History()
        {
            Console.WriteLine("История: виолончель создана в Италии в конце XV - начале XVI века как басовый аналог скрипки.");
        }
    }

    class Zadanie3
    {
        static void Main(string[] args)
        {
            MusicalInstrument[] instruments =
            {
                new Violin("Скрипка", "Смычковый инструмент, 4 струны, диапазон от соль малой октавы"),
                new Trombone("Тромбон", "Медный духовой инструмент с кулисой"),
                new Ukulele("Укулеле", "Гавайская щипковая гитара, 4 струны"),
                new Cello("Виолончель", "Смычковый инструмент среднего и низкого регистра")
            };

            foreach (MusicalInstrument i in instruments)
            {
                i.Show();
                i.Desc();
                i.Sound();
                i.History();
                Console.WriteLine();
            }
        }
    }
}
