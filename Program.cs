using static System.Reflection.Metadata.BlobBuilder;

namespace Library_OOP
{
    internal class Program
    {
        static List<User> Users = [];
        static int userIndex = -1;

        static Library Library = new Library();


        static void Main(string[] args)
        {
            Setup(Data.Load());
            LogIn();

            while (userIndex > -1)
            {
                Console.Clear();
                DisplayMenu();
                int input = Input.GetInt();
                Console.Clear();
                ChooseOption(input);

                Console.WriteLine("Tryck enter för att återgå till menyn.");
                Console.ReadKey();
                Data.Save(Users, Library);
            }
        }


        static void DisplayMenu()
        {
            Console.WriteLine("1. Visa böcker");
            Console.WriteLine("2. Sök efter bok");
            Console.WriteLine("3. Låna bok");
            Console.WriteLine("4. Lämna tillbaka bok");
            Console.WriteLine("5. Mina lån");

            if (Users[userIndex].Admin)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("6. Lägg till bok");
                Console.WriteLine("7. Lägg till användare");
                Console.WriteLine("8. Ta bort användare");
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("9. Logga ut");
            Console.WriteLine("0. Avsluta");
            Console.ForegroundColor = ConsoleColor.White;
        }


        static void ChooseOption(int input)
        {
            switch (input)
            {
                case 1:
                    Library.ShowBooks();
                    break;
                case 2:
                    Library.SearchForBook();
                    break;
                case 3:
                    Library.BorrowBook(Users[userIndex]);
                    break;
                case 4:
                    Library.ReturnBook(Users[userIndex]);
                    break;
                case 5:
                    Users[userIndex].CheckBorrowedBooks();
                    break;
                case 6:
                    AddBook();
                    break;
                case 7:
                    AddUser();
                    break;
                case 8:
                    RemoveUser();
                    break;
                case 9:
                    LogIn();
                    break;
                case 0:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Felaktig inmatning.");
                    break;
            }
        }


        static void LogIn()
        {
            int tries = 0;
            while (tries < 3)
            {
                Console.Clear();
                Console.WriteLine("Välkommen till bibliotekets lånesystem!");
                Console.WriteLine("Skriv in ditt användarnamn:");
                string username = Input.GetString();
                Console.WriteLine("Skriv in din PIN-kod:");
                int pin = Input.GetInt();

                for (int i = 0; Users.Count > i; i++)
                {
                    if (Users[i].Name == username && Users[i].Pin == pin)
                    {
                        userIndex = i;
                    }
                    else
                    {
                        tries++;
                    }
                }
            }
            userIndex = -1;
        }


        static void AddBook()
        {
            if (Users[userIndex].Admin)
            {
                Library.AddBook();
            }
            else
            {
                Console.WriteLine("Du har inte tillgång till den här funktionen");
            }
        }


        static void AddUser()
        {
            if (Users[userIndex].Admin)
            {
                Console.WriteLine("Skriv ett nytt användarnamn.");
                string username = Input.GetString();
                Console.WriteLine("Skriv en ny PIN kod.");
                int pin = Input.GetInt();
                Console.WriteLine("Ge användaren adminrättigheter? y/n");
                bool admin = Input.GetBool("y");

                var user = new User(username, pin, admin);
                Users.Add(user);

                Console.WriteLine($"Ny användare skapad.");
            }
            else
            {
                Console.WriteLine("Du har inte tillgång till den här funktionen");
            }
        }


        static void RemoveUser()
        {
            if (Users[userIndex].Admin)
            {
                Console.WriteLine("Vilken användare vill du ta bort?");
                for (int i = 0; i < Users.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Users[i].Name}");
                }
                int input = Input.GetInt() - 1;
                Console.WriteLine($"Tar bort {Users[input].Name} från användarlistan.");

                Users.RemoveAt(input);

                if (input == userIndex)
                {
                    LogIn();
                }
            }
            else
            {
                Console.WriteLine("Du har inte tillgång till den här funktionen");
            }
        }


        static void Setup(DataContainer data)
        {
            foreach (User user in data.Users)
            {
                Users.Add(user);
            }

            foreach (Book book in data.Books)
            {
                Library.Books.Add(book);
            }

            foreach (Book book in data.LoanedBooks)
            {
                Library.LoanedBooks.Add(book);
            }
        }
    }
}
