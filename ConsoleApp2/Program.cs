using System;


namespace ConsoleApp2

{
    class Program
    {
        static void Main(String[] args)
        {
            Operators op = new Operators();
            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(10);
            op.OddEvenFinder(7);

            

            // calling nulloperations
            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();


            // If Else and Switch
            AgeChecker.CheckAge();
            Console.WriteLine();

            // If Else and Switch task2

            DaySwitcher.PrintDay();
            // Console.WriteLine("\npress any key to exit...");
            // Console.ReadKey();

            // for loop 
            LoopTasks.SumFromOneToN();
            Console.WriteLine();

            // while loop
            LoopTasks.WhileLoopExample();
            Console.WriteLine();

            // foreach loop
            LoopTasks.SumOfArrayElements();

            // Console.WriteLine("\npress any key to exit...");
            // Console.ReadKey();


            // Task 6 try and catch finally
            ExceptionTasks.NumberConversion();
            Console.WriteLine();

            ExceptionTasks.PasswordCheck();
            Console.WriteLine("\npress any key to exit...");
            Console.ReadKey();



            Console.ReadLine();



        }
    }
}