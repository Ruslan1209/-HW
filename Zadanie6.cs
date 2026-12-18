using System;

class Shop
{
    private string name;        // название магазина
    private string address;     // адрес
    private string profile;     // описание профиля магазина
    private string phone;       // контактный телефон
    private string email;       // контактный e-mail

    // Метод для ввода данных
    public void Input()
    {
        Console.Write("Название магазина: ");
        name = Console.ReadLine();

        Console.Write("Адрес: ");
        address = Console.ReadLine();

        Console.Write("Описание профиля: ");
        profile = Console.ReadLine();

        Console.Write("Контактный телефон: ");
        phone = Console.ReadLine();

        Console.Write("Контактный e-mail: ");
        email = Console.ReadLine();
    }

    // Метод для вывода данных
    public void Output()
    {
        Console.WriteLine("Название: " + name);
        Console.WriteLine("Адрес: " + address);
        Console.WriteLine("Профиль: " + profile);
        Console.WriteLine("Телефон: " + phone);
        Console.WriteLine("E-mail: " + email);
    }

    // Доступ к отдельным полям через методы класса
    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetAddress() { return address; }
    public void SetAddress(string value) { address = value; }

    public string GetPhone() { return phone; }
    public void SetPhone(string value) { phone = value; }
}

class Zadanie6
{
    static void Main()
    {
        Shop shop = new Shop();
        shop.Input();
        Console.WriteLine();
        shop.Output();
    }
}
