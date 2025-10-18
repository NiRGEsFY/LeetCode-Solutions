namespace Example_Median_of_Two_Sorted_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var answ = FindMedianSortedArrays([1,2,3], [2,5,6]);
        }

        public static double FindMedianSortedArrays(int[] nums1, int[] nums2)
        {
            int n = nums1.Length, m = nums2.Length;
            if (n > m)
                return FindMedianSortedArrays(nums2, nums1);
            int max = n + m;
            int left = (n + m + 1) / 2;
            int startIndex = 0, maxIndex = n;

            while (startIndex <= maxIndex)
            {
                int mid1 = (startIndex + maxIndex) >> 1;
                int mid2 = left - mid1;

                int leftFirst = int.MinValue, leftSecond = int.MinValue, rightFirst = int.MaxValue, rightSecond = int.MaxValue;

                if (mid1 < n)
                    rightFirst = nums1[mid1];
                if (mid2 < m)
                    rightSecond = nums2[mid2];
                if (mid1 - 1 >= 0)
                    leftFirst = nums1[mid1 - 1];
                if (mid2 - 1 >= 0)
                    leftSecond = nums2[mid2 - 1];

                if (leftFirst <= rightSecond && leftSecond <= rightFirst)
                    if (max % 2 == 1)
                        return int.Max(leftFirst, leftSecond);
                    else
                        return ((double)(int.Max(leftFirst, leftSecond) + int.Min(rightFirst, rightSecond))) / 2.0;
                else if (leftFirst > rightSecond)
                    maxIndex = mid1 - 1;
                else
                    startIndex = mid1 + 1;

            }
            return 0;
        }

        public static double FindMedianSortedArraysSecondMethod(int[] nums1, int[] nums2)
        {
            int k = (nums1.Length + nums2.Length) / 2;
            int startIndexFirst = 0, startIndexSecond = 0;
            int maxIndexFirst = nums1.Length-1, maxIndexSecond = nums2.Length - 1;

            while(k > 0)
            {
                int mid1 = (startIndexFirst + maxIndexFirst) / 2;
                int mid2 = (startIndexSecond + maxIndexSecond) / 2;
                if (nums1[(startIndexFirst + maxIndexFirst)/2] < nums2[(startIndexSecond + maxIndexSecond) / 2])
                {
                    k -= mid1 - startIndexFirst;
                    startIndexFirst = mid1;
                    k -= maxIndexSecond - mid2;
                    maxIndexSecond = mid2;
                }
                else
                {
                    k -= mid2 - startIndexSecond;
                    startIndexSecond = mid2;
                    k -= maxIndexFirst - mid1;
                    maxIndexFirst = mid1;
                }
            }

            if ((nums1.Length + nums2.Length) % 2 == 1)
                return int.Max(nums1[startIndexFirst], nums2[startIndexSecond]);
            else
                return ((double)(int.Max(nums1[startIndexFirst], nums1[startIndexSecond]) + int.Min(nums1[maxIndexFirst], nums1[maxIndexSecond]))) / 2.0;
        }
    }
}
