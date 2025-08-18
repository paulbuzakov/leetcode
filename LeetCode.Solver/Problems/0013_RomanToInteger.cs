using LeetCode.Solver.Common;

namespace LeetCode.Solver.Problems;

public sealed class _0013_RomanToInteger : IProblem, ISolver
{
    public int Number => 13;
    public string Title => "Roman to Integer";
    public string Description =>
        "Roman numerals are represented by seven different symbols: I, V, X, L, C, D and M.";
    public string Url => "https://leetcode.com/problems/roman-to-integer/";

    public static void Run()
    {
        var cases = new[] { 1, 2, 3, 4, 5 };

        foreach (var caseNumber in cases)
        {
            var solver = new _0013_RomanToInteger();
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
                _s = "III"; // 3
                break;
            case 2:
                _s = "IV"; // 4
                break;
            case 3:
                _s = "IX"; // 9
                break;
            case 4:
                _s = "LVIII"; // 58
                break;
            case 5:
                _s = "MCMXCIV"; // 1994
                break;
        }
    }

    public void Solve()
    {
        Console.WriteLine($"Problem {Number}: {Title}");
        Console.WriteLine(Description);
        Console.WriteLine($"Input: s = \"{_s}\"");
        Console.WriteLine($"Output: {RomanToInt(_s)}");
    }

    public int RomanToInt(string s)
    {
        if (s.Length == 0)
            return 0;

        var romanDict = new Dictionary<char, int>
        {
            { 'I', 1 },
            { 'V', 5 },
            { 'X', 10 },
            { 'L', 50 },
            { 'C', 100 },
            { 'D', 500 },
            { 'M', 1000 },
        };

        if (s.Length == 1)
        {
            return romanDict[s[0]];
        }

        int result = 0;
        int prevRomanValue = romanDict[s[s.Length - 1]];

        for (int i = s.Length - 1; i >= 0; i--)
        {
            if (prevRomanValue <= romanDict[s[i]])
                result += romanDict[s[i]];
            else
                result -= romanDict[s[i]];

            prevRomanValue = romanDict[s[i]];
        }

        return result;
    }
}
