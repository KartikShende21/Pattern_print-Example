using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_daimond_shape_star_pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Rows=");
            int n = Convert.ToInt32(Console.ReadLine());
            //upper half daimond 
            for(int i=1;i<=n;i++)
            {
                //print space
                for(int space=1;space<=n-i;space++)
                {
                    Console.Write(" ");
                }
                //print star
                for(int star=1;star<=(2*i-1);star++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            //lower half daimond
            for(int i=n-1;i>=1;i--)
            {
                //print space
                for(int space=1;space<=n-i;space++)
                {
                    Console.Write(" ");
                }
                //print star
                for(int star=1;star<=(2*i-1);star++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

        }
    }
}
