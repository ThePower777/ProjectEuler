using ProjectEuler.Core;

namespace ProjectEuler.Problems;

public sealed class Problem0062 : ProblemBase
{
    public override string Title => "Cubic Permutations";

    public override string Solve()
    {
        var groups = new Dictionary<string, List<long>>();

        for (long n = 1; ; n++)
        {
            var cube = n * n * n;
            var key = SortedDigits(cube);

            if (!groups.TryGetValue(key, out var group))
            {
                group = [];
                groups[key] = group;
            }

            group.Add(cube);

            if (group.Count == 5)
                return group[0].ToString();
        }
    }

    private static string SortedDigits(long n)
    {
        var chars = n.ToString().ToCharArray();
        Array.Sort(chars);
        return new string(chars);
    }
}
