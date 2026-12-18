using System;

class Magazine
{
    private string name;        // название журнала
    private string foundation;  // год основания
    private string description; // описание журнала
    private string phone;       // контактный телефон
    private string email;       // контактный e-mail

    // Метод для ввода данных
    public void Input()
    {
        Console.Write("Название журнала: ");
        name = Console.ReadLine();

        Console.Write("Год основания: ");
        foundation = Console.ReadLine();

        Console.Write("Описание журнала: ");
        description = Console.ReadLine();

        Console.Write("Контактный телефон: ");
        phone = Console.ReadLine();

        Console.Write("Контактный e-mail: ");
        email = Console.ReadLine();
    }

    // Метод для вывода данных
    public void Output()
    {
        Console.WriteLine("Название: " + name);
        Console.WriteLine("Год основания: " + foundation);
        Console.WriteLine("Описание: " + description);
        Console.WriteLine("Телефон: " + phone);
        Console.WriteLine("E-mail: " + email);
    }

    // Доступ к отдельным полям через методы класса
    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetPhone() { return phone; }
    public void SetPhone(string value) { phone = value; }

    public string GetEmail() { return email; }
    public void SetEmail(string value) { email = value; }
}

class Zadanie5
{
    static void Main()
    {
        Magazine magazine = new Magazine();
        magazine.Input();
        Console.WriteLine();
        magazine.Output();
    }
}
