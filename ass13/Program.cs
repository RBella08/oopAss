namespace ECommerceApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Product product1 = new Product() { Name = "Laptop", Price = 999.99 };
            Product product2 = new Product() { Name = "Smartphone", Price = 499.99 };

            Cart cart = new Cart();
            cart.AddProduct(product1);
            cart.AddProduct(product2);

            Console.WriteLine($"Total Price: ${cart.GetTotalPrice()}");

            cart.RemoveProduct(product1);
            Console.WriteLine($"Total Price after removing laptop: ${cart.GetTotalPrice()}");
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
    }

    public class Cart
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            products.Add(product);
            Console.WriteLine($"Added {product.Name} to cart.");
        }

        public void RemoveProduct(Product product)
        {
            if (products.Remove(product))
            {
                Console.WriteLine($"Removed {product.Name} from cart.");
            }
            else
            {
                Console.WriteLine($"{product.Name} not found in cart.");
            }
        }

        public double GetTotalPrice()
        {
            return products.Sum(p => p.Price);
        }
    }
}