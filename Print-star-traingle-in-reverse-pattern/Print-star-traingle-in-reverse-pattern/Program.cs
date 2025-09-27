using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_star_traingle_in_reverse_pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter rows");
            int n = Convert.ToInt32(Console.ReadLine());

            for(int i=n;i>=1;i--)
            {
                for(int j=1;j<=i;j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
