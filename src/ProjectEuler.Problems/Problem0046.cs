using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0046 : ProblemBase
{
    public override string Title => "Goldbach's Other Conjecture";

    public override string Solve()
    {
        for (var n = 9; ; n += 2)
        {
            if (Primes.IsPrime(n)) continue;

            var satisfies = false;
            for (var k = 1; 2 * k * k < n; k++)
            {
                if (Primes.IsPrime(n - 2 * k * k))
                {
                    satisfies = true;
                    break;
                }
            }

            if (!satisfies)
                return n.ToString();
        }
    }
}
