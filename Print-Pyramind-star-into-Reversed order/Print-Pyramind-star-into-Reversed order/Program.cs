using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_Pyramind_star_into_Reversed_order
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter row=");
            int n=Convert.ToInt32(Console.ReadLine());  

            for(int i=n;i>=1;i--)
            {
                for(int space=0;space<n-i;space++)
                {
                    Console.Write(" ");
                }
                for(int j=1;j<=(2*i-1);j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
