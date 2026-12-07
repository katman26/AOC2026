<Query Kind="Statements" />

IEnumerable<(char c, int idx)> map = "roygbv".ToCharArray().Select((c, idx) => (c:c, idx:idx+1));

int getIndex(char c) => map.First(ch => ch.c == c).idx;
int calculateDistance(char current, char next) 
{
	int toReturn = 0;
	int currentIndex = getIndex(current);
	int nextIndex = getIndex(next);
	
	if(nextIndex > currentIndex)
	{
		toReturn = nextIndex - currentIndex;
	}
	else if (nextIndex < currentIndex)
	{
		toReturn = (nextIndex + map.Count()) - currentIndex;
	}
	else
	{
		toReturn = map.Count();
	}

	return toReturn;
}

char current = 'r';
long currentLocation = 1;

/*
// Part 1
//string input = "roygbv";
//string input = "vbgyor";
//string input = "vvvvvv";
string input = System.IO.File.ReadAllText(@"C:\Dev\SLP\AOC2026\Day02\input.txt");
foreach(char c in input)
{
	currentLocation += calculateDistance(current, c);
	current = c;
}
*/

// Part 2
//string input = "rybryb";
//string input = "vrvbvg";
//string input = "groovyyoyo";
//string input = "roygbvroygbvroygbv";
string input = System.IO.File.ReadAllText(@"C:\Dev\SLP\AOC2026\Day02\input.txt");
while(input.Length > 0)
{
	var item = input.Distinct().Select(c => new { c, distance = calculateDistance(current, c)}).OrderByDescending(x => x.distance).First();
	currentLocation += item.distance;
	current = item.c;
	input = input.Remove(input.IndexOf(item.c), 1);
}

(currentLocation - 1).Dump();