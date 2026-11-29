using System;

namespace Lab02
{
    public class Cube
    {
        public double Side;

        public Cube(double side)
        {
            Side = side;
        }

        public double CalculateVolume()
        {
            return Side * Side * Side;
        }

        public static void Run()
        {
            Console.WriteLine("Cube Volume Calculator");
            Console.WriteLine();

            Console.Write("Enter side length: ");
            double side = Convert.ToDouble(Console.ReadLine());

            Cube cube = new Cube(side);

            double volume = cube.CalculateVolume();

            Console.WriteLine($"Side: {cube.Side}");
            Console.WriteLine($"Volume: {volume}");
        }
    }
}
