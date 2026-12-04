using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0056 : ProblemBase
{
    public override string Title => "Powerful Digit Sum";

    public override string Solve()
    {
        return Enumerable.Range(1, 99).Max(a => Enumerable.Range(1, 99).Max(b => BigInteger.Pow(a, b).ToString().Sum(c =>
       {
           return c - '0';
       }))).ToString();
        
    }
  


}





