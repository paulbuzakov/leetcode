using LeetCode.Solver.Common;

namespace LeetCode.Solver.Problems;

public class _0001_TwoSum : IProblem, ISolver
{
    public int Number => 1;
    public string Title => "Two Sum";
    public string Description =>
        "Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to target.";
    public string Url => "https://leetcode.com/problems/two-sum";

    private int[] _nums;
    private int _target;

    public static void Run()
    {
        var cases = new[] { 1, 2, 3 };

        foreach (var caseNumber in cases)
        {
            var problem = new _0001_TwoSum();
            problem.Setup(caseNumber);
            problem.Solve();
        }
    }

    public void Setup(int caseNumber)
    {
        switch (caseNumber)
        {
            case 1:
                _nums = [2, 7, 11, 15];
                _target = 9;
                break;
            case 2:
                _nums = [3, 2, 4];
                _target = 6;
                break;
            case 3:
                _nums = [3, 3];
                _target = 6;
                break;
        }
    }

    public void Solve()
    {
        Console.WriteLine($"Problem {Number}: {Title}");
        Console.WriteLine(Description);
        Console.WriteLine($"Input: nums = [{string.Join(", ", _nums)}], target = {_target}");
        Console.WriteLine("Output: " + string.Join(", ", TwoSum(_nums, _target)));
    }

    public int[] TwoSum(int[] nums, int target)
    {
        var dics = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            var delta = target - nums[i];

            if (dics.ContainsKey(delta))
            {
                return [dics[delta], i];
            }

            if (!dics.ContainsKey(nums[i]))
                dics.Add(nums[i], i);
        }

        return [];
    }
}
