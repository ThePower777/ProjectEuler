using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0058 : ProblemBase
{
    public override string Title => "Spiral Primes";

    public override string Solve()
    {
        var primeCount = 0;
        var totalDiagonals = 1; // centre value 1

        for (var n = 3; ; n += 2)
        {
            var step = n - 1;
            // Corners: n², n²-step, n²-2*step, n²-3*step
            // n² is a perfect square — never prime; check the other three
            for (var i = 1; i <= 3; i++)
            {
                if (Primes.IsPrime((long)(n * n - i * step)))
                    primeCount++;
            }
            totalDiagonals += 4;

            if (primeCount * 10 < totalDiagonals) // ratio < 10%
                return n.ToString();
        }
    }
}
