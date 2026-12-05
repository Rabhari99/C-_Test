using System;

namespace Q3_ElementFrequency
{
    internal class Program
    {
        public void Frequency(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                int count = 0;
                bool found = false;

                for (int j = 0; j < i; j++)
                {
                    if (a[i] == a[j])
                    {
                        found = true;
                    }
                }

                if (found == false)
                {
                    for (int j = 0; j < a.Length; j++)
                    {
                        if (a[i] == a[j])
                        {
                            count++;
                        }
                    }

                    Console.WriteLine(a[i] + " occurs " + count + " times");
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
            p.Frequency(a);

            Console.ReadLine();
        }
    }
}
