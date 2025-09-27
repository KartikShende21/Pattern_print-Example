using System;

namespace Print_Diamond_pattern_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Rows =");
            int n = Convert.ToInt32(Console.ReadLine());

            // Print upper half
            PrintDiamondUpper(n, 1);

            // Print lower half
            PrintDiamondLower(n, n - 1);
        }

        // Recursive function for upper half of diamond
        static void PrintDiamondUpper(int totalRows, int currentRow)
        {
            if (currentRow > totalRows)
                return;

            PrintSpaces(totalRows - currentRow);
            PrintStars(2 * currentRow - 1);
            Console.WriteLine();

            PrintDiamondUpper(totalRows, currentRow + 1);
        }

        // Recursive function for lower half of diamond
        static void PrintDiamondLower(int totalRows, int currentRow)
        {
            if (currentRow == 0)
                return;

            PrintSpaces(totalRows - currentRow); // fix: spaces = totalRows - currentRow
            PrintStars(2 * currentRow - 1);
            Console.WriteLine();

            PrintDiamondLower(totalRows, currentRow - 1);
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
