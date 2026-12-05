using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q9_DuplicateCharacters
{
    internal class Program
    {
        public void Duplicate(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                int count = 0;
                bool found = false;

                for (int j = 0; j < i; j++)
                {
                    if (s[i] == s[j])
                    {
                        found = true;
                    }
                }

                if (found == false)
                {
                    for (int j = 0; j < s.Length; j++)
                    {
                        if (s[i] == s[j])
                        {
                            count++;
                        }
                    }

                    if (count > 1)
                    {
                        Console.WriteLine("Duplicate Character: " + s[i]);
                    }
                }
            }
        }

        static void Main()
        {
            string str;

            Console.WriteLine("Enter a String:");
            str = Console.ReadLine();

            Program p = new Program();
            p.Duplicate(str);

            Console.ReadLine();
        }
    }
}

