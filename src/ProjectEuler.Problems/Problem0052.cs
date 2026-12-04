using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;
namespace ProjectEuler.Problems;

public sealed class Problem0052 : ProblemBase
{
    public override string Title => "Permuted Multiples";

    public override string Solve()
    {
        var num = 1;
        while (true){
            var multiples = new List<int> { num, num * 2, num * 3, num * 4, num * 5, num * 6 };
            var sortedDigits = multiples[0].ToString().OrderBy(c => c).ToArray();
            if (multiples.All(m => m.ToString().OrderBy(c => c).SequenceEqual(sortedDigits)))
            {
                return num.ToString();
            }
            num++;


        }                   
        
    }
}
