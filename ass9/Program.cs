namespace InventoryApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Product product1 = new Product() { Name = "Laptop", Quantity = 10, Price = 999.99 };
            Product product2 = new Product() { Name = "Smartphone", Quantity = 20, Price = 499.99 };

            product1.UpdateStock(5); // Increase stock
            product1.UpdateStock(-3); // Decrease stock

            product2.UpdateStock(10); // Increase stock
            product2.UpdateStock(-15); // Decrease stock
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }

        public void UpdateStock(int amount)
        {
            Quantity += amount;
            Console.WriteLine($"Updated stock for {Name}. New quantity: {Quantity}");
        }
    }
}