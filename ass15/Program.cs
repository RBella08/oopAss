namespace VehicleManagementApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Car car = new Car() { Brand = "Toyota", Speed = 120 };
            Bike bike = new Bike() { Brand = "Tvs", Speed = 80 };

            car.Move();
            bike.Move();
        }
    }

    public class Vehicle
    {
        public string Brand { get; set; }
        public int Speed { get; set; }

        public virtual void Move()
        {
            Console.WriteLine($"The {Brand} is moving at {Speed} km/h.");
        }
    }

    public class Car : Vehicle
    {
        public override void Move()
        {
            Console.WriteLine($"The car {Brand} is driving at {Speed} km/h.");
        }
    }

    public class Bike : Vehicle
    {
        public override void Move()
        {
            Console.WriteLine($"The bike {Brand} is riding at {Speed} km/h.");
        }
    }
}