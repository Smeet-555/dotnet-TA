using System;

namespace Lab02
{
    public class Faculty
    {
        public int ID;
        public string Name;
        public int Age;
        public double Weight;
        public double Height;

        public void GetFacultyDetails()
        {
            Console.Write("Enter Faculty ID: ");
            ID = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            Name = Console.ReadLine();

            Console.Write("Enter Age: ");
            Age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Weight: ");
            Weight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Height: ");
            Height = Convert.ToDouble(Console.ReadLine());
        }

        public void DisplayFacultyDetails()
        {
            Console.WriteLine($"Faculty ID: {ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Height: {Height}");
        }

        public static void Run()
        {
            Console.WriteLine("Faculty Details");
            Console.WriteLine();

            Faculty faculty = new Faculty();

            faculty.GetFacultyDetails();

            Console.WriteLine();
            faculty.DisplayFacultyDetails();
        }
    }
}
