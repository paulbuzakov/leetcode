using LeetCode.Solver.Common;

namespace LeetCode.Solver.Problems;

public class _0004_MedianOfTwoSortedArrays : IProblem, ISolver
{
    public int Number => 4;
    public string Title => "Median of Two Sorted Arrays";
    public string Description =>
        "Given two sorted arrays nums1 and nums2 of size m and n respectively, return the median of the two sorted arrays.";
    public string Url => "https://leetcode.com/problems/median-of-two-sorted-arrays";

    public static void Run()
    {
        var cases = new[] { 1, 2, 3, 4, 5, 6, 7 };

        foreach (var caseNumber in cases)
        {
            var solver = new _0004_MedianOfTwoSortedArrays();
            solver.Setup(caseNumber);
            solver.Solve();
        }
    }

    private int[] _nums1;
    private int[] _nums2;

    public void Setup(int caseNumber)
    {
        switch (caseNumber)
        {
            case 1:
                _nums1 = [1, 3];
                _nums2 = [2];
                break;
            case 2:
                _nums1 = [1, 2];
                _nums2 = [3, 4];
                break;
            case 3:
                _nums1 = [1, 2, 5];
                _nums2 = [3, 4];
                break;
            case 4:
                _nums1 = [1, 2, 3, 4, 5];
                _nums2 = [6, 7, 8, 9, 10, 90];
                break;
            case 5:
                _nums1 = [];
                _nums2 = [1];
                break;
            case 6:
                _nums2 = [1, 2, 3, 4, 5];
                _nums1 = [6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17];
                break;
            case 7:
                _nums1 = [-10, -9, -8];
                _nums2 = [1, 2];
                break;
        }
    }

    public void Solve()
    {
        Console.WriteLine($"Problem {Number}: {Title}");
        Console.WriteLine(Description);
        Console.WriteLine(
            $"Input: nums1 = [{string.Join(", ", _nums1)}], nums2 = [{string.Join(", ", _nums2)}]"
        );
        Console.WriteLine($"Output: {FindMedianSortedArrays(_nums1, _nums2)}");
    }

    public double FindMedianSortedArrays(int[] nums1, int[] nums2)
    {
        if (nums1.Length > nums2.Length)
            return FindMedianSortedArrays(nums2, nums1);

        int m = nums1.Length,
            n = nums2.Length,
            partitionA = 0,
            partitionB = 0,
            left = 0,
            right = m;

        while (left <= right)
        {
            partitionA = (left + right) / 2;
            partitionB = (m + n + 1) / 2 - partitionA;

            var maxLeftA = partitionA == 0 ? int.MinValue : nums1[partitionA - 1];
            var minRightA = partitionA == m ? int.MaxValue : nums1[partitionA];

            var maxLeftB = partitionB == 0 ? int.MinValue : nums2[partitionB - 1];
            var minRightB = partitionB == n ? int.MaxValue : nums2[partitionB];

            if (maxLeftA <= minRightB && maxLeftB <= minRightA)
            {
                if ((m + n) % 2 == 0)
                {
                    return (Math.Max(maxLeftA, maxLeftB) + Math.Min(minRightA, minRightB)) / 2.0;
                }
                else
                {
                    return Math.Max(maxLeftA, maxLeftB);
                }
            }

            if (maxLeftA > minRightB)
            {
                right = partitionA - 1;
            }
            if (maxLeftB > minRightA)
            {
                left = partitionA + 1;
            }
        }

        return 0.0;
    }
}
