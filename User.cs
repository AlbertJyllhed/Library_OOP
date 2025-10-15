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


        public void CheckBorrowedBooks()
        {
            if (Loans.Count != 0)
            {
                Console.WriteLine($"{Name}s lån:");
                for (int i = 0; i < Loans.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Loans[i].Title}, åter {Loans[i].ReturnDate}");
                }
            }
            else
            {
                Console.WriteLine("Du har inga lånade böcker.");
            }
        }
    }
}
