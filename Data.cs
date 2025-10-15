using Newtonsoft.Json;

namespace Library_OOP
{
    public static class Data
    {
        static string Path = "..\\..\\..\\Data.json";


        public static void Save(List<User> users, Library library)
        {
            try
            {
                var data = new DataContainer();
                for (int i = 0; i < users.Count; i++)
                {
                    data.Users.Add(users[i]);
                }

                for (int i = 0; i < library.Books.Count; i++)
                {
                    data.Books.Add(library.Books[i]);
                }

                for (int i = 0; i < library.LoanedBooks.Count; i++)
                {
                    data.LoanedBooks.Add(library.LoanedBooks[i]);
                }

                string output = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(Path, output);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public static DataContainer Load()
        {
            try
            {
                DataContainer? data = new DataContainer();
                string json = File.ReadAllText(Path);
                data = JsonConvert.DeserializeObject<DataContainer>(json);
                return data;
            }
            catch
            {
                return CreateSaveData();
            }
        }


        static DataContainer CreateSaveData()
        {
            string[] usernames = ["Anna", "Bob", "Cecilia", "David", "Eva"];
            int[] pins = [1234, 2345, 3456, 4567, 5678];
            bool[] admin = [true, false, true, false, false];
            string[] titles = ["Pride and Prejudice", "The Great Gatsby", "Moby-Dick", "Les Miserables", "Frankenstein"];

            var data = new DataContainer();
            for (int i = 0; i < usernames.Length; i++)
            {
                data.Users.Add(new User(usernames[i], pins[i], admin[i]));
                data.Books.Add(new Book(titles[i]));
            }
            string output = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(Path, output);
            return data;
        }
    }


    public class DataContainer
    {
        public List<User> Users { get; set; } = [];
        public List<Book> Books { get; set; } = [];
        public List<Book> LoanedBooks { get; set; } = [];
    }
}
