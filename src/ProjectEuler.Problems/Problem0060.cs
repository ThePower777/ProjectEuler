using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0060 : ProblemBase
{
    public override string Title => "Prime Pair Sets";

    private readonly Dictionary<(int, int), bool> _pairCache = [];

    public override string Solve()
    {
        // Candidate primes only need to go up to 10,000; concatenations (up to 8 digits)
        // are checked with a primality test on long instead of a huge sieve lookup.
        List<int> primes = [.. Primes.Upto(10_000)];
        _pairCache.Clear();

        for (var a = 0; a < primes.Count; a++)
        {
            for (var b = a + 1; b < primes.Count; b++)
            {
                if (!IsPair(primes[a], primes[b]))
                    continue;
                for (var c = b + 1; c < primes.Count; c++)
                {
                    if (!IsPair(primes[a], primes[c]) || !IsPair(primes[b], primes[c]))
                        continue;
                    for (var d = c + 1; d < primes.Count; d++)
                    {
                        if (!IsPair(primes[a], primes[d]) || !IsPair(primes[b], primes[d]) || !IsPair(primes[c], primes[d]))
                            continue;
                        for (var e = d + 1; e < primes.Count; e++)
                        {
                            if (!IsPair(primes[a], primes[e]) || !IsPair(primes[b], primes[e]) || !IsPair(primes[c], primes[e]) || !IsPair(primes[d], primes[e]))
                                continue;
                            return (primes[a] + primes[b] + primes[c] + primes[d] + primes[e]).ToString();
                        }
                    }
                }
            }
        }
        throw new InvalidOperationException("No solution found.");
    }

    private bool IsPair(int a, int b)
    {
        if (_pairCache.TryGetValue((a, b), out var cached))
            return cached;
        var result = Primes.IsPrime(Concat(a, b)) && Primes.IsPrime(Concat(b, a));
        _pairCache[(a, b)] = result;
        return result;
    }

    private static long Concat(long a, long b)
    {
        long multiplier = 10;
        while (multiplier <= b)
            multiplier *= 10;
        return a * multiplier + b;
    }
}
