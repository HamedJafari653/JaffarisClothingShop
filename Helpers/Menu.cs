using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JaffarisKlädsButik.Helpers
{
    using System;

    namespace JaffarisKlädsButik.Helpers
    {
        public static class Menu
        {
            public static string GetInput(string prompt)
            {
                Console.Write($"{prompt}: ");
                return Console.ReadLine() ?? "";
            }

            public static void Wait()
            {
                Console.WriteLine("\nTryck på enter för att fortsätta...");
                Console.ReadLine();
            }
        }
    }
}
