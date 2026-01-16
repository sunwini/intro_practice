using System;
using System.Net.NetworkInformation;

namespace intro_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task 1");
            Console.WriteLine("It's easy to win forgiveness for being wrong, \r\nbeing right is what gets you into real trouble. \r\nBjarne Stroustrup");

            Console.WriteLine();
            Console.WriteLine("Task 2");

            int[] numbers = new int[5];

            Console.WriteLine("Enter 5 numbers :");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Number {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int product = 1;
            int max = numbers[0];
            int min = numbers[0];

            foreach (int num in numbers)
            {
                sum += num;
                product *= num;

                if (num > max)
                    max = num;

                if (num < min)
                    min = num;
            }

            Console.WriteLine("\n --- Results ---");
            Console.WriteLine($"Sum :: {sum}");
            Console.WriteLine($"Product :: {product}");
            Console.WriteLine($"Max :: {max}");
            Console.WriteLine($"Min :: {min}");
        }
    }
}
