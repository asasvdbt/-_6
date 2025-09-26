using System;
using System.Collections.Generic;

class Employee
{
    public int ID { get; set; }
    public string FIO { get; set; }
    public string Position { get; set; }
    public int Salary { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        List<Employee> Company = new List<Employee>();



        Show(Company, "Начальный список сотрудников");

        // Вставляем нового сотрудника перед ID == 3
        Employee newEmp = new Employee()
        {
            ID = 6,
            FIO = "Семенов Б.",
            Position = "Менеджер",
            Salary = 58000
        };

        int index = Company.FindIndex(x => x.ID == 3);
        if (index != -1)
        {
            Company.Insert(index, newEmp);
            Show(Company, "Вставлен Семенов Б. перед ID == 3");
        }

        // Удаление сотрудника с ID == 4
        Employee toDelete = Company.Find(x => x.ID == 4);
        if (toDelete != null)
        {
            Company.Remove(toDelete);
            Show(Company, "Удалён сотрудник с ID == 4");
        }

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
