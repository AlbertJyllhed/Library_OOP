using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_OOP
{
    public class Book
    {
        public string Title { get; set; } = "Untitled";
        public DateTime ReturnDate { get; set; } = DateTime.Now;

        public Book(string title)
        {
            Title = title;
        }


        public void SetReturnDate(DateTime returnDate)
        {
            ReturnDate = returnDate;
        }
    }
}
