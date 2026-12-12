# Advent of Code 2026

C# solutions for all 12 days of [Advent of Code 2026](https://adventofcode.com/2026), targeting .NET 11. Day 12 Part 2 is completed on the event site by delivering the supplies after earning the first 23 stars.

## Run a solution

From the repository root, list the implemented days or run a day with its input saved as `inputs/day01.txt` (change `01` to the day you want).

```powershell
dotnet build
dotnet run -- --list
dotnet run -- 1
```

Choose a specific part and pass a file, or use `-` to read from standard input.

```powershell
dotnet run -- 1 2 inputs/day01.txt
Get-Content -Raw inputs/day01.txt | dotnet run -- 1 both -
```

Personal inputs belong in the Git-ignored `inputs/` directory. The runner prints answers locally.

## Add a day

Put each implementation in `Days/DayNN.cs` and register its part methods in `Solutions.cs`. Each method takes the input as a string and returns the answer as a string. Verify a new solution against the available examples before committing it. Keep the repository limited to solution code and links to the puzzles.
