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


        //gets a list of all the available books in the library
        public List<Book> GetAvailableBooks()
        {
            if (LoanedBooks.Count == 0)
            {
                return Books;
            }

            List<Book> availableBooks = [];
            foreach (Book book in Books)
            {
                availableBooks.Add(book);
                foreach (Book loan in LoanedBooks)
                {
                    if (book.Title == loan.Title)
                    {
                        availableBooks.Remove(book);
                    }
                }
            }
            return availableBooks;
        }


        public void ShowBooks()
        {
            List<Book> availableBooks = GetAvailableBooks();
            for (int i = 0; i < availableBooks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableBooks[i].Title}");
            }
        }


        public void SearchForBook()
        {
            Console.WriteLine("Skriv en boktitel för att söka efter den.");
            string input = Input.GetString();
            Book? book = null;
            List<Book> availableBooks = GetAvailableBooks();
            for (int i = 0; i < availableBooks.Count; i++)
            {
                if (availableBooks[i].Title == input)
                {
                    book = availableBooks[i];
                    Console.WriteLine($"{i + 1}: {availableBooks[i].Title}");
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
            List<Book> availableBooks = GetAvailableBooks();
            for (int i = 0; i < availableBooks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableBooks[i].Title}");
            }
            int input = Input.GetIndex(availableBooks.Count) - 1;
            if (availableBooks.Count > 0)
            {
                LoanedBooks.Add(availableBooks[input]);
                user.Loans.Add(availableBooks[input]);
                availableBooks[input].SetReturnDate(DateTime.Now.AddDays(7));

                Console.WriteLine($"{user.Name} " +
                    $"lånar {availableBooks[input].Title}, " +
                    $"åter {availableBooks[input].ReturnDate}");
            }
            else
            {
                Console.WriteLine($"Det finns inga böcker att låna.");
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
            int input = Input.GetIndex(user.Loans.Count) - 1;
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
    }
}
