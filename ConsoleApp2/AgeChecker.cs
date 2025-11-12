// Task3

using System;
namespace ConsoleApp2
{
    internal class AgeChecker
    {
        public static void CheckAge()
        {
            Console.Write("Enter your age:");
            int age = Convert.ToInt32(Console.ReadLine());
            if (age < 13)
            {
                Console.WriteLine("Child");

            }
            else if (age >= 13 && age <= 19)
            {
                Console.WriteLine("Teenager");
            }
            else
            {
                Console.WriteLine("Adult");
            }
        }
    }
}
