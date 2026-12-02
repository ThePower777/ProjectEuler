using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0035 : ProblemBase
{
    public override string Title => "Circular Primes";

    public override string Solve()
    {
        const int limit = 1_000_000;
        var sieve = Primes.Sieve(limit);
        var count = 0;

        for (var n = 2; n < limit; n++)
        {
            if (sieve[n] && IsCircularPrime(n, sieve))
                count++;
        }

        return count.ToString();
    }

    private static bool IsCircularPrime(int n, bool[] sieve)
    {
        var digits = n.ToString();
        for (var i = 1; i < digits.Length; i++)
        {
            var rotated = int.Parse(digits[i..] + digits[..i]);
            if (!sieve[rotated])
                return false;
        }
        return true;
    }
}
