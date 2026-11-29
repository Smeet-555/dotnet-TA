using Lab05.Models;

namespace Lab05.Data
{
    public static class StudentData
    {
        public static List<Student> Students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Rahul Patel",
                Subjects = new List<Subject>
                {
                    new Subject { Id = 1, Name = "C# Programming" },
                    new Subject { Id = 2, Name = "DBMS" },
                    new Subject { Id = 3, Name = "Mathematics" }
                }
            },
            new Student
            {
                Id = 2,
                Name = "Neha Shah",
                Subjects = new List<Subject>
                {
                    new Subject { Id = 4, Name = "Computer Networks" },
                    new Subject { Id = 5, Name = "Operating Systems" },
                    new Subject { Id = 6, Name = "Java" }
                }
            },
            new Student
            {
                Id = 3,
                Name = "Amit Mehta",
                Subjects = new List<Subject>
                {
                    new Subject { Id = 7, Name = "C# Programming" },
                    new Subject { Id = 8, Name = "Data Structures" },
                    new Subject { Id = 9, Name = "DBMS" }
                }
            },
            new Student
            {
                Id = 4,
                Name = "Priya Desai",
                Subjects = new List<Subject>
                {
                    new Subject { Id = 10, Name = "Mathematics" },
                    new Subject { Id = 11, Name = "Computer Networks" },
                    new Subject { Id = 12, Name = "Python" }
                }
            },
            new Student
            {
                Id = 5,
                Name = "Raj Joshi",
                Subjects = new List<Subject>
                {
                    new Subject { Id = 13, Name = "Java" },
                    new Subject { Id = 14, Name = "DBMS" },
                    new Subject { Id = 15, Name = "Operating Systems" }
                }
            }
        };
    }
}
