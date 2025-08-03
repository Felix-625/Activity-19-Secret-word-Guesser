using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string secretWord = "open";
            string input;

            do
            {
                Console.Write("Guess the secret word: ");
                input = Console.ReadLine();

                if (!string.Equals(input, secretWord, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Try again");
                }

            } while (!string.Equals(input, secretWord, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine("Correct!");
        }
    }
}
