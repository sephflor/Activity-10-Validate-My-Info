using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Validate_my_info
{
    internal class Program
    {
        static void Main(string[] args)
        {   // Ask user to input the name
            Console.Write("Enter your name(required): ");
            string name = Console.ReadLine();

            // Ask user to input age
            Console.Write("Enter your age: ");
            string age_input = Console.ReadLine();

            // Ask user to input email
            Console.Write("Enter your email(must have '@'): ");
            string email = Console.ReadLine();

            // Validate if the user enters valid name, age and email
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Name required");
            }
            else if (!int.TryParse(age_input, out int age) || age >= 1 && age <= 120)
            {
                Console.WriteLine("Invalid Age");
            }
            else if (!email.Contains('@'))
            {
                Console.WriteLine("Invalid email");
            }
            else
            {
                Console.WriteLine("All fields are Valid");
            }
        }

    }
}
