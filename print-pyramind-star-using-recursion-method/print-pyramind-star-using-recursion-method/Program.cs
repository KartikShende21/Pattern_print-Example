using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace print_pyramind_star_using_recursion_method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter rows =");
            int n = Convert.ToInt32(Console.ReadLine());

            PrintPyramid(n, 1); // start with row 1
        }

        // Recursive function to print rows
        static void PrintPyramid(int totalRows, int currentRow)
        {
            if (currentRow > totalRows)
                return;

            // Print leading spaces for current row
            PrintSpaces(totalRows - currentRow);

            // Print stars for current row
            PrintStars(2 * currentRow - 1);

            Console.WriteLine(); // move to next line

            PrintPyramid(totalRows, currentRow + 1); // next row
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
