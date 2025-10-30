using System;
using Statics_String_Builder_Extensions_Task;

namespace Statics_String_Builder_Extensions_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Bir eded daxil edin: ");
            int num = int.Parse(Console.ReadLine());

            Console.WriteLine($"Tekdir: {num.IsOdd()}");
            Console.WriteLine($"Cutdur: {num.IsEven()}");

            Console.Write("\nBir metn daxil edin: ");
            string text = Console.ReadLine();

            Console.WriteLine($"Reqem: {text.HasDigit()}");
            Console.WriteLine($"Capitalize: {text.Capitalize()}");

            Console.Write("\nSifreni daxil edin: ");
            string password = Console.ReadLine();
            Console.WriteLine($"CheckPassword: {password.CheckPassword()}");

            Console.WriteLine($"\nCustomSubstring(2): {text.CustomSubstring(2,1)}");
            Console.WriteLine($"CustomSubstring(1,3): {text.CustomSubstring(1, 3)}");

            Console.WriteLine($"CustomContains('l'): {text.CustomContains('l')}");
            Console.WriteLine($"CustomContains(\"abc\"): {text.CustomContains("lam")}");

        }
    }
}
