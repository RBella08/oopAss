
using System;
namespace StudentApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Student student1 = new Student() { Id = 1, Name = "Bella", Age = 26 };
            Student student2 = new Student() { Id = 2, Name = "Ayomide", Age = 14 };
            Student student3 = new Student() { Id = 3, Name = "Bolu", Age = 30 };

            student1.DisplayInfo();
            student2.DisplayInfo();
            student3.DisplayInfo();
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Age: {Age}");
        }
    }
}
