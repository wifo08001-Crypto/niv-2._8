using System;
namespace nivå2._8
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur lång ska sidlängden på triangeln vara?");
            int längd = int.Parse(Console.ReadLine());
            for (int i = 1; i <= längd; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}