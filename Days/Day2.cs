
namespace AdventOfCode2026;

public static class Day2
{
    public static void Run()
    {
        string program = GetAllStringDataFromFile("Inputs/Day2Input.txt");
        Console.WriteLine("Part 1: " + GetDistance(RepeatPatternAsString("roygbv", program.Length), program));
        Console.WriteLine("Part 2: " + FindMostOptimalLongestPath(program, RepeatPatternAsString("roygbv", 1)));
        
    }

    /// <summary>
    /// Sort the program string by longest steps between step
    /// </summary>
    /// <param name="program">The long input string</param>
    /// <param name="data">The base repeated string</param>
    /// <returns>The total distance between all the steps</returns>
    static int FindMostOptimalLongestPath(string program, string data)
    {
        // Get only the actual characters and no newline or non-letter ASCII characters
        string programNoNewlines = string.Concat(program.Where(c => data.Contains(c)).ToArray());
        
        // Creates A Dictionary for each character and its count
        Dictionary<char, int> counts = new Dictionary<char, int>();
        foreach (char character in programNoNewlines)
        {
            //add each character to the hashmap and increment it if its already there
            if (!counts.ContainsKey(character)) counts[character] = 0;
            counts[character]++;
        }
        
        int currentPosition = 0;
        //The result as a list since strings are immutable
        List<char> result = new List<char>();
        
        //Total distance travelled
        int totalDistance = 0;
        
        for (int i = 0; i < programNoNewlines.Length; i++)
        {
            //Sets optimal character to the null character and max distance and best target position to -1
            char optimalChar = '\0';
            int maxDistance = -1;
            int bestTargetPos = -1;
            
            // Loop through each key value pair in the counts dictionary that's ordered by the keys index in the data string
            foreach (KeyValuePair<char, int> kvp in counts.OrderBy(x => data.IndexOf(x.Key)))
            {
                // Set the current character to the key and if the value is less than 0 go to the next key value pair
                char currentChar = kvp.Key;
                if (kvp.Value <= 0) continue;
                
                // set the targer position in the pattern to the index of the current character in the data string and get the distance
                // that and the current position 
                int targetPosInPattern = data.IndexOf(currentChar);
                int distance = (targetPosInPattern - currentPosition) % data.Length;
                
                // Wrap around so if the distance is less than or equal to zero it wraps around to the length of data
                if (distance <= 0)
                {
                    distance += data.Length;
                }
                
                // If the distance is greater than the current max distance, update max distance, optimal character and best Target Position
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    optimalChar = currentChar;
                    bestTargetPos = targetPosInPattern;
                }
            }
            // increment total distance by the current max distance and add the optimal character to the result list before removing its count from the dictionary
            // So it no longer is checked and set the current position to the best target position.
            totalDistance += maxDistance;
            result.Add(optimalChar);
            counts[optimalChar]--;
            currentPosition = bestTargetPos;
        }
        // Return the total distance
        return totalDistance;
    }

    static string GetAllStringDataFromFile(string filePath)
    {
        return File.ReadAllText(filePath);
    }


    static string RepeatPatternAsString(string pattern, int times)
    {
        return string.Concat(Enumerable.Repeat(pattern, times));
    }

    /// <summary>
    /// Gets the total sum distance of the distances between each step in a program string over a repeated
    /// pattern
    /// </summary>
    /// <param name="data">The repeated pattern</param>
    /// <param name="program">The instruction program string</param>
    /// <returns>The total sum distance between each step</returns>
    static int GetDistance(string data, string program)
    {
        int progress = 0;
        int distance = 0;

        int lastCheckpoint = 0;
        
        for (int i = 1; i < data.Length; i++)
        {
            if (progress < program.Length)
            {
                if (data[i] == program[progress])
                {
                    progress++;
                    distance += i - lastCheckpoint;
                    lastCheckpoint = i;
                }
            }
            
        }


        return distance;
    }

}