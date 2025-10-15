using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Reflection.Metadata.BlobBuilder;

namespace Library_OOP
{
    public class Library
    {
        public List<Book> Books { get; set; } = [];
        public List<Book> LoanedBooks { get; set; } = [];


        //adds a new book into the library
        public void AddBook()
        {
            Console.WriteLine("Skriv en boktitel du vill lägga till i biblioteket.");
            string input = Input.GetString();

            Book book = new Book(input);
            Books.Add(book);

            Console.WriteLine($"{book.Title} lades till i biblioteket.");
        }


        //returns a book to the user using its index providing it exists
        public Book? GetBook(int index)
        {
            if (Books.Count < index)
            {
                return null;
            }

            Book? book = Books[index];
            if (book != null && !LoanedBooks.Contains(book))
            {
                LoanedBooks.Add(book);
                book.SetReturnDate(DateTime.Now.AddDays(7));
            }
            return book;
        }


        //gets a list of all the available books in the library
        public List<Book> GetAvailableBooks()
        {
            List<Book> availableBooks = [];
            foreach (Book book in Books)
            {
                if (!LoanedBooks.Contains(book))
                {
                    availableBooks.Add(book);
                }
            }
            return availableBooks;
        }


        public void ShowBooks()
        {
            for (int i = 0; i < GetAvailableBooks().Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Books[i].Title}");
            }
        }


        public void SearchForBook()
        {
            Console.WriteLine("Skriv en boktitel för att söka efter den.");
            string input = Input.GetString();
            Book? book = null;
            for (int i = 0; i < GetAvailableBooks().Count; i++)
            {
                if (Books[i].Title == input)
                {
                    book = Books[i];
                    Console.WriteLine($"{i + 1}: {Books[i].Title}");
                }
            }

            if (book == null)
            {
                Console.WriteLine($"Kunde inte hitta någon bok med titeln {input}.");
            }
        }


        public void BorrowBook(User user)
        {
            Console.WriteLine("Vilken bok vill du låna?");
            List<Book> books = GetAvailableBooks();
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i].Title}");
            }
            int input = Input.GetInt() - 1;
            Book? book = GetBook(input);
            if (book != null)
            {
                user.Loans.Add(book);
                Console.WriteLine($"{user.Name} " +
                    $"lånar {book.Title}, " +
                    $"åter {book.ReturnDate}");
            }
            else
            {
                Console.WriteLine($"Det finns inga fler kopior av {books[input]} att låna.");
            }
        }


        public void ReturnBook(User user)
        {
            if (user.Loans.Count == 0)
            {
                Console.WriteLine("Du har inga lånade böcker.");
                return;
            }

            Console.WriteLine("Vilken bok vill du lämna tillbaka?");
            for (int i = 0; i < user.Loans.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {user.Loans[i].Title}, åter {user.Loans[i].ReturnDate}");
            }
            int input = Input.GetInt() - 1;
            if (user.Loans[input] != null)
            {
                if (LoanedBooks.Contains(user.Loans[input]))
                {
                    LoanedBooks.Remove(user.Loans[input]);
                }
                Console.WriteLine($"{user.Name} lämnar tillbaka en kopia av {user.Loans[input].Title}");
                user.Loans.RemoveAt(input);
            }
            else
            {
                Console.WriteLine($"Hittar ingen bok på plats {input + 1} i lånelistan.");
            }
        }


        public void SetLibraryData(DataContainer data)
        {
            foreach (Book book in data.Books)
            {
                Books.Add(book);
            }

            foreach (Book book in data.LoanedBooks)
            {
                LoanedBooks.Add(book);
            }
        }
    }
}
