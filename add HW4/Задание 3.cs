// Задание 3. Класс "Заграничный паспорт"
// Если данные неправильные - выбрасывается исключение

using System;

public class ForeignPassport
{
    // Поля класса
    private string passportNumber; // номер паспорта
    private string fullName;       // ФИО владельца
    private DateTime issueDate;    // дата выдачи

    // Конструктор: принимает данные и проверяет их
    public ForeignPassport(string passportNumber, string fullName, DateTime issueDate)
    {
        if (string.IsNullOrEmpty(passportNumber))
        {
            throw new ArgumentException("Номер паспорта не может быть пустым!");
        }

        // Номер должен состоять из цифр
        foreach (char c in passportNumber)
        {
            if (!char.IsDigit(c))
            {
                throw new ArgumentException("Номер паспорта должен состоять только из цифр!");
            }
        }

        if (string.IsNullOrEmpty(fullName))
        {
            throw new ArgumentException("ФИО не может быть пустым!");
        }

        if (issueDate > DateTime.Now)
        {
            throw new ArgumentException("Дата выдачи не может быть в будущем!");
        }

        // Если всё хорошо - сохраняем данные в поля
        this.passportNumber = passportNumber;
        this.fullName = fullName;
        this.issueDate = issueDate;
    }

    // Вывод информации о паспорте
    public void Print()
    {
        Console.WriteLine("--- ЗАГРАНИЧНЫЙ ПАСПОРТ ---");
        Console.WriteLine("Номер: " + passportNumber);
        Console.WriteLine("ФИО:   " + fullName);
        Console.WriteLine("Дата выдачи: " + issueDate.ToShortDateString());
        Console.WriteLine();
    }
}

while (true)
{
    Console.WriteLine("=== ЗАГРАНИЧНЫЙ ПАСПОРТ ===");
    Console.Write("Введите номер паспорта (или exit для выхода): ");
    string number = Console.ReadLine();

    if (number == "exit")
    {
        break;
    }

    Console.Write("Введите ФИО: ");
    string name = Console.ReadLine();

    Console.Write("Введите дату выдачи (день.месяц.год): ");
    string dateText = Console.ReadLine();

    try
    {
        // Пробуем создать паспорт
        ForeignPassport passport = new ForeignPassport(number, name, DateTime.Parse(dateText));
        passport.Print();
    }
    catch (ArgumentException ex)
    {
        // Наши проверки: пустой номер, буквы в номере, дата из будущего
        Console.WriteLine("Ошибка: " + ex.Message);
    }
    catch (FormatException)
    {
        // Дата введена неправильно
        Console.WriteLine("Ошибка: неправильный формат даты!");
    }

    Console.WriteLine();
}
