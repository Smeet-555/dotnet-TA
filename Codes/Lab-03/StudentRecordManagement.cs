using System;
using System.Collections.Generic;

namespace Lab03
{
    public class StudentRecordManagement
    {
        public class Student
        {
            public int Id;
            public string Name;
            public int Age;
            public string Course;
        }

        public static void Run()
        {
            List<Student> students = new List<Student>();

            while (true)
            {
                Console.WriteLine("Student Record Management");
                Console.WriteLine();
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Display All Students");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Update Student");
                Console.WriteLine("5. Delete Student");
                Console.WriteLine("6. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddStudent(students);
                        break;
                    case 2:
                        DisplayStudents(students);
                        break;
                    case 3:
                        SearchStudent(students);
                        break;
                    case 4:
                        UpdateStudent(students);
                        break;
                    case 5:
                        DeleteStudent(students);
                        break;
                    case 6:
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

        public static void AddStudent(List<Student> students)
        {
            Console.WriteLine("Add Student");
            Console.WriteLine();

            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Course: ");
            string course = Console.ReadLine();

            Student student = new Student
            {
                Id = id,
                Name = name,
                Age = age,
                Course = course
            };

            students.Add(student);
            Console.WriteLine("Student added successfully.");
        }

        public static void DisplayStudents(List<Student> students)
        {
            Console.WriteLine("Display All Students");
            Console.WriteLine();

            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (Student student in students)
            {
                Console.WriteLine($"ID: {student.Id}");
                Console.WriteLine($"Name: {student.Name}");
                Console.WriteLine($"Age: {student.Age}");
                Console.WriteLine($"Course: {student.Course}");
                Console.WriteLine();
            }
        }

        public static void SearchStudent(List<Student> students)
        {
            Console.WriteLine("Search Student");
            Console.WriteLine();

            Console.Write("Enter Student ID to search: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student student = students.Find(s => s.Id == id);

            if (student != null)
            {
                Console.WriteLine("Student Found:");
                Console.WriteLine($"ID: {student.Id}");
                Console.WriteLine($"Name: {student.Name}");
                Console.WriteLine($"Age: {student.Age}");
                Console.WriteLine($"Course: {student.Course}");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        public static void UpdateStudent(List<Student> students)
        {
            Console.WriteLine("Update Student");
            Console.WriteLine();

            Console.Write("Enter Student ID to update: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student student = students.Find(s => s.Id == id);

            if (student != null)
            {
                Console.Write("Enter new Name (leave blank to keep current): ");
                string name = Console.ReadLine();
                if (!string.IsNullOrEmpty(name))
                {
                    student.Name = name;
                }

                Console.Write("Enter new Age (leave blank to keep current): ");
                string ageInput = Console.ReadLine();
                if (!string.IsNullOrEmpty(ageInput))
                {
                    student.Age = Convert.ToInt32(ageInput);
                }

                Console.Write("Enter new Course (leave blank to keep current): ");
                string course = Console.ReadLine();
                if (!string.IsNullOrEmpty(course))
                {
                    student.Course = course;
                }

                Console.WriteLine("Student updated successfully.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        public static void DeleteStudent(List<Student> students)
        {
            Console.WriteLine("Delete Student");
            Console.WriteLine();

            Console.Write("Enter Student ID to delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student student = students.Find(s => s.Id == id);

            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine("Student deleted successfully.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
    }
}
