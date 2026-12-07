<Query Kind="Statements" />

// string input = "roygbv";
string input = "vbgyor";

IEnumerable<(char c, int idx)> map = "roygbv".ToCharArray().Select((c, idx) => (c:c, idx:idx + 1));
int getIndex(char c) => map.First(ch => ch.c == c).idx;
char current = 'r';
long distance = 1;
foreach(char c in input)
{
	if(c == current)
	{
		distance += 5;
	}
	else
	{
		int currentIndex = getIndex(current);
		int nextIndex = getIndex(c);
		
		$"{current}, {currentIndex}, {c}, {nextIndex}".Dump();

		if(nextIndex > currentIndex)
		{
			distance += nextIndex - currentIndex;
		}
		else
		{
			distance += (nextIndex + 5) - currentIndex;
		}
		
		$"{distance}".Dump();
	}
	current = c;
}

distance.Dump();