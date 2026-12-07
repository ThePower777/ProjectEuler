using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0051 : ProblemBase
{
    public override string Title => "Prime Digit Replacements";

    public override string Solve()
    {
        const int limit = 1_000_000;
        var isPrime = Primes.Sieve(limit);

        for (var p = 2; p <= limit; p++)
        {
            if (!isPrime[p])
                continue;

            var digits = p.ToString();
            var len = digits.Length;

            for (var mask = 1; mask < (1 << len); mask++)
            {
                // The wildcarded digit count must be a multiple of 3:
                // otherwise 3 or 4 of the 10 substitutions are divisible by 3,
                // making 8+ primes impossible.
                if (int.PopCount(mask) % 3 != 0)
                    continue;

                var count = 0;
                var smallest = int.MaxValue;

                for (var d = 0; d <= 9; d++)
                {
                    // d=0 on the leading digit would create a leading zero
                    if (d == 0 && (mask & 1) != 0)
                        continue;

                    var chars = digits.ToCharArray();
                    for (var i = 0; i < len; i++)
                        if ((mask & (1 << i)) != 0)
                            chars[i] = (char)('0' + d);

                    var num = int.Parse(new string(chars));
                    if (num <= limit && isPrime[num])
                    {
                        count++;
                        smallest = Math.Min(smallest, num);
                    }
                }

                if (count >= 8)
                    return smallest.ToString();
            }
        }

        return "Not found";
    }
}
