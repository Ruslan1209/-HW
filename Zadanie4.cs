using System;

class Website
{
    private string name;        // название сайта
    private string path;        // путь к сайту
    private string description; // описание сайта
    private string ipAddress;   // ip адрес сайта

    // Метод для ввода данных
    public void Input()
    {
        Console.Write("Название сайта: ");
        name = Console.ReadLine();

        Console.Write("Путь к сайту: ");
        path = Console.ReadLine();

        Console.Write("Описание сайта: ");
        description = Console.ReadLine();

        Console.Write("IP адрес сайта: ");
        ipAddress = Console.ReadLine();
    }

    // Метод для вывода данных
    public void Output()
    {
        Console.WriteLine("Название: " + name);
        Console.WriteLine("Путь: " + path);
        Console.WriteLine("Описание: " + description);
        Console.WriteLine("IP адрес: " + ipAddress);
    }

    // Доступ к отдельным полям через методы класса
    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetPath() { return path; }
    public void SetPath(string value) { path = value; }

    public string GetDescription() { return description; }
    public void SetDescription(string value) { description = value; }

    public string GetIpAddress() { return ipAddress; }
    public void SetIpAddress(string value) { ipAddress = value; }
}

class Zadanie4
{
    static void Main()
    {
        Website site = new Website();
        site.Input();
        Console.WriteLine();
        site.Output();
    }
}
