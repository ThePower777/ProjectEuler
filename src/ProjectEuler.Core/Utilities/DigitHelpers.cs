using System.Numerics;

namespace ProjectEuler.Core.Utilities;

public static class DigitHelpers
{
    public static int DigitSum(BigInteger n) => n.ToString().Sum(c => c - '0');

    public static int DigitSum(long n)
    {
        n = Math.Abs(n);
        var sum = 0;
        while (n > 0)
        {
            sum += (int)(n % 10);
            n /= 10;
        }

        return sum;
    }

    public static bool IsPalindrome(string s)
    {
        for (int i = 0, j = s.Length - 1; i < j; i++, j--)
        {
            if (s[i] != s[j])
            {
                return false;
            }
        }
        return true;
    }


    public static bool IsPermutation(string s1, string s2)
    {
        if (s1.Length != s2.Length)
            return false;
        var charCount = new Dictionary<char, int>();
        foreach (var c in s1)
        {
            if (charCount.TryGetValue(c, out var value1))
                charCount[c] = ++value1;
            else
                charCount[c] = 1;
        }
        foreach (var c in s2)
        {
            if (!charCount.TryGetValue(c, out var value2))
                return false;
            charCount[c] = --value2;
            if (charCount[c] < 0)
                return false;
        }
        return true;
    }

    public static bool IsPandigital(string  s)
    {
       const string allDigits = "123456789";
        
        if (s.Length > 9)
            return false;
        var sortedDigits = new string([.. s.OrderBy(c => c)]);
        return allDigits.StartsWith(sortedDigits);
    }

    public static bool IsPalindrome(long n)
    {
        var s = n.ToString();
        return IsPalindrome(s);
    }

    public static int GetTriangularNumber(int n) => n * (n + 1) / 2;

    public static int GetSumDivisors(int n, bool includeN = true)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Input must be a positive integer.");
        }
        var sum = 1 + (includeN ? n : 0);
        for (var i = 2; (long)i * i <= n; i++)
        {
            if (n % i == 0)
            {
                sum += i;
                if (i != n / i)
                {
                    sum += n / i;
                }
            }
        }
        return sum;
    }

    public static int GetNumDivisors(int n)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Input must be a positive integer.");
        }
        var count = 0;
        for (var i = 1; (long)i * i <= n; i++)
        {
            if (n % i == 0)
            {
                count += 2;
                if (i == n / i)
                {
                    count--;
                }
            }
        }
        return count;
    }

    public static long GetPentagonNumber(int n) => n * (3 * n - 1) / 2;
    public static long GetHexagonNumber(int n) => n * (2 * n - 1);

    public static bool IsPentagonal(long x)
    {
        if (x < 1)
        {
            return false;
        }
        var n = (Math.Sqrt(24 * x + 1) + 1) / 6;
        return n == Math.Floor(n);
    }

    public static bool IsHexagonal(long x)
    {
        if (x < 1)
        {
            return false;
        }
        var n = (Math.Sqrt(8 * x + 1) + 1) / 4;
        return n == Math.Floor(n);
    }

    public static bool IsTriangular(long n)
    {
        if (n < 1)
        {
            return false;
        }
        var discriminant = 1 + 8 * n;
        var sqrt = Math.Sqrt(discriminant);
        return sqrt == Math.Floor(sqrt) && (sqrt - 1) % 2 == 0;
    }

    public static int GetTriangularIndex(long n)
    {
        if (!IsTriangular(n))
        {
            throw new ArgumentException("The number is not triangular.", nameof(n));
        }
        return (int)((Math.Sqrt(1 + 8 * n) - 1) / 2);
    }

    public static IEnumerable<long> GetPandigitalNumbers(int v)
    {
        if (v is < 0 or > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(v), "Input must be between 0 and 9.");
        }

        var numbers = new List<long>();
        var usedDigits = new bool[v + 1];
        AddPermutations(0, 0);
        return numbers;

        void AddPermutations(long number, int digitsUsed)
        {
            if (digitsUsed == usedDigits.Length)
            {
                numbers.Add(number);
                return;
            }

            for (var digit = 0; digit <= v; digit++)
            {
                if (usedDigits[digit] || (digitsUsed == 0 && digit == 0 && v > 0))
                {
                    continue;
                }

                usedDigits[digit] = true;
                AddPermutations(number * 10 + digit, digitsUsed + 1);
                usedDigits[digit] = false;
            }
        }
    }
}
