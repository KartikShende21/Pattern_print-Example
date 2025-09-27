using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_integer_pattern_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter row =");
            int n = Convert.ToInt32(Console.ReadLine());

            PrintRows(1, n);
        }

        // Recursive function to handle rows
        static void PrintRows(int currentRow, int totalRows)
        {
            if (currentRow > totalRows)
                return;

            PrintNumbers(currentRow, 1); // print numbers in the current row
            Console.WriteLine();

            PrintRows(currentRow + 1, totalRows); // move to next row
        }

        // Recursive function to print numbers in a row
        static void PrintNumbers(int maxNumber, int currentNumber)
        {
            if (currentNumber > maxNumber)
                return;

            Console.Write(currentNumber + " ");
            PrintNumbers(maxNumber, currentNumber + 1);
        }
    }
    
}
