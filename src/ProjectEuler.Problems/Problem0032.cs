using System.Numerics;
using ProjectEuler.Core;
using ProjectEuler.Core.Utilities;

namespace ProjectEuler.Problems;

public sealed class Problem0032 : ProblemBase
{
    public override string Title => "Pandigital Products";

    public override string Solve()
    {
        var products = new HashSet<int>();
        for(var a = 1; a < 100; a++)
        {
            for (var b = a+1; b < 10000; b++)
            {
                var product = a * b;
                var concatenated = $"{a}{b}{product}";
                if (concatenated.Length > 9)
                    break;
                if (concatenated.Length == 9 && DigitHelpers.IsPandigital(concatenated))
                {
                    products.Add(product);
                }
            }
        }
        return products.Sum().ToString();
    }

   
}

    

