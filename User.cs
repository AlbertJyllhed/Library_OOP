using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_OOP
{
    public class User
    {
        public string Name { get; set; }
        public int Pin { get; set; }
        public bool Admin { get; set; }
        public List<Book> Loans { get; set; } = [];

        public User(string name, int pin, bool admin)
        {
            Name = name;
            Pin = pin;
            Admin = admin;
        }


        public void BorrowBook(string bookTitle)
        {
            if (!HasBook(bookTitle))
            {
                var newBook = new Book(bookTitle, 1);
                Loans.Add(newBook);
            }
            else
            {
                for (int i = 0; i < Loans.Count; ++i)
                {
                    if (Loans[i].Title == bookTitle)
                    {
                        Loans[i].Copies++;
                    }
                }
            }
        }


        public bool DisplayLoans()
        {
            if (Loans.Count > 0)
            {
                Console.WriteLine($"{Name}s lån:");
                for (int i = 0; i < Loans.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Loans[i].Title}, {Loans[i].Copies} exemplar.");
                }
                return true;
            }
            else
            {
                Console.WriteLine("Du har inga lånade böcker.");
                return false;
            }
        }


        public string RemoveBookAt(int index)
        {
            string title = "";

            if (Loans[index] != null)
            {
                title = Loans[index].Title;

                Console.WriteLine($"{Name} " +
                    $"lämnar tillbaka en kopia av {title}");

                Loans[index].Copies--;

                if (Loans[index].Copies == 0)
                {
                    Loans.RemoveAt(index);
                }
            }
            else
            {
                Console.WriteLine($"Hittar ingen bok på plats {index + 1} i lånelistan.");
            }
            return title;
        }


        public bool HasBook(string title)
        {
            for (int i = 0; i < Loans.Count; i++)
            {
                if (Loans[i].Title == title)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
