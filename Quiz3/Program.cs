using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz3
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Stack<char> stack = new Stack<char>();
            Console.WriteLine("Enter a word:");
            string enterWord = Console.ReadLine();

            foreach (char c in enterWord)
            {
            stack.Push(c);
            }
            string reversedWord = "";
            while (stack.Count > 0)
            {
                reversedWord += stack.Pop();
            }

            // Check iif palindrome or nut
            if (string.Equals(enterWord, reversedWord, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The word is a palindrome.");
            }
            else
            {
                Console.WriteLine("The word is not a palindrome.");
            }
        }
    }
}
