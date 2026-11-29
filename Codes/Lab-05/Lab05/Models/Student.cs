using System.Collections.Generic;

namespace Lab05.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
