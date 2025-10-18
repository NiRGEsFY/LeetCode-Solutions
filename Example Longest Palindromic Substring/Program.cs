namespace Example_Longest_Palindromic_Substring
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ans = LongestPalindrome("aaaa");
        }

        public static string LongestPalindrome(string s)
        {
            if (s.Length <= 1)
                return s;

            string max = s[0].ToString();

            for(double i = 0.5; i < s.Length;i+=0.5)
            {
                for(int j = 1; j < s.Length-i && Math.Ceiling(i - j) >= 0; j++)
                {
                    if (s[(int)Math.Ceiling(i - j)] != s[(int)(i + j)])
                        break;
                    string newMax = s.Substring((int)Math.Ceiling(i - j), i % 1 > 0 ? 2 * j : 2 * j + 1);
                    if(newMax.Length > max.Length)
                        max = newMax;
                }
            }
            return max;
        }
    }
}
