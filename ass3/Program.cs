namespace RectangleApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Rectangle rect1 = new Rectangle() { Length = 5, Width = 3 };
            Rectangle rect2 = new Rectangle() { Length = 10, Width = 4 };

            Console.WriteLine($"Area of Rectangle 1: {rect1.CalculateArea()}");
            Console.WriteLine($"Area of Rectangle 2: {rect2.CalculateArea()}");
        }
    }

    public class Rectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public double CalculateArea()
        {
            return Length * Width;
        }
    }
}