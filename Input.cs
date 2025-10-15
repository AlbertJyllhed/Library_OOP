using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_OOP
{
    public static class Input
    {
        public static string GetString()
        {
            string? input = Console.ReadLine();
            while (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Felaktig inmatning, försök igen.");
                input = Console.ReadLine();
            }
            return input;
        }


        public static int GetInt()
        {
            int input;
            while (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Felaktig inmatning, försök igen.");
            }
            return input;
        }


        public static int GetIndex(int max)
        {
            int input = GetInt();
            while (input < 0 || input > max)
            {
                Console.WriteLine("Inkorrekt index, försök igen.");
                input = GetInt();
            }
            return input;
        }


        public static bool GetBool(string answer)
        {
            string input = GetString();
            if (input == answer)
            {
                return true;
            }
            return false;
        }
    }
}
