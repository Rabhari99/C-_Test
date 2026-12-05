using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q10_UsernameValidation
{
    internal class Program
    {
        public void Validate(string[] users, string username)
        {
            bool found = false;

            for (int i = 0; i < users.Length; i++)
            {
                if (users[i] == username)
                {
                    found = true;
                    break;
                }
            }

            if (found == true)
            {
                Console.WriteLine("Username Already Exists");
            }
            else
            {
                Console.WriteLine("Username Does Not Exist");
            }
        }

        static void Main()
        {
            int n;
            string username;

            Console.WriteLine("Enter Number of Registered Users:");
            n = Convert.ToInt32(Console.ReadLine());

            string[] users = new string[n];

            Console.WriteLine("Enter Registered Usernames:");

            for (int i = 0; i < users.Length; i++)
            {
                users[i] = Console.ReadLine();
            }

            Console.WriteLine("Enter Username to Validate:");
            username = Console.ReadLine();

            Program p = new Program();
            p.Validate(users, username);

            Console.ReadLine();
        }
    }
}
    
