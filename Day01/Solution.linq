<Query Kind="Statements" />

//string inputFileName = @"D:\Dev\SLP\AOC2026\Day01\input-test.txt";
string inputFileName = @"D:\Dev\SLP\AOC2026\Day01\input.txt";
IEnumerable<long> input = System.IO.File.ReadAllLines(inputFileName).Select(l => System.Int64.Parse(l.Trim()));

IEnumerable<long> filtered = input.GroupBy(i => i)
	/* Part 1 - .OrderByDescending(g => g.Count())*/
	/* Part 2 */.OrderBy(g => g.Count())
	.Take(3)
	.Select(g => g.Key);

long answer = 1;
foreach(long item in filtered) 
{
	answer = answer * item;
}
answer.Dump();

// Part 1
// Test = 186276
// Actual = 118738980
// Part 2 
// Test = 193050
// Actual = 151461720
