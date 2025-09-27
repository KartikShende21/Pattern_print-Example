using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_Reverse_star_traingle_pattren_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter rows:");
            int n = Convert.ToInt32(Console.ReadLine());

            PrintRows(n);
        }

        // Recursive function to print rows
        static void PrintRows(int currentRow)
        {
            if (currentRow == 0)
                return;

            PrintStars(currentRow, 1); // print stars in current row
            Console.WriteLine();

            PrintRows(currentRow - 1); // move to next row (smaller)
        }

        // Recursive function to print stars in a row
        static void PrintStars(int starsInRow, int currentStar)
        {
            if (currentStar > starsInRow)
                return;

            Console.Write("*");
            PrintStars(starsInRow, currentStar + 1);
        }
    }
}
