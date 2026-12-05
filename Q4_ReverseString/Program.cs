using System;

namespace Q4_ReverseString
{
    internal class Program
    {
        public void Reverse(string s)
        {
            string rev = "";

            for (int i = s.Length - 1; i >= 0; i--)
            {
                rev = rev + s[i];
            }

            Console.WriteLine("Reversed String: " + rev);
        }

        static void Main()
        {
            string str;

            Console.WriteLine("Enter a String:");
            str = Console.ReadLine();

            Program p = new Program();
            p.Reverse(str);

            Console.ReadLine();
        }
    }
}
