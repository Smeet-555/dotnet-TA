using System;

namespace Lab02
{
    public class Patient
    {
        public int Patient_ID;
        public string Name;
        public int Age;
        public string Disease;

        public Patient(int patientId, string name, int age, string disease)
        {
            Patient_ID = patientId;
            Name = name;
            Age = age;
            Disease = disease;
        }

        public void DisplayPatientDetails()
        {
            Console.WriteLine($"Patient ID: {Patient_ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Disease: {Disease}");
        }

        public static void Run()
        {
            Console.WriteLine("Clinic Patient Records");
            Console.WriteLine();

            Console.Write("Enter number of patients: ");
            int count = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            Patient[] patients = new Patient[count];

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Patient {i + 1}");

                Console.Write("Enter Patient ID: ");
                int patientId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Age: ");
                int age = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Disease: ");
                string disease = Console.ReadLine();

                patients[i] = new Patient(patientId, name, age, disease);
                Console.WriteLine();
            }

            Console.WriteLine("Patient Details");
            for (int i = 0; i < count; i++)
            {
                patients[i].DisplayPatientDetails();
                Console.WriteLine();
            }
        }
    }
}
