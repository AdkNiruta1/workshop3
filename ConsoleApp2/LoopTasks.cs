// Task5

using System;
namespace ConsoleApp2
{
    internal class LoopTasks
    {
        public static void SumFromOneToN()
        {
            Console.Write("Enter a number (N): ");
            int N = Convert.ToInt32(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;

            }
            Console.WriteLine($"The sum from 1 to {N} is: {sum}");
        }

        // While loop

        public static void WhileLoopExample()
        {
            int i = 1;

            while (i <= 20)
            {
                if (i == 15)
                {
                    Console.WriteLine("Reached 15 - stopping loop!");
                    break;

                }

                if (i % 4 == 0)
                {
                    i++;
                    continue;
                }
                Console.WriteLine(i);
                i++;
            }

        }

        // foreach loop

        public static void SumOfArrayElements()
        {
            int[] numbers = { 5, 10, 15, 20, 25 };
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
                Console.WriteLine($"Sum of array elements: {sum}");
            }
        }
    }
}