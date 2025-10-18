using System.Diagnostics;

namespace Example_Longest_Substring_Without_Repeating_Characters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "bbbbb";

            Stopwatch sw1 = Stopwatch.StartNew();
            var test = LengthOfLongestSubstringLader(text);
            sw1.Stop();
            Console.WriteLine($"Elapsed: {sw1.Elapsed}\n" +
                $"Answer: {test}");
        }

        public static int LengthOfLongestSubstringBouble(string s)
        {
            int longest = 0;
            for (int i = 0; i < s.Length; i++)
            {
                List<char> tempCharacters = new List<char>();
                if (longest >= s.Length - i)
                    break;
                for (int j = i; j < s.Length; j++)
                {
                    char ch = s[j];
                    if (tempCharacters.Contains(ch))
                        break;

                    tempCharacters.Add(ch);
                    if (longest < tempCharacters.Count())
                        longest = tempCharacters.Count();
                }
                
            }
            return longest;
        }
        public static int LengthOfLongestSubstringLader(string s)
        {
            if (s.Length <= 1)
                return s.Length;
            int longest = 1;

            bool CheckChar(int left, int right)
            {
                for (int i = left; i < right; i++)
                    if (s[right] == s[i])
                        return true;
                return false;
            }

            int leftIndex = 0;
            for (int rightIndex = 1; rightIndex < s.Length; rightIndex++)
            {
                if (!CheckChar(leftIndex,rightIndex))
                    if (longest < rightIndex - leftIndex + 1)
                        longest = rightIndex - leftIndex + 1;
                else
                    for (int i = leftIndex; i < rightIndex; i++)
                        if (s[i] == s[rightIndex])
                            leftIndex = ++i;

            }

            return longest;
        }
    }
}
