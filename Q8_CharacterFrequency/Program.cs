using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q8_CharacterFrequency
{
    internal class Program
    {
        public void Frequency(string s)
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

                    Console.WriteLine(s[i] + " occurs " + count + " times");
                }
            }
        }

        static void Main()
        {
            string str;

            Console.WriteLine("Enter a String:");
            str = Console.ReadLine();

            Program p = new Program();
            p.Frequency(str);

            Console.ReadLine();
        }
    }
}
