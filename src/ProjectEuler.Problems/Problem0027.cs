using ProjectEuler.Core;

namespace ProjectEuler.Problems;

public sealed class Problem0027 : ProblemBase
{
    public override string Title => "Quadratic Primes";

    public override string Solve()
    {
        var maxN = 0;
        var maxA = 0;
        var maxB = 0;

        for (var a = -999; a < 1000; a++)
        {
            for (var b = -1000; b <= 1000; b++)
            {
                var n = 0;
                while (Core.Utilities.Primes.IsPrime(n * n + a * n + b))
                {
                    n++;
                }
                if (n > maxN)
                {
                    maxN = n;
                    maxA = a;
                    maxB = b;
                }
            }
        }
        return (maxA * maxB).ToString();

    }


}


