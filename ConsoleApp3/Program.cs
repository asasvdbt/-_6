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

        // Фильтрация — все менеджеры
        List<Employee> CompManagers = Company.FindAll(x => x.Position == "Менеджер");
        Show(CompManagers, "Менеджеры компании");

        // Сортировка по зарплате
        Company.Sort(CompareSalary);
        Show(Company, "Сортировка по зарплате");

        // Сортировка по ФИО
        Company.Sort(CompareFIO);
        Show(Company, "Сортировка по ФИО");

        Console.ReadKey();
    }

    // Метод для вывода коллекции
    static void Show(List<Employee> col, string comment)
    {
        Console.WriteLine("\n////////// " + comment + " //////////");
        foreach (Employee e in col)
        {
            Console.WriteLine($"Индекс = {col.IndexOf(e)}; Сотрудник: ID = {e.ID}, ФИО = {e.FIO}, Должность = {e.Position}, Зарплата = {e.Salary}");
        }
    }

    // Сравнение по зарплате
    static int CompareSalary(Employee e1, Employee e2)
    {
        if (e1.Salary < e2.Salary) return -1;
        if (e1.Salary == e2.Salary) return 0;
        return 1;
    }

    // Сравнение по ФИО
    static int CompareFIO(Employee e1, Employee e2)
    {
        return e1.FIO.CompareTo(e2.FIO);
    }
}
