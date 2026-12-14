using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0069 : ProblemBase
{
    private const int Limit = 1_000_000;

    public override string Title => "Totient Maximum";

    public override string Solve()
    {
        var bestN = 1;
        long bestTotient = 1;

        for (var n = 2; n <= Limit; n++)
        {
            var totient = NumberTheory.Totient(n);
            if ((long)n * bestTotient > bestN * totient)
            {
                bestN = n;
                bestTotient = totient;
            }
        }

        return bestN.ToString();
    }

   
}
