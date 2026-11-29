using System;
using System.Collections.Generic;

namespace Lab03
{
    public class StudentGradeBook
    {
        public class Student
        {
            public int Id;
            public string Name;
            public Dictionary<string, int> Marks;
        }

        public static void Run()
        {
            Dictionary<int, Student> gradeBook = new Dictionary<int, Student>();

            while (true)
            {
                Console.WriteLine("Student Grade Book");
                Console.WriteLine();
                Console.WriteLine("1. Add/Update Student");
                Console.WriteLine("2. Calculate Percentage");
                Console.WriteLine("3. Display Report");
                Console.WriteLine("4. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddOrUpdateStudent(gradeBook);
                        break;
                    case 2:
                        CalculatePercentage(gradeBook);
                        break;
                    case 3:
                        DisplayReport(gradeBook);
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        public static void AddOrUpdateStudent(Dictionary<int, Student> gradeBook)
        {
            Console.WriteLine("Add/Update Student");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter number of subjects: ");
            int subjectCount = Convert.ToInt32(Console.ReadLine());

            Dictionary<string, int> marks = new Dictionary<string, int>();

            for (int i = 0; i < subjectCount; i++)
            {
                Console.Write($"Enter Subject {i + 1} name: ");
                string subject = Console.ReadLine();

                Console.Write($"Enter marks for {subject}: ");
                int mark = Convert.ToInt32(Console.ReadLine());

                marks[subject] = mark;
            }

            Student student = new Student
            {
                Id = id,
                Name = name,
                Marks = marks
            };

            if (gradeBook.ContainsKey(id))
            {
                gradeBook[id] = student;
                Console.WriteLine("Student updated successfully.");
            }
            else
            {
                gradeBook.Add(id, student);
                Console.WriteLine("Student added successfully.");
            }
        }

        public static void CalculatePercentage(Dictionary<int, Student> gradeBook)
        {
            Console.WriteLine("Calculate Percentage");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            if (gradeBook.ContainsKey(id))
            {
                Student student = gradeBook[id];
                int totalMarks = 0;
                int maxMarks = student.Marks.Count * 100;

                foreach (var mark in student.Marks.Values)
                {
                    totalMarks += mark;
                }

                double percentage = (double)totalMarks / maxMarks * 100;

                Console.WriteLine($"Student: {student.Name}");
                Console.WriteLine($"Total Marks: {totalMarks}");
                Console.WriteLine($"Maximum Marks: {maxMarks}");
                Console.WriteLine($"Percentage: {percentage:F2}%");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        public static void DisplayReport(Dictionary<int, Student> gradeBook)
        {
            Console.WriteLine("Display Report");
            Console.WriteLine();

            if (gradeBook.Count == 0)
            {
                Console.WriteLine("No students in grade book.");
                return;
            }

            foreach (var kvp in gradeBook)
            {
                Student student = kvp.Value;
                Console.WriteLine($"Student ID: {student.Id}");
                Console.WriteLine($"Name: {student.Name}");

                foreach (var mark in student.Marks)
                {
                    Console.WriteLine($"{mark.Key}: {mark.Value}");
                }

                int totalMarks = 0;
                foreach (var mark in student.Marks.Values)
                {
                    totalMarks += mark;
                }

                int maxMarks = student.Marks.Count * 100;
                double percentage = (double)totalMarks / maxMarks * 100;

                Console.WriteLine($"Total: {totalMarks}/{maxMarks}");
                Console.WriteLine($"Percentage: {percentage:F2}%");
                Console.WriteLine();
            }
        }
    }
}
