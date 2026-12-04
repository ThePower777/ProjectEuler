using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0047 : ProblemBase
{
    public override string Title => "Distinct Primes Factors";

    public override string Solve()
    {
        var n = 3;
        while (true)
        {
            if (HasNDistinctPrimeFactors(n, 4) &&
                HasNDistinctPrimeFactors(n + 1, 4) &&
                HasNDistinctPrimeFactors(n + 2, 4) &&
                HasNDistinctPrimeFactors(n + 3, 4))
            {
                return n.ToString();
            }
            n++;
        }
    }

    

    private static bool HasNDistinctPrimeFactors(int n, int distinctCount)
    {
        var primeFactors =Primes.Factorize(n).Select(f => f.Prime).Distinct().ToList();         
        return primeFactors.Count == distinctCount;
    }


}

