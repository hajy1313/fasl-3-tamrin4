using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tamrin_4_fasl_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Number:");
            int n = Convert.ToInt32(Console.ReadLine());
            int m = 2 * n;
            if (n <= 55 && n >= 2)
            {
                for (int j = 1; j <= m; j++)
                {
                    for (int i = 1; i <= m; i++)
                    {
                        if (i == j || i + j == m + 1 || j <= n && i == 1 || i <= n && j == n
                            || i >= m / 2 + 1 && j == 1 || i == m / 2 + 1 && j <= n ||
                            j == m / 2 + 1 && i > n || i == m && j >= m / 2 + 1
                            || i == n && j >= m / 2 + 1 || j == m && i <= n)
                        { Console.Write("*"); }
                        else
                        { Console.Write(" "); }
                        Console.Write("  ");
                    }
                    Console.WriteLine();
                    Console.WriteLine();
                }
            }
            else
            { Console.WriteLine("Error"); }
            
        }
    }
}