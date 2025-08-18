using LeetCode.Solver.Common;

namespace LeetCode.Solver.Problems;

public class _0005_LongestPalindromicSubstring : IProblem, ISolver
{
    public int Number => 5;
    public string Title => "Longest Palindromic Substring";
    public string Description => "Given a string s, return the longest palindromic substring in s.";
    public string Url => "https://leetcode.com/problems/longest-palindromic-substring";

    public static void Run()
    {
        var cases = new[] { 1, 2, 3 };

        foreach (var caseNumber in cases)
        {
            var solver = new _0005_LongestPalindromicSubstring();
            solver.Setup(caseNumber);
            solver.Solve();
        }
    }

    private string _s;

    public void Setup(int caseNumber)
    {
        switch (caseNumber)
        {
            case 1:
                _s = "babad";
                break;
            case 2:
                _s = "cbbd";
                break;
            case 3:
                _s = "a";
                break;
        }
    }

    public void Solve()
    {
        Console.WriteLine($"Solving case {Number}: {Title}");
        Console.WriteLine($"Input: s = \"{_s}\"");
        Console.WriteLine($"Output: {LongestPalindrome(_s)}");
    }

    public string LongestPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return "";
        }

        var inputS = "#";
        foreach (var c in s)
        {
            inputS += c + "#";
        }

        return inputS;
    }
}
