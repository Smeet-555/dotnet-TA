using System;

namespace Lab02
{
    public class Employee
    {
        public int Emp_ID;
        public string Name;
        public string Department;
        public string Designation;
        public decimal Salary;

        public void GetEmpDetails()
        {
            Console.Write("Enter Employee ID: ");
            Emp_ID = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            Name = Console.ReadLine();

            Console.Write("Enter Department: ");
            Department = Console.ReadLine();

            Console.Write("Enter Designation: ");
            Designation = Console.ReadLine();

            Console.Write("Enter Salary: ");
            Salary = Convert.ToDecimal(Console.ReadLine());
        }

        public void DisplayEmpDetails()
        {
            Console.WriteLine($"ID: {Emp_ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Designation: {Designation}");
            Console.WriteLine($"Salary: {Salary}");
        }

        public static void Run()
        {
            Console.WriteLine("Employee Details");
            Console.WriteLine("Enter details of 5 employees.");
            Console.WriteLine();

            Employee[] employees = new Employee[5];

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Employee {i + 1}");
                employees[i] = new Employee();
                employees[i].GetEmpDetails();
                Console.WriteLine();
            }

            Console.WriteLine("Employee Details");
            for (int i = 0; i < 5; i++)
            {
                employees[i].DisplayEmpDetails();
                Console.WriteLine();
            }
        }
    }
}
