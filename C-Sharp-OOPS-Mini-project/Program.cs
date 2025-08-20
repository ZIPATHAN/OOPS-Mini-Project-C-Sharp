using System;

namespace SimpleLibraryApp
{
    class Book
    {
        private string title;
        private string author;
        private readonly string isbn;
        private double price;

        public string Title { get => title; set => title = value; }
        public string Author { get => author; set => author = value; }
        public string ISBN => isbn;  // Read-only
        public double Price { get => price; set => price = value; }

        public Book(string title, string author, string isbn, double price)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
            this.price = price;
        }

        public virtual void Display()
        {
            Console.WriteLine($"{title} by {author}, ISBN: {isbn}, Price: {price}");
        }
    }
    class EBook : Book
    {
        public double FileSizeMB { get; set; }

        public EBook(string title, string author, string isbn, double price, double fileSizeMB)
            : base(title, author, isbn, price)
        {
            FileSizeMB = fileSizeMB;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"File Size: {FileSizeMB} MB");
        }
    }
    class Member
    {
        private string name;
        private string memberID;
        private Book[] borrowedBooks = new Book[5];
        private int count = 0;

        public string Name => name;
        public string MemberID => memberID;

        public Member(string name, string memberID)
        {
            this.name = name;
            this.memberID = memberID;
        }

        public virtual void BorrowBook(Book book)
        {
            if (count < borrowedBooks.Length)
            {
                borrowedBooks[count++] = book;
                Console.WriteLine($"{name} borrowed: {book.Title}");
            }
            else
            {
                Console.WriteLine($"{name} has reached the borrowing limit.");
            }
        }

        public void ShowBorrowedBooks()
        {
            Console.WriteLine($"\n{name}'s Borrowed Books:");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"- {borrowedBooks[i].Title}");
            }
        }
    }
    class PremiumMember : Member
    {
        public PremiumMember(string name, string memberID) : base(name, memberID) { }

        public void AccessPremiumContent()
        {
            Console.WriteLine($"{Name} is accessing premium content.");
        }
    }
    class Library
    {
        private Book[] books = new Book[10];
        private int bookCount = 0;

        // Add book using Book object
        public void AddBook(Book book)
        {
            if (bookCount < books.Length)
            {
                books[bookCount++] = book;
                Console.WriteLine($"Added: {book.Title}");
            }
            else
            {
                Console.WriteLine("Library is full.");
            }
        }

        // Overloaded: Add book using details
        public void AddBook(string title, string author, string isbn, double price)
        {
            AddBook(new Book(title, author, isbn, price));
        }

        public void ShowBooks()
        {
            Console.WriteLine("\nBooks in Library:");
            for (int i = 0; i < bookCount; i++)
            {
                books[i].Display();
            }
        }

        public Book GetBook(int index)
        {
            if (index >= 0 && index < bookCount)
                return books[index];
            return null;
        }
        public void ShowAvailableBooks()
        {
            Console.WriteLine("\nAvailable Books:");
            for (int i = 0; i < bookCount; i++)
            {
                Console.WriteLine($"- {books[i].Title}");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            // Add a regular book
            library.AddBook("C# Basics", "John Doe", "11111", 99.99);

            // Create and display EBook before adding
            EBook advancedEBook = new EBook("Expert C#", "Simran Kaur", "55331", 89.99, 15.3);
            advancedEBook.Display();  // Optional preview
            library.AddBook(advancedEBook);

            // Show all books in library
            library.ShowBooks();

            // Create members
            Member regular = new Member("Swapnil", "M001");
            PremiumMember premium = new PremiumMember("Anjali", "P001");

            // Borrowing
            regular.BorrowBook(library.GetBook(0));  // C# Basics
            premium.BorrowBook(library.GetBook(1));  // Expert C#

            // Show borrowed books
            regular.ShowBorrowedBooks();
            premium.ShowBorrowedBooks();

            // Premium access
            premium.AccessPremiumContent();

            library.ShowAvailableBooks();
        }
    }
}
