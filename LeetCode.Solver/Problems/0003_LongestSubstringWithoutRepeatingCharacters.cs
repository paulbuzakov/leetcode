using LeetCode.Solver.Common;

namespace LeetCode.Solver.Problems;

public class _0003_LongestSubstringWithoutRepeatingCharacters : IProblem, ISolver
{
    private string _s;

    public int Number => 3;
    public string Title => "Longest Substring Without Repeating Characters";
    public string Description =>
        "Given a string s, find the length of the longest without duplicate characters.";
    public string Url =>
        "https://leetcode.com/problems/longest-substring-without-repeating-characters";

    public static void Run()
    {
        var cases = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        foreach (var caseNumber in cases)
        {
            var solver = new _0003_LongestSubstringWithoutRepeatingCharacters();
            solver.Setup(caseNumber);
            solver.Solve();
        }
    }

    public void Setup(int caseNumber)
    {
        switch (caseNumber)
        {
            case 1:
                _s = "abcabcbb";
                break;
            case 2:
                _s = "bbbbb";
                break;
            case 3:
                _s = "pwwkew";
                break;
            case 4:
                _s = " ";
                break;
            case 5:
                _s = "";
                break;
            case 6:
                _s = "au";
                break;
            case 7:
                _s = "dvdf";
                break;
            case 8:
                _s = "jbpnbwwd";
                break;
            case 9:
                _s = "abba";
                break;
        }
    }

    public void Solve()
    {
        Console.WriteLine($"Case #{Number}: {Title}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Input: s = \"{_s}\"");
        Console.WriteLine($"Output: {LengthOfLongestSubstring(_s)}");
    }

    public int LengthOfLongestSubstring(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;

        int count = 0;
        int left = 0;
        var set = new Dictionary<char, int>();

        for (var right = 0; right < s.Length; right++)
        {
            var c = s[right];

            if (set.ContainsKey(c) && set[c] >= left)
            {
                left = set[c] + 1;
            }

            set[c] = right;
            count = Math.Max(count, right - left + 1);
        }

        return count;
    }
}
