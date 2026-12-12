# sumpairs-cs
A small .NET 8 console program that reads signed integer pairs from a local text file and prints their sums.
## What it does
The program reads one local file, treating each non-empty line with exactly two whole signed `long` values as a pair. Blank lines, malformed lines, and pairs whose checked sum overflows `long` are skipped. A file with no valid pairs prints nothing and exits 0. Successful runs exit 0, a wrong argument count prints usage to stderr and exits 2, and a missing or unreadable file prints an error to stderr and exits 1.
## Quick start
```
dotnet build sumpairs-cs.csproj -c Release
```
```
dotnet run --project sumpairs-cs.csproj -c Release -- sample.txt
```
```
7
3
0
```
Each output line is the sum of one valid pair from the local input file. The program does not read from or send data to a network service.
## Tests
```
dotnet run --project tests/tests.csproj -c Release
```
.NET 8 base class library only, with no NuGet packages.
## Roadmap
Further work is tracked in [ROADMAP.md](ROADMAP.md), including an optional strict mode that reports malformed lines with their line numbers.
