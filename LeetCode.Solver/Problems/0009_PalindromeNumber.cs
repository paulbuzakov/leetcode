using LeetCode.Solver.Common;

namespace LeetCode.Solver.Problems;

public class _0009_PalindromeNumber : IProblem, ISolver
{
    public int Number => 9;
    public string Title => "Palindrome Number";
    public string Description =>
        "Given an integer x, return true if x is a palindrome, and false otherwise.";
    public string Url => "https://leetcode.com/problems/palindrome-number";

    public static void Run()
    {
        var cases = new[] { 1, 2, 3, 4 };

        foreach (var caseNumber in cases)
        {
            var solver = new _0009_PalindromeNumber();
            solver.Setup(caseNumber);
            solver.Solve();
        }
    }

    private int _x;

    public void Setup(int caseNumber)
    {
        switch (caseNumber)
        {
            case 1:
                _x = 1231;
                break;
            case 2:
                _x = -121;
                break;
            case 3:
                _x = 10;
                break;
            case 4:
                _x = 131;
                break;
        }
    }

    public void Solve()
    {
        Console.WriteLine($"Solving case {Number}: {Title}");
        Console.WriteLine($"Input: x = {_x}");
        Console.WriteLine($"Output: {IsPalindrome(_x)}");
    }

    private bool IsPalindrome(int x)
    {
        if (x < 0)
            return false;

        if (x >= 0 && x <= 9)
            return true;

        if (x % 10 == 0)
            return false;

        int reversedX = 0;

        while (x > reversedX)
        {
            reversedX = reversedX * 10 + x % 10;
            x /= 10;
        }

        return x == reversedX || x == reversedX / 10;
    }
}
