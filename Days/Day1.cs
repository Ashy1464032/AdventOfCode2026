

namespace AdventOfCode2026
{
    public static class Day1
    {
        public static void Run() {
            int[] numberArray = GetNumberArrayFromFile("Inputs/Day1Input.txt");
            int[] mostCommonNumbers = MostCommonNumbersFromArray(numberArray, 3);
            int[] leastCommonNumbers = LeastCommonNumbersFromArray(numberArray, 3);
            Console.WriteLine("Most Common Numbers Sum: " + MultiplyNumbersInArray(mostCommonNumbers));
            Console.WriteLine("Least Common Numbers Sum: " + MultiplyNumbersInArray(leastCommonNumbers));
        }


        /// <summary>
        /// Get Each Line from a file and add it to an int List
        /// </summary>
        /// <param name="path">The file path</param>
        /// <returns>An Integer Array of each number entry in the text file by new line</returns>
        static int[] GetNumberArrayFromFile(string path) {
            List<int> numbersFromFile = new List<int>();
            string[] fileLines = File.ReadAllLines(path);

            foreach (string line in fileLines) {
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
            
            return NumberFrequency(numbers).OrderByDescending(kv => kv.Value).Select(kv => kv.Key).Take(amount).ToArray();
        }

        /// <summary>
        /// Get the Frequency of each number in an array
        /// </summary>
        /// <param name="numbers">The array of numbers you want number frequency of</param>
        /// <returns>A Dictionary where the Key is the number and Value is the frequency</returns>
        static Dictionary<int, int> NumberFrequency(int[] numbers)
        {
            Dictionary<int,int> numberFrequency= new Dictionary<int,int>();

            foreach (int number in numbers) {
                if (!numberFrequency.TryAdd(number, 1))
                {
                    numberFrequency[number] += 1;
                }
            }
            
            return numberFrequency;
        }

        /// <summary>
        /// Gets the least common numbers in an array
        /// </summary>
        /// <param name="numbers">The int array to check the common items of</param>
        /// <param name="amount">The amount of common numbers eg 3 is 3 least common numbers</param>
        /// <returns>The int array of the least common numbers of amount length</returns>
        static int[] LeastCommonNumbersFromArray(int[] numbers, int amount)
        {
            return NumberFrequency(numbers).OrderBy(kv => kv.Value).Select(kv => kv.Key).Take(amount).ToArray();
        }

        /// <summary>
        /// Multiplies All elements in an array together
        /// </summary>
        /// <param name="commonNumbers">The array of either the most or least common numbers</param>
        /// <returns>The multiplicative sum of the array</returns>
        static int MultiplyNumbersInArray(int[] commonNumbers) {
            int total = commonNumbers[0];

            for (int i = 1; i < commonNumbers.Length; i++) {
                total *= commonNumbers[i];
            }

            return total;
        }
    }
}
