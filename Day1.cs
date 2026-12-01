using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026
{
    public class Day1
    {
        public static void run() {
            int[] numberArray = getNumberArrayFromFile("Day1Input.txt");
            int[] MostCommonNumbers = MostCommonNumbersFromArray(numberArray, 3);
            int[] LeastCommonNumbers = LeastCommonNumbersFromArray(numberArray, 3);
            Console.WriteLine(MultiplyNumbersInArray(MostCommonNumbers));
            Console.WriteLine(MultiplyNumbersInArray(LeastCommonNumbers));
        }


        /// <summary>
        /// Get Each Line from a file and add it to a int List
        /// </summary>
        /// <param name="path">The file path</param>
        /// <returns>An Integer Array of each number entry in the text file by new line</returns>
        static int[] getNumberArrayFromFile(string path) {
            List<int> numbersFromFile = new List<int>();
            string[] FileLines = File.ReadAllLines(path);

            foreach (string line in FileLines) {
                int number = int.Parse(line);
                numbersFromFile.Add(number);
            }

            return numbersFromFile.ToArray();
        }


        /// <summary>
        /// Gets the most common numbers in an array
        /// </summary>
        /// <param name="numbers">The int array to check the common items of</param>
        /// <param name="amount">The amount of common numbers eg 3 is 3 most common numbers</param>
        /// <returns>The int array of the most common numbers of amount length</returns>
        static int[] MostCommonNumbersFromArray(int[] numbers, int amount) {
            int[] mostCommonNumbers = new int[amount];
            Dictionary<int,int> numberCounts= new Dictionary<int,int>();

            foreach (int number in numbers) {
                if (numberCounts.ContainsKey(number)) {
                    numberCounts[number] += 1;
                }
                else
                {
                    numberCounts.Add(number, 1);
                }
            }

            mostCommonNumbers = numberCounts.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).Take(amount).ToArray();

            return mostCommonNumbers;
        }

        /// <summary>
        /// Gets the least common numbers in an array
        /// </summary>
        /// <param name="numbers">The int array to check the common items of</param>
        /// <param name="amount">The amount of common numbers eg 3 is 3 least common numbers</param>
        /// <returns>The int array of the least common numbers of amount length</returns>
        static int[] LeastCommonNumbersFromArray(int[] numbers, int amount)
        {
            int[] mostCommonNumbers = new int[3];
            Dictionary<int, int> numberCounts = new Dictionary<int, int>();

            foreach (int number in numbers)
            {
                if (numberCounts.ContainsKey(number))
                {
                    numberCounts[number] += 1;
                }
                else
                {
                    numberCounts.Add(number, 1);
                }
            }

            mostCommonNumbers = numberCounts.OrderBy(kv => kv.Value).Select(kv => kv.Key).Take(amount).ToArray();

            return mostCommonNumbers;
        }

        /// <summary>
        /// Multiplies All elements in an array together
        /// </summary>
        /// <param name="commonNumbers">The array of either the most or least common numbers</param>
        /// <returns>The multiplicitive sum of the array</returns>
        static int MultiplyNumbersInArray(int[] commonNumbers) {
            int total = commonNumbers[0];

            for (int i = 1; i < commonNumbers.Length; i++) {
                total = total * commonNumbers[i];
            }

            return total;
        }
    }
}
