using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Position { get; set; }
}

class Program
{
    static List<Employee> employees = new List<Employee>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== Employee Management System =====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. View Employees");
            Console.WriteLine("3. Search Employee");
            Console.WriteLine("4. Delete Employee");
            Console.WriteLine("5. Exit");

            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddEmployee();
                    break;

                case "2":
                    ViewEmployees();
                    break;

                case "3":
                    SearchEmployee();
                    break;

                case "4":
                    DeleteEmployee();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void AddEmployee()
    {
        Employee employee = new Employee();

        Console.Write("ID: ");
        employee.Id = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        employee.Name = Console.ReadLine();

        Console.Write("Position: ");
        employee.Position = Console.ReadLine();

        employees.Add(employee);

        Console.WriteLine("Employee added.");
    }

    static void ViewEmployees()
    {
        foreach (var employee in employees)
        {
            Console.WriteLine($"{employee.Id} | {employee.Name} | {employee.Position}");
        }
    }

    static void SearchEmployee()
    {
        Console.Write("Enter ID: ");
        int id = int.Parse(Console.ReadLine());

        var employee = employees.FirstOrDefault(e => e.Id == id);

        if (employee != null)
            Console.WriteLine($"{employee.Name} - {employee.Position}");
        else
            Console.WriteLine("Employee not found.");
    }

    static void DeleteEmployee()
    {
        Console.Write("Enter ID: ");
        int id = int.Parse(Console.ReadLine());

        employees.RemoveAll(e => e.Id == id);

        Console.WriteLine("Employee removed.");
    }
}