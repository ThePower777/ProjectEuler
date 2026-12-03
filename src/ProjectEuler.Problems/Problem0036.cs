using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0036 : ProblemBase
{
    public override string Title => "Double-base Palindromes";

    public override string Solve()
    {
        const int limit = 1_000_000;
        var sum = 0;

        for (var i = 1; i < limit; i++)
        {
            if (DigitHelpers.IsPalindrome(i) && DigitHelpers.IsPalindrome(Convert.ToString(i, 2)))
            {
                sum += i;
            }
        }

        return sum.ToString();
    }
}
