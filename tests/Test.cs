using System;
using System.IO;
using System.Linq;

internal static class Test
{
    private static int Main()
    {
        Run("basic pairs including negatives", BasicPairsIncludingNegatives);
        Run("single pair", SinglePair);
        Run("blank lines are skipped", BlankLinesAreSkipped);
        Run("malformed lines are skipped", MalformedLinesAreSkipped);
        Run("empty file produces no sums", EmptyFileProducesNoSums);
        Run("overflowing sums are skipped", OverflowingSumsAreSkipped);

        Console.WriteLine("6 tests passed.");
        return 0;
    }

    private static void BasicPairsIncludingNegatives()
    {
        AssertSequence(new[] { 7L, 3L, 0L }, "3 4\n-2 5\n10 -10\n");
    }

    private static void SinglePair()
    {
        AssertSequence(new[] { 42L }, "-8 50\n");
    }

    private static void BlankLinesAreSkipped()
    {
        AssertSequence(new[] { 3L, 9L }, "\n  \n1 2\n\t\n4 5\n");
    }

    private static void MalformedLinesAreSkipped()
    {
        AssertSequence(new[] { 11L }, "1\nhello world\n2 3 4\n4 nope\n5 6\n1x 2\n");
    }

    private static void EmptyFileProducesNoSums()
    {
        AssertSequence(Array.Empty<long>(), string.Empty);
    }

    private static void OverflowingSumsAreSkipped()
    {
        AssertSequence(new[] { 10L },
            "9223372036854775807 1\n-9223372036854775808 -1\n9 1\n");
    }

    private static void AssertSequence(long[] expected, string input)
    {
        long[] actual;
        using (StringReader reader = new(input))
        {
            actual = Sumpairs.ReadSums(reader).ToArray();
        }

        if (!expected.SequenceEqual(actual))
        {
            throw new InvalidOperationException(
                $"Expected [{string.Join(", ", expected)}], got [{string.Join(", ", actual)}].");
        }
    }

    private static void Run(string name, Action test)
    {
        test();
        Console.WriteLine($"PASS {name}");
    }
}
