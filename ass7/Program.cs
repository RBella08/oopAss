namespace CircleApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Circle circle1 = new Circle() { Radius = 5 };
            Circle circle2 = new Circle() { Radius = 10 };

            Console.WriteLine($"Circle 1 - Area: {circle1.CalculateArea()}, Circumference: {circle1.CalculateCircumference()}");
            Console.WriteLine($"Circle 2 - Area: {circle2.CalculateArea()}, Circumference: {circle2.CalculateCircumference()}");
        }
    }

    public class Circle
    {
        public double Radius { get; set; }

        public double CalculateArea()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }

        public double CalculateCircumference()
        {
            return 2 * Math.PI * Radius;
        }
    }
}