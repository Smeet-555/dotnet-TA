using System;

namespace Lab02
{
    public class Car
    {
        public string Make;
        public string Model;
        public int Year;
        public string FuelType;
        public int Horsepower;

        public Car(string make, string model, int year, string fuelType, int horsepower)
        {
            Make = make;
            Model = model;
            Year = year;
            FuelType = fuelType;
            Horsepower = horsepower;
        }

        public void DisplayCarDetails()
        {
            Console.WriteLine($"Make: {Make}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Fuel Type: {FuelType}");
            Console.WriteLine($"Horsepower: {Horsepower}");
        }

        public static void Run()
        {
            Console.WriteLine("Premium Sports Car Details");
            Console.WriteLine();

            Console.Write("Enter Make: ");
            string make = Console.ReadLine();

            Console.Write("Enter Model: ");
            string model = Console.ReadLine();

            Console.Write("Enter Year: ");
            int year = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Fuel Type: ");
            string fuelType = Console.ReadLine();

            Console.Write("Enter Horsepower: ");
            int horsepower = Convert.ToInt32(Console.ReadLine());

            Car car = new Car(make, model, year, fuelType, horsepower);

            Console.WriteLine();
            Console.WriteLine("Car Details");
            car.DisplayCarDetails();
        }
    }
}
