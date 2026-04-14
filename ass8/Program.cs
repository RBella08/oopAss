namespace LibraryApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            LibraryBook book1 = new LibraryBook() { Title = "The Great Gatsby", IsAvailable = true };
            LibraryBook book2 = new LibraryBook() { Title = "To Kill a Mockingbird", IsAvailable = true };

            book1.BorrowBook();
            book1.BorrowBook(); // Attempt to borrow again

            book2.BorrowBook();
            book2.ReturnBook();
            book2.BorrowBook(); // Borrow again after returning
        }
    }

    public class LibraryBook
    {
        public string Title { get; set; }
        public bool IsAvailable { get; set; }

        public void BorrowBook()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"You have borrowed '{Title}'.");
            }
            else
            {
                Console.WriteLine($"Sorry, '{Title}' is currently unavailable.");
            }
        }

        public void ReturnBook()
        {
            IsAvailable = true;
            Console.WriteLine($"You have returned '{Title}'.");
        }
    }
}