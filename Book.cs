namespace Library_OOP
{
    public class Book
    {
        public string Title { get; set; } = "Untitled";
        public int Copies { get; set; } = 0;

        public Book(string title, int copies)
        {
            Title = title;
            Copies = copies;
        }
    }


    public class LoanBook : Book
    {
        public int LoanedCopies { get; set; } = 0;

        public LoanBook(string title, int copies) : base(title, copies)
        {

        }
    }
}
