using System.Xml.Linq;

namespace Library_OOP
{
    public class Library
    {
        public List<LoanBook> Books { get; set; } = [];


        //adds a new book into the library
        public void AddBook()
        {
            Console.WriteLine("Skriv en boktitel du vill lägga till i biblioteket.");
            string input = Input.GetString();

            Console.WriteLine($"Hur många kopior av {input} vill du lägga till?");
            int copies = Input.GetInt();

            LoanBook book = new LoanBook(input, copies);
            Books.Add(book);

            Console.WriteLine($"{book.Title} lades till i biblioteket.");
        }


        //gets a list of all the available books in the library
        public List<LoanBook> GetAvailableBooks()
        {
            List<LoanBook> availableBooks = [];
            for (int i = 0; i < Books.Count; i++)
            {
                if (Books[i].Copies > Books[i].LoanedCopies)
                {
                    availableBooks.Add(Books[i]);
                }
            }
            return availableBooks;
        }


        public void ShowBooks()
        {
            var availableBooks = GetAvailableBooks();
            for (int i = 0; i < availableBooks.Count; i++)
            {
                int remaining = availableBooks[i].Copies - availableBooks[i].LoanedCopies;
                Console.WriteLine($"{i + 1}. {availableBooks[i].Title}, " +
                    $"tillgängliga exemplar: {remaining}");
            }
        }


        public void SearchForBook()
        {
            Console.WriteLine("Skriv en boktitel för att söka efter den.");
            string input = Input.GetString();

            LoanBook? book = null;
            var availableBooks = GetAvailableBooks();
            for (int i = 0; i < availableBooks.Count; i++)
            {
                if (availableBooks[i].Title == input)
                {
                    book = availableBooks[i];
                    int remaining = book.Copies - book.LoanedCopies;
                    Console.WriteLine($"{i + 1}: {availableBooks[i].Title}, " +
                        $"tillgängliga exemplar: {remaining}");
                }
            }

            if (book == null)
            {
                Console.WriteLine($"Kunde inte hitta någon bok med titeln {input}.");
            }
        }


        public void LendBook(User user)
        {
            Console.WriteLine("Vilken bok vill du låna?");

            var availableBooks = GetAvailableBooks();
            for (int i = 0; i < availableBooks.Count; i++)
            {
                int remaining = availableBooks[i].Copies - availableBooks[i].LoanedCopies;
                Console.WriteLine($"{i + 1}. {availableBooks[i].Title}, " +
                    $"tillgängliga exemplar: {remaining}");
            }

            int input = Input.GetIndex(availableBooks.Count) - 1;
            if (availableBooks.Count > 0)
            {
                user.BorrowBook(availableBooks[input].Title);
                availableBooks[input].LoanedCopies++;

                Console.WriteLine($"{user.Name} lånar {availableBooks[input].Title}");
            }
            else
            {
                Console.WriteLine($"Det finns inga böcker att låna.");
            }
        }


        public void ReturnBook(User user)
        {
            if (user.DisplayLoans())
            {
                Console.WriteLine("Vilken bok vill du lämna tillbaka?");
                int input = Input.GetIndex(user.Loans.Count) - 1;
                var title = user.RemoveBookAt(input);
                if (!string.IsNullOrEmpty(title))
                {
                    foreach (LoanBook book in Books)
                    {
                        if (book.Title == title)
                        {
                            book.LoanedCopies--;
                        }
                    }
                }
            }
        }
    }
}
