using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public static class Sumpairs
{
    public static IEnumerable<long> ReadSums(TextReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (TrySumLine(line, out long sum))
            {
                yield return sum;
            }
        }
    }

    public static bool TrySumLine(string line, out long sum)
    {
        sum = 0;
        ArgumentNullException.ThrowIfNull(line);

        string[] tokens = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length != 2 ||
            !long.TryParse(tokens[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out long left) ||
            !long.TryParse(tokens[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out long right))
        {
            return false;
        }

        try
        {
            sum = checked(left + right);
            return true;
        }
        catch (OverflowException)
        {
            return false;
        }
    }
}
