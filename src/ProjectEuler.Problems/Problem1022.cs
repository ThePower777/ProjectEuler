using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem1022 : ProblemBase
{
    public override string Title => "Silver Tuples";
    public readonly record struct Result(long Sorted, long Ordered);
    public override string Solve()
    {

        var total = SumSolutions(2, 25);
        return total.Sorted.ToString();
    }

    public static Result SumSolutions(int from, int to, long k = 25)
    {
        long sorted = 0, ordered = 0;
        for (var n = from; n <= to; n++)
        {
            var r = CountSolutions(n, k);
            sorted += r.Sorted;
            ordered += r.Ordered;
        }
        return new Result(sorted, ordered);
    }

    public static Result CountSolutions(int n, long k = 25)
    {
        if (n < 2) throw new ArgumentOutOfRangeException(nameof(n), "n must be at least 2.");
        if (k < 1) throw new ArgumentOutOfRangeException(nameof(k), "k must be positive.");

        var bound = k * n;
        var prefix = new long[n];
        var sorted = 0L;

        var ordered = 0L;

        void Recurse(int depth, long product, long sum, long start)
        {
            if (depth == n - 1)
            {
                if (product <= k) return;

                var numerator = k * sum;
                var denominator = product - k;
                if (numerator % denominator != 0) return;

                var last = numerator / denominator;
                if (depth > 0 && last < prefix[depth - 1]) return;

                prefix[depth] = last;
                sorted++;
                ordered += DistinctPermutations(prefix);
                return;
            }

            for (var v = start; product * v <= bound; v++)
            {
                prefix[depth] = v;
                Recurse(depth + 1, product * v, sum + v, v);
            }
        }

        Recurse(0, 1, 0, 1);
        return new Result(sorted, ordered);
    }

    /// <summary>
    /// Number of distinct orderings of a sorted array: n! / (m1! * m2! * ...),
    /// computed as a product of binomials so it never overflows for small n.
    /// </summary>
    private static long DistinctPermutations(long[] sortedValues)
    {
        long result = 1;
        var remaining = sortedValues.Length;
        var i = 0;
        while (i < sortedValues.Length)
        {
            var j = i;
            while (j < sortedValues.Length && sortedValues[j] == sortedValues[i]) j++;
            var multiplicity = j - i;
            result *= Binomial(remaining, multiplicity);
            remaining -= multiplicity;
            i = j;
        }
        return result;
    }

    private static long Binomial(int n, int r)
    {
        if (r > n - r) r = n - r;
        long c = 1;
        for (var i = 1; i <= r; i++)
            c = c * (n - r + i) / i;
        return c;
    }
}


