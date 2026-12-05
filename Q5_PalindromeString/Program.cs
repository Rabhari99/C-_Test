using System;

namespace Q5_PalindromeString
{
    internal class Program
    {
        public void Palindrome(string s)
        {
            string rev = "";

            for (int i = s.Length - 1; i >= 0; i--)
            {
                rev = rev + s[i];
            }

            if (s == rev)
            {
                Console.WriteLine("Palindrome String");
            }
            else
            {
                Console.WriteLine("Not a Palindrome String");
            }
        }

        static void Main()
        {
            string str;

            Console.WriteLine("Enter a String:");
            str = Console.ReadLine();

            Program p = new Program();
            p.Palindrome(str);

            Console.ReadLine();
        }
    }
}
