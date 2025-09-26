using System;
using System.Collections.Generic;

class Employee
{
    public int ID { get; set; }         // ID сотрудника
    public string FIO { get; set; }     // ФИО сотрудника
    public string Position { get; set; } // Должность
    public int Salary { get; set; }     // Зарплата
}

class Program
{
    static void Main(string[] args)
    {
        // создаем коллекцию сотрудников
        List<Employee> Company = new List<Employee>();

        // добавляем сотрудников в коллекцию
        Employee e1 = new Employee()
        {
            ID = 1,
            FIO = "Махотина А.",
            Position = "Инженер",
            Salary = 38000
        };
        Company.Add(e1);

        Company.Add(new Employee() { ID = 2, FIO = "Гуськов Б.", Position = "Менеджер", Salary = 45000 });
        Company.Add(new Employee() { ID = 3, FIO = "Лущенко А.", Position = "Директор", Salary = 60000 });
        Company.Add(new Employee() { ID = 4, FIO = "Кемаев А.", Position = "Инженер", Salary = 38000 });
        Company.Add(new Employee() { ID = 5, FIO = "Антонова С.", Position = "Менеджер", Salary = 40000 });

        Show(Company, "Начальный список сотрудников");

        Console.ReadKey();
    }

    static void Show(List<Employee> col, string comment)
    {
        Console.WriteLine("\n////////// " + comment + " //////////");
        foreach (Employee e in col)
        {
            Console.WriteLine($"Индекс = {col.IndexOf(e)}; Сотрудник: ID = {e.ID}, ФИО = {e.FIO}, Должность = {e.Position}, Зарплата = {e.Salary}");
        }
    }
}
