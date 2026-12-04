using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;
namespace ProjectEuler.Problems;

public sealed class Problem0049 : ProblemBase
{
    public override string Title => "Prime Permutations";

    public override string Solve()
    {
        var digitsPrimeList = Primes.Sieve(10000).Select((isPrime, index) => (isPrime, index))
             .Where(x => x.isPrime && x.index >= 1000)
             .Select(x => x.index)
             .ToList();

        for (var i = 0; i < digitsPrimeList.Count; i++)
        {
            var a = digitsPrimeList[i];
            if (a == 1487) // skip the known sequence
                continue;
            for (var j = i + 1; j < digitsPrimeList.Count; j++)
            {
               
                var b = digitsPrimeList[j];
                var c = 2 * b - a;
                if (digitsPrimeList.Contains(c) && DigitHelpers.IsPermutation(a.ToString(), b.ToString()) && DigitHelpers.IsPermutation(b.ToString(), c.ToString()))
                {
                    return $"{a}{b}{c}";
                }
            }
        }
        return string.Empty;
    }    
}
