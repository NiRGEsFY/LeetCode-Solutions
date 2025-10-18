using System.ComponentModel.DataAnnotations;

namespace Example_Two_Sum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var answers = TwoSum([3,2,3],6);
            foreach (var answer in answers)
            {
                Console.WriteLine($"Index element: {answer}");
            }
        }
        public static int[] TwoSum(int[] nums, int target)
        {
            for (int i = 0; i + 1 < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if ((nums[i] + nums[j]) == target)
                        return [i, j];
                }
            }
            return null;
        }
    }
}
