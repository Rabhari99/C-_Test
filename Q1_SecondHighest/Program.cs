using System;

namespace Q1_SecondHighest
{
    internal class Program
    {
        public void SecondHighest(int[] a)
        {
            int temp;

            for (int i = 0; i < a.Length; i++)
            {
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[i] < a[j])
                    {
                        temp = a[i];
                        a[i] = a[j];
                        a[j] = temp;
                    }
                }
            }

            for (int i = 1; i < a.Length; i++)
            {
                if (a[i] != a[0])
                {
                    Console.WriteLine("The Second Highest Number is: " + a[i]);
                    return;
                }
            }

            Console.WriteLine("No Second Highest Number");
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
            p.SecondHighest(a);

            Console.ReadLine();
        }
    }
}
