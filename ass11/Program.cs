namespace StudentGradeApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Student student1 = new Student() { Name = "Alice", Scores = new List<double> { 85, 90, 78 } };
            Student student2 = new Student() { Name = "Bob", Scores = new List<double> { 70, 65, 80 } };

            Console.WriteLine($"{student1.Name} - Average Score: {student1.CalculateAverage()}, Grade: {student1.GetGrade()}");
            Console.WriteLine($"{student2.Name} - Average Score: {student2.CalculateAverage()}, Grade: {student2.GetGrade()}");
        }
    }

    public class Student
    {
        public string Name { get; set; }
        public List<double> Scores { get; set; }

        public double CalculateAverage()
        {
            return Scores.Average();
        }

        public string GetGrade()
        {
            double average = CalculateAverage();
            if (average >= 90) return "A";
            else if (average >= 80) return "B";
            else if (average >= 70) return "C";
            else if (average >= 60) return "D";
            else return "F";
        }
    }
}