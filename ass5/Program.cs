namespace BookApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Book book1 = new Book() { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 10.99 };
            Book book2 = new Book() { Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 8.99 };
            Book book3 = new Book() { Title = "1984", Author = "George Orwell", Price = 9.99 };

            book1.DisplayBook();
            book2.DisplayBook();
            book3.DisplayBook();
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }

        public void DisplayBook()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, Price: ${Price}");
        }
    }
}