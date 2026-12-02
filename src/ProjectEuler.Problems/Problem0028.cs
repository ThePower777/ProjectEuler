using ProjectEuler.Core;

namespace ProjectEuler.Problems;

public sealed class Problem0028 : ProblemBase
{
    public override string Title => "Number Spiral Diagonals";

    public override string Solve()
    {
        long sum = 1;
        for (var ring = 1; ring <= 500; ring++)
        {
            var side = 2 * ring + 1;
            sum += 4L * side * side - 12 * ring;
        }
        return sum.ToString();
    }
}
