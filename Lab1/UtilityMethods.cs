using System;
using System.Numerics;

namespace MethodsLibrary;

public static class UtilityMethods
{
    public static int[] SortArray(int[] numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        int[] result = (int[])numbers.Clone();

        for (int i = 1; i < result.Length; i++)
        {
            int current = result[i];
            int j = i - 1;

            while (j >= 0 && result[j] > current)
            {
                result[j + 1] = result[j];
                j--;
            }

            result[j + 1] = current;
        }

        return result;
    }

    public static bool IsPalindrome(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        int left = 0;
        int right = value.Length - 1;

        while (left < right)
        {
            if (char.IsWhiteSpace(value[left]))
            {
                left++;
                continue;
            }

            if (char.IsWhiteSpace(value[right]))
            {
                right--;
                continue;
            }

            if (char.ToUpperInvariant(value[left]) != char.ToUpperInvariant(value[right]))
                return false;

            left++;
            right--;
        }

        return true;
    }

    public static BigInteger Factorial(int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Факториал отрицательного числа не определен.");

        BigInteger result = BigInteger.One;
        for (int i = 2; i <= n; i++)
            result *= i;

        return result;
    }

    public static BigInteger Fibonacci(int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Позиция не может быть отрицательной.");

        BigInteger previous = BigInteger.Zero;
        BigInteger current = BigInteger.One;

        for (int i = 0; i < n; i++)
        {
            BigInteger next = previous + current;
            previous = current;
            current = next;
        }

        return previous;
    }

    public static int FindSubstring(string text, string pattern)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(pattern);
        return text.IndexOf(pattern, StringComparison.Ordinal);
    }

    public static bool IsPrime(int n)
    {
        if (n < 2)
            return false;

        if (n == 2)
            return true;

        if (n % 2 == 0)
            return false;

        for (int divisor = 3; divisor <= n / divisor; divisor += 2)
        {
            if (n % divisor == 0)
                return false;
        }

        return true;
    }

    public static int ReverseInt32(int x)
    {
        long remaining = Math.Abs((long)x);
        long reversed = 0;

        while (remaining > 0)
        {
            reversed = reversed * 10 + remaining % 10;
            remaining /= 10;
        }

        if (x < 0)
            reversed = -reversed;

        if (reversed < int.MinValue || reversed > int.MaxValue)
            return 0;

        return (int)reversed;
    }

    public static string ToRoman(int x)
    {
        if (x < 1 || x > 13999)
            throw new ArgumentOutOfRangeException(nameof(x), "Допустимый диапазон: от 1 до 3999.");

        int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        string[] symbols = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
        var result = new System.Text.StringBuilder();

        for (int i = 0; i < values.Length; i++)
        {
            while (x >= values[i])
            {
                result.Append(symbols[i]);
                x -= values[i];
            }
        }

        return result.ToString();
    }
}
