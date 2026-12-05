using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q7_WordCount
{
    internal class Program
    {
        public void CountWords(string s)
        {
            int count = 0;

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != ' ' && (i == 0 || s[i - 1] == ' '))
                {
                    count++;
                }
            }

            Console.WriteLine("Number of Words: " + count);
        }

        static void Main()
        {
            string str;

            Console.WriteLine("Enter a Sentence:");
            str = Console.ReadLine();

            Program p = new Program();
            p.CountWords(str);

            Console.ReadLine();
        }
    }
}
