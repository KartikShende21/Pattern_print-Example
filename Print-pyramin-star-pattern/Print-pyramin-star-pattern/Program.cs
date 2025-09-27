using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_pyramin_star_pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter row=");
            int n=Convert.ToInt32(Console.ReadLine());
            for(int i=1;i<=n;i++)
            {
                for(int space=1;space<=n-i;space++)
                {
                    Console.Write(" ");
                }
                for(int star=1;star<=(2*i-1);star++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
