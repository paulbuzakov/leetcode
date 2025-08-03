using LeetCode.Solver.Common;

namespace LeetCode.Solver.Problems;

public class _0002_AddTwoNumbers : IProblem, ISolver
{
    private ListNode _l1;
    private ListNode _l2;

    public int Number => 2;
    public string Title => "Add Two Numbers";
    public string Description =>
        "You are given two non-empty linked lists representing two non-negative integers. The digits are stored in reverse order, and each of their nodes contains a single digit. Add the two numbers and return it as a linked list.";
    public string Url => "https://leetcode.com/problems/add-two-numbers";

    public static void Run()
    {
        var cases = new[] { 1, 2, 3 };

        foreach (var caseNumber in cases)
        {
            var solver = new _0002_AddTwoNumbers();

            solver.Setup(caseNumber);
            solver.Solve();
        }
    }

    public void Setup(int caseNumber)
    {
        switch (caseNumber)
        {
            case 1:
                _l1 = ListNode.FromArray([2, 4, 3]);
                _l2 = ListNode.FromArray([5, 6, 4]);
                break;
            case 2:
                _l1 = ListNode.FromArray([0]);
                _l2 = ListNode.FromArray([0]);
                break;
            case 3:
                _l1 = ListNode.FromArray([9, 9, 9, 9, 9, 9, 9]);
                _l2 = ListNode.FromArray([9, 9, 9, 9]);
                break;
        }
    }

    public void Solve()
    {
        Console.WriteLine($"Case #{Number}: {Title}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Input: l1 = {_l1}, l2 = {_l2}");
        Console.WriteLine($"Output: {AddTwoNumbers(_l1, _l2)}");
    }

    private ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        var carry = 0;

        var headNode = new ListNode(0);
        var currentNode = headNode;

        while (l1 != null || l2 != null || carry > 0)
        {
            var sum = carry;

            if (l1 != null)
            {
                sum += l1.val;
            }

            if (l2 != null)
            {
                sum += l2.val;
            }

            var val = sum % 10;
            carry = sum / 10;

            currentNode.val = val;

            if (l1 != null)
                l1 = l1.next;

            if (l2 != null)
                l2 = l2.next;

            if (l1 != null || l2 != null || carry > 0)
            {
                currentNode.next = new ListNode(0);
            }

            currentNode = currentNode.next;
        }

        return headNode;
    }

    public class ListNode
    {
        public int val;
        public ListNode next;

        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }

        public override string ToString()
        {
            var result = new List<int>();
            var current = this;
            while (current != null)
            {
                result.Add(current.val);
                current = current.next;
            }
            return string.Join(" -> ", result);
        }

        public static ListNode FromArray(int[] array)
        {
            if (array == null || array.Length == 0)
                return null;

            var head = new ListNode(array[0]);
            var current = head;
            for (int i = 1; i < array.Length; i++)
            {
                current.next = new ListNode(array[i]);
                current = current.next;
            }

            return head;
        }
    }
}
