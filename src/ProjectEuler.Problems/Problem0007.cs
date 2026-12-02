using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0007 : ProblemBase
{
    public override string Title => "10001st Prime";

    public override string Solve()
    {
        var primeCounter = 1;
        var primeNumber = 2;
        while (primeCounter < 10001)
        {
            primeNumber++;
            if (Primes.IsPrime(primeNumber))
            {
                primeCounter++;
            }
        }

        return primeNumber.ToString();
    }

}


