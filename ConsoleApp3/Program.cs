using System;
using System.Collections.Generic;

class Employee
{
    public int ID { get; set; }
    public string FIO { get; set; }
    public string Position { get; set; }
    public int Salary { get; set; }
}

...

List<Employee> Company = new List<Employee>();

Company.Add(new Employee() { ID = 1, FIO = "Махотина А.", Position = "Инженер", Salary = 38000 });
Company.Add(new Employee() { ID = 2, FIO = "Гуськов Б.", Position = "Менеджер", Salary = 45000 });
Company.Add(new Employee() { ID = 3, FIO = "Лущенко А.", Position = "Директор", Salary = 60000 });
Company.Add(new Employee() { ID = 4, FIO = "Кемаев А.", Position = "Инженер", Salary = 38000 });
Company.Add(new Employee() { ID = 5, FIO = "Антонова С.", Position = "Менеджер", Salary = 40000 });

Show(Company, "Начальный список сотрудников");
