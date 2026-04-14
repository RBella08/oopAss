namespace CourseRegistrationApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Course course1 = new Course() { Name = "Mathematics" };
            Course course2 = new Course() { Name = "Physics" };

            Student student = new Student() { Name = "Alice" };
            student.RegisterCourse(course1);
            student.RegisterCourse(course2);

            Console.WriteLine($"{student.Name} is registered for the following courses:");
            foreach (var course in student.Courses)
            {
                Console.WriteLine(course.Name);
            }
        }
    }

    public class Course
    {
        public string Name { get; set; }
    }

    public class Student
    {
        public string Name { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();

        public void RegisterCourse(Course course)
        {
            Courses.Add(course);
            Console.WriteLine($"Registered for course: {course.Name}");
        }
    }
}