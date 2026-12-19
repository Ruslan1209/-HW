using System;

class ForeignPassport
{
    public string Number;   
    public string FullName; 
    public DateTime IssueDate; 

    public ForeignPassport(string number, string fullName, DateTime issueDate)
    {
        if (string.IsNullOrEmpty(number))
            throw new ArgumentException("Номер паспорта не может быть пустым!");

        if (string.IsNullOrEmpty(fullName))
            throw new ArgumentException("ФИО не может быть пустым!");

        if (issueDate > DateTime.Now)
            throw new ArgumentException("Дата выдачи не может быть в будущем!");

        this.Number = number;
        this.FullName = fullName;
        this.IssueDate = issueDate;
    }

    public void Print()
    {
        Console.WriteLine("Паспорт № " + Number);
        Console.WriteLine("Владелец: " + FullName);
        Console.WriteLine("Дата выдачи: " + IssueDate.ToShortDateString());
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введите номер паспорта: ");
            string number = Console.ReadLine();

            Console.Write("Введите ФИО: ");
            string fullName = Console.ReadLine();

            Console.Write("Введите дату выдачи (год-месяц-день, например 2020-05-15): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            ForeignPassport passport = new ForeignPassport(number, fullName, date);
            Console.WriteLine();
            Console.WriteLine("Паспорт успешно создан:");
            passport.Print();
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: дата введена неправильно!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}
