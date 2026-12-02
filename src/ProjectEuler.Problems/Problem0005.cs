using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0005 : ProblemBase
{
    public override string Title => "Smallest Multiple";

    public override string Solve() =>
        Enumerable.Range(1, 20).Aggregate(1L, (acc, n) => NumberTheory.Lcm(acc, n)).ToString();
}
