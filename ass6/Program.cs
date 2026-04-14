namespace EmployeeApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Employee employee1 = new Employee() { Name = "Alice", Salary = 3000 };
            Employee employee2 = new Employee() { Name = "Bob", Salary = 4500 };

            Console.WriteLine($"Annual Salary of {employee1.Name}: ${employee1.CalculateAnnualSalary()}");
            Console.WriteLine($"Annual Salary of {employee2.Name}: ${employee2.CalculateAnnualSalary()}");
        }
    }

    public class Employee
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        public double CalculateAnnualSalary()
        {
            return Salary * 12;
        }
    }
}