using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_star_traingle_pattern_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Row =");
            int n = Convert.ToInt32(Console.ReadLine());

            PrintTriangle(n, 1);
        }

        // Function to print rows recursively
        static void PrintTriangle(int totalRows, int currentRow)
        {
            if (currentRow > totalRows)
                return;

            PrintStars(currentRow, 1); // print stars in current row
            Console.WriteLine();
            PrintTriangle(totalRows, currentRow + 1); // move to next row
        }

        // Function to print stars in a row recursively
        static void PrintStars(int starsInRow, int currentStar)
        {
            if (currentStar > starsInRow)
                return;

            Console.Write("*");
            PrintStars(starsInRow, currentStar + 1);
        }
    }

}
