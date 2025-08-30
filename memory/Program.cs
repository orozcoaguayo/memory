using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace memory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Example 1: Using List<T> (it expands dynamically)
            List<int> numbers = new List<int>();

            Console.WriteLine("Example with dynamic memory in C# (List<T>):");
            Console.WriteLine("Enter integers (0 to stop):");

            int value;
            do
            {
                Console.Write("Number: ");
                value = int.Parse(Console.ReadLine());

                if (value != 0)
                    numbers.Add(value); // Memory is allocated dynamically
            } while (value != 0);

            Console.WriteLine("\nNumbers stored dynamically:");
            foreach (int n in numbers)
                Console.WriteLine(n);

            // Example 2: Dynamically resized array with Array.Resize
            Console.WriteLine("\nExample with Array.Resize:");
            int[] array = new int[0]; // array starts empty
            int counter = 0;

            Console.WriteLine("Enter other integers (0 to stop):");
            do
            {
                Console.Write("Number: ");
                value = int.Parse(Console.ReadLine());

                if (value != 0)
                {
                    counter++;
                    Array.Resize(ref array, counter); // dynamically resizes
                    array[counter - 1] = value;
                }
            } while (value != 0);

            Console.WriteLine("\nNumbers stored in dynamic array:");
            foreach (int n in array)
                Console.WriteLine(n);
        }
    }
}
