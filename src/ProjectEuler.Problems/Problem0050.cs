using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;
namespace ProjectEuler.Problems;

public sealed class Problem0050 : ProblemBase
{
    public override string Title => "Consecutive Prime Sum";

    public override string Solve()
    {
        var PrimeDict = Primes.Sieve(1_000_000).Select((isPrime, index) => (isPrime, index))
             .Where(x => x.isPrime)
             .Select(x => x.index)
             .ToDictionary(x => x, x => x);

        var primes = PrimeDict.Keys.ToList();

        var maxLength = 0;
        var maxPrime = 0;

        for (var i = 0; i < primes.Count; i++)
        {
            for (var j = i + maxLength; j < primes.Count; j++)
            {
                var sum = primes.GetRange(i, j - i).Sum();
                if (sum > 1_000_000)
                    break;
                if (PrimeDict.ContainsKey(sum))
                {
                    maxLength = j - i;
                    maxPrime = sum;
                }
            }
        }


        return maxPrime.ToString();
    }
}
