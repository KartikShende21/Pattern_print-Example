using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace print_pyramind_reverse_order_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter row =");
            int n = Convert.ToInt32(Console.ReadLine());

            PrintReversedPyramid(n, n); // start with full width
        }

        // Recursive function to print rows
        static void PrintReversedPyramid(int totalRows, int currentRow)
        {
            if (currentRow == 0)
                return;

            // Print leading spaces
            PrintSpaces(totalRows - currentRow);

            // Print stars (2*currentRow -1 for centered pyramid)
            PrintStars(2 * currentRow - 1);

            Console.WriteLine();

            PrintReversedPyramid(totalRows, currentRow - 1); // next row
        }

        // Recursive function to print spaces
        static void PrintSpaces(int count)
        {
            if (count == 0)
                return;

            Console.Write(" ");
            PrintSpaces(count - 1);
        }

        // Recursive function to print stars
        static void PrintStars(int count)
        {
            if (count == 0)
                return;

            Console.Write("*");
            PrintStars(count - 1);
        }
    }
}
