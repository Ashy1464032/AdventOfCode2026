using System.Reflection.PortableExecutable;

namespace AdventOfCode2026;

public static class Day2
{
    public static void Run()
    {
        string program = GetAllStringDataFromFile("Inputs/Day2Input.txt");
        Console.WriteLine(SortingStringByPattern(program, RepeatPatternAsString("roygbv", 1)));
        Console.WriteLine(GetDistance(RepeatPatternAsString("roygbv", program.Length), program));
    }


    static long SortingStringByPattern(string program, string data)
    {
        string programNoNewlines = string.Concat(program.Where(c => data.Contains(c)).ToArray());
        
        Dictionary<char, int> counts = new Dictionary<char, int>();
        foreach (char character in programNoNewlines)
        {
            if (!counts.ContainsKey(character)) counts[character] = 0;
            counts[character]++;
        }
        
        int currentPosition = 0; 
        List<char> result = new List<char>();

        long totalDistance = 0;
        
        for (int i = 0; i < programNoNewlines.Length; i++)
        {
            char optimalChar = '\0';
            int maxDistance = -1;
            int bestTargetPos = -1;
            foreach (KeyValuePair<char, int> kvp in counts.OrderBy(x => data.IndexOf(x.Key)))
            {
                char currentChar = kvp.Key;
                if (kvp.Value <= 0) continue;
                
                int targetPosInPattern = data.IndexOf(currentChar);
                int distance = (targetPosInPattern - currentPosition) % data.Length;

                if (distance <= 0)
                {
                    distance += data.Length;
                }

                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    optimalChar = currentChar;
                    bestTargetPos = targetPosInPattern;
                }
            }
            totalDistance += maxDistance;
            result.Add(optimalChar);
            counts[optimalChar]--;
            currentPosition = bestTargetPos;
        }
        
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