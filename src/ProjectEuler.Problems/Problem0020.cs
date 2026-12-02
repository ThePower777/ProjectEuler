using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0020 : ProblemBase
{
    public override string Title => "Factorial digit sum";

    public override string Solve()
    {
        BigInteger bigFactorial = NumberTheory.Factorial(100);
        return DigitHelpers.DigitSum(bigFactorial).ToString();
    }
}


