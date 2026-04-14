namespace CalculatorApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Calculator calculator = new Calculator();

            double num1 = 10;
            double num2 = 5;

            Console.WriteLine($"Addition: {num1} + {num2} = {calculator.Add(num1, num2)}");
            Console.WriteLine($"Subtraction: {num1} - {num2} = {calculator.Subtract(num1, num2)}");
            Console.WriteLine($"Multiplication: {num1} * {num2} = {calculator.Multiply(num1, num2)}");
            Console.WriteLine($"Division: {num1} / {num2} = {calculator.Divide(num1, num2)}");
        }
    }

    public class Calculator
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }

        public double Divide(double a, double b)
        {
            if (b != 0)
            {
                return a / b;
            }
            else
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                return 0; // Return 0 or throw an exception as needed
            }
        }
    }
}