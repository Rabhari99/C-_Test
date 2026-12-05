using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q6_VowelConsonants
{
    internal class Program
    {
        public void Count(string s)
        {
            int vowels = 0, consonants = 0;

            s = s.ToLower();

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == 'a' || s[i] == 'e' ||
                    s[i] == 'i' || s[i] == 'o' ||
                    s[i] == 'u')
                {
                    vowels++;
                }
                else if (s[i] >= 'a' && s[i] <= 'z')
                {
                    consonants++;
                }
            }

            Console.WriteLine("Number of Vowels: " + vowels);
            Console.WriteLine("Number of Consonants: " + consonants);
        }

        static void Main()
        {
            string str;

            Console.WriteLine("Enter a String:");
            str = Console.ReadLine();

            Program p = new Program();
            p.Count(str);

            Console.ReadLine();
        }
    }
}
