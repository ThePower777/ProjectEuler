using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0057 : ProblemBase
{
    public override string Title => "Square Root Convergents";

    public override string Solve()
    {
        // a1 =3
        //b1 =2
        //a[n] = a[n-1] + 2*b[n-1]
        //b[n] = a[n-1] + b[n-1]
        var a = new BigInteger(3);
        var b = new BigInteger(2);
        var count = 0;
        for (var i = 2; i <= 1000; i++){
            var newA = a + 2 * b;
            var newB = a + b;
            a = newA;
            b = newB;
            if (a.ToString().Length > b.ToString().Length)
                count++;
        }

        return count.ToString();
    }



}





