// Task6
using System;

namespace ConsoleApp2
{
    internal class ExceptionTasks
    {
        public static void NumberConversion()
        {
            try
            {
                Console.Write("Enter a number:");
                String input = Console.ReadLine();

                int number = Convert.ToInt32(input);
                Console.WriteLine($"You entered: {number}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }
        }

        public static void PasswordCheck()
        {
            try

            {
                Console.Write("Enter your password:");
                String Password = Console.ReadLine();

                if (Password.Length < 6)
                {
                    throw new Exception("Pasword must be at least 6 characters.");
                }
                Console.WriteLine("Password satisfied the requirement");



            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                
            }
        }
    }
}