// Task 2

using System;

namespace ConsoleApp2
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            String username = null;
            String message = (username == null) ? "Username is not available" : username;
            Console.WriteLine("Ternary Operator Result:" + message);

            Console.WriteLine("Null-Coalescing Operator Result: " + (username ?? "username is not available"));

            username ??= "DefaultUser";
            Console.WriteLine("After Null-Coalescing Assignment, Username:" + username);

        }
    }
}