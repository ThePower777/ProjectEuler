using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0016 : ProblemBase
{
    public override string Title => "Power Digit Sum";

    public override string Solve() => DigitHelpers.DigitSum(BigInteger.Pow(2, 1000)).ToString();
}
