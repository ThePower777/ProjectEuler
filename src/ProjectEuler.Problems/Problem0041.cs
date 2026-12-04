using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0041 : ProblemBase
{
    public override string Title => "Pandigital Prime";

    private static readonly int[] sourceArray = [7, 4];

    public override string Solve()
    {
        // n=9,8: digit sum divisible by 9; n=6,5,3,2: divisible by 3 → only n=7 and n=4 can yield primes
        return sourceArray.SelectMany(n => GetPermutations([.. Enumerable.Range(1, n)]))
            .Select(p => p.Aggregate(0L, (acc, d) => acc * 10 + d))
            .Where(x => Primes.IsPrime(x))
            .Max()
            .ToString();
    }

    private static IEnumerable<int[]> GetPermutations(int[] arr)
    {
        if (arr.Length <= 1) { yield return arr; yield break; }
        for (var i = 0; i < arr.Length; i++)
        {
            var rest = arr.Where((_, j) => j != i).ToArray();
            foreach (var perm in GetPermutations(rest))
                yield return new[] { arr[i] }.Concat(perm).ToArray();
        }
    }



}





