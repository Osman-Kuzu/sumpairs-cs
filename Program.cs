using System;
using System.IO;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: dotnet run --project sumpairs-cs.csproj -c Release -- <file>");
            return 2;
        }

        try
        {
            using StreamReader reader = new(args[0]);
            foreach (long sum in Sumpairs.ReadSums(reader))
            {
                Console.WriteLine(sum);
            }

            return 0;
        }
        catch (IOException error)
        {
            Console.Error.WriteLine($"sumpairs-cs: cannot read '{args[0]}': {error.Message}");
            return 1;
        }
        catch (UnauthorizedAccessException error)
        {
            Console.Error.WriteLine($"sumpairs-cs: cannot read '{args[0]}': {error.Message}");
            return 1;
        }
    }
}
