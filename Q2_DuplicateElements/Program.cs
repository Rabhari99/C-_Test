using System;

namespace Q2_DuplicateElements
{
    internal class Program
    {
        public void Duplicate(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                int count = 0;

                for (int j = 0; j < a.Length; j++)
                {
                    if (a[i] == a[j])
                    {
                        count++;
                    }
                }

                bool found = false;

                for (int j = 0; j < i; j++)
                {
                    if (a[i] == a[j])
                    {
                        found = true;
                    }
                }

                if (count > 1 && found == false)
                {
                    Console.WriteLine("Duplicate Element: " + a[i]);
                }
            }
        }

        static void Main()
        {
            int n;

            Console.WriteLine("Enter Array Length:");
            n = Convert.ToInt32(Console.ReadLine());

            int[] a = new int[n];

            Console.WriteLine("Enter Array Elements:");

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = Convert.ToInt32(Console.ReadLine());
            }

            Program p = new Program();
            p.Duplicate(a);

            Console.ReadLine();
        }
    }
}
