using ProjectEuler.Core.Utilities;
using Xunit;

namespace ProjectEuler.Tests.Utilities;

public class DigitHelpersTests
{
    [Fact]
    public void GetPandigitalNumbers_returns_every_permutation_without_leading_zero()
    {
        Assert.Equal([102, 120, 201, 210], DigitHelpers.GetPandigitalNumbers(2));
    }

    [Fact]
    public void GetPandigitalNumbers_includes_zero_when_it_is_the_only_digit()
    {
        Assert.Equal([0], DigitHelpers.GetPandigitalNumbers(0));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10)]
    public void GetPandigitalNumbers_rejects_values_outside_the_digit_range(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DigitHelpers.GetPandigitalNumbers(value));
    }

    [Theory]
    [InlineData("123", "321")]
    [InlineData("123", "132")]
    [InlineData("123", "213")]
    [InlineData("123", "231")]
    [InlineData("123", "312")]   
    public void CheckPermutation_returns_true_for_permutations(string s1, string s2)
    {
        Assert.True(DigitHelpers.IsPermutation(s1, s2));
    }

    [Theory]
    [InlineData(false,"333")]
    [InlineData(true, "123498765")]
    public void CheckPandigital(bool value ,string s){
        Assert.True(DigitHelpers.IsPandigital(s) == value);
    }
}
