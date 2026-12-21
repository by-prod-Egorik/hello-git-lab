using System;
using System.Numerics;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using MethodsLibrary;

namespace MethodsLibrary.Tests;

[TestFixture]
public class UtilityMethodsTests
{
    //SortArray
    [TestCase(new[] { 3, 1, 2 }, new[] { 1, 2, 3 })]
    [TestCase(new[] { -2, 5, 0, -2 }, new[] { -2, -2, 0, 5 })]
    [TestCase(new int[0], new int[0])]
    [TestCase(new[] { 7 }, new[] { 7 })]
    public void SortArray_ReturnsSortedCopy(int[] input, int[] expected)
    {
        int[] actual = UtilityMethods.SortArray(input);
        Assert.That(actual, Is.EqualTo(expected));
        Assert.That(input, Is.Not.SameAs(actual));
    }

    [Test]
    public void SortArray_Null_Throws()
        => Assert.Throws<ArgumentNullException>(() => UtilityMethods.SortArray(null!));

    //IsPalindrome
    [TestCase("level", true)]
    [TestCase("А роза упала на лапу Азора", true)]
    [TestCase("Hello", false)]
    [TestCase("", true)]
    [TestCase("  ", true)]
    public void IsPalindrome_ReturnsExpected(string input, bool expected)
        => Assert.That(UtilityMethods.IsPalindrome(input), Is.EqualTo(expected));

    [Test]
    public void IsPalindrome_Null_Throws()
        => Assert.Throws<ArgumentNullException>(() => UtilityMethods.IsPalindrome(null!));

    //Factorial
    [TestCase(0, "1")]
    [TestCase(1, "1")]
    [TestCase(5, "120")]
    [TestCase(20, "2432902008176640000")]
    public void Factorial_ReturnsExpected(int n, string expected)
        => Assert.That(UtilityMethods.Factorial(n), Is.EqualTo(BigInteger.Parse(expected)));

    [Test]
    public void Factorial_Negative_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => UtilityMethods.Factorial(-1));

    //Fibonacci
    [TestCase(0, "0")]
    [TestCase(1, "1")]
    [TestCase(7, "13")]
    [TestCase(50, "12586269025")]
    public void Fibonacci_ReturnsExpected(int n, string expected)
        => Assert.That(UtilityMethods.Fibonacci(n), Is.EqualTo(BigInteger.Parse(expected)));

    [Test]
    public void Fibonacci_Negative_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => UtilityMethods.Fibonacci(-1));

    //FindSubstring
    [TestCase("hello world", "world", 6)]
    [TestCase("banana", "ana", 1)]
    [TestCase("hello", "xyz", -1)]
    [TestCase("abc", "", 0)]
    [TestCase("", "a", -1)]
    public void FindSubstring_ReturnsExpected(string text, string pattern, int expected)
        => Assert.That(UtilityMethods.FindSubstring(text, pattern), Is.EqualTo(expected));

    [Test]
    public void FindSubstring_NullText_Throws()
        => Assert.Throws<ArgumentNullException>(() => UtilityMethods.FindSubstring(null!, "a"));

    [Test]
    public void FindSubstring_NullPattern_Throws()
        => Assert.Throws<ArgumentNullException>(() => UtilityMethods.FindSubstring("abc", null!));

    //IsPrime
    [TestCase(-7, false)]
    [TestCase(0, false)]
    [TestCase(1, false)]
    [TestCase(2, true)]
    [TestCase(3, true)]
    [TestCase(9, false)]
    [TestCase(17, true)]
    [TestCase(100, false)]
    public void IsPrime_ReturnsExpected(int n, bool expected)
        => Assert.That(UtilityMethods.IsPrime(n), Is.EqualTo(expected));

    //ReverseInt32
    [TestCase(123, 321)]
    [TestCase(-120, -21)]
    [TestCase(0, 0)]
    [TestCase(1534236469, 0)]
    [TestCase(-2147483648, 0)]
    [TestCase(100, 1)]
    public void ReverseInt32_ReturnsExpected(int input, int expected)
        => Assert.That(UtilityMethods.ReverseInt32(input), Is.EqualTo(expected));

    //ToRoman
    [TestCase(1, "I")]
    [TestCase(4, "IV")]
    [TestCase(1994, "MCMXCIV")]
    [TestCase(3999, "MMMCMXCIX")]
    [TestCase(58, "LVIII")]
    public void ToRoman_ReturnsExpected(int input, string expected)
        => Assert.That(UtilityMethods.ToRoman(input), Is.EqualTo(expected));

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(4000)]
    public void ToRoman_OutOfRange_Throws(int input)
        => Assert.Throws<ArgumentOutOfRangeException>(() => UtilityMethods.ToRoman(input));

    [TearDown]
    public void ReportPassed()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed)
        {
            TestContext.Progress.WriteLine(
                TestContext.CurrentContext.Test.Name + ": тест пройден");
        }
    }
}
