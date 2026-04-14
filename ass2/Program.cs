namespace CarApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Car car1 = new Car() { Brand = "Haudi", Model = "Q5", Year = 2022 };
            Car car2 = new Car() { Brand = "Lexus", Model = "RX", Year = 2023 };
            Car car3 = new Car() { Brand = "Texla", Model = "Model S", Year = 2024 };

            car1.StartCar();
            car2.StartCar();
            car3.StartCar();
        }
    }

    public class Car
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public void StartCar()
        {
            Console.WriteLine($"The {Brand} {Model} is starting.");
        }
    }
}