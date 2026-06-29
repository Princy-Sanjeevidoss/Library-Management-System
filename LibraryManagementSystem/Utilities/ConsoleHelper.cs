using System;

namespace LibraryManagementSystem.Utilities
{
    public static class ConsoleHelper
    {
        public static void Clear()
        {
            try
            {
                Console.Clear();
            }
            catch (System.IO.IOException)
            {
                // Safely ignore exception if console handles are redirected or not present
                Console.WriteLine("\n----------------------------------------\n");
            }
        }

        public static void ReadKey()
        {
            try
            {
                Console.ReadKey();
            }
            catch (System.InvalidOperationException)
            {
                // Fallback for redirected console where ReadKey is not supported
                Console.ReadLine();
            }
        }
    }
}
