<Query Kind="Statements" />

/*
string input = @"#...#
.....
.....
.....
#...#";
*/
/*string input = @".#..#
.....
.....
.#..#
.....";/*/

/*string input = @".....
.....
.##..
.##..
.....";*/

/*string input = @"#.###
.##.#
##.##
.#.#.
.##.#";*/

/*string input = @"#..#
.##.
.##.
#..#";*/

/*string input = @"#...#
.....
..#.#
.....
#.#.#";*/

/*string input = @"#...#..
.......
..#...#
.......
#...#..
.......
..#...#";*/

/*string input = @".##..
.##.#
.....
#.##.
..##.";*/

/*string input = @"#.#.#
.....
#.#.#
.....
#.#.#";*/

/*string input = @"#####
#####
#####
#####
#####";*/

string input = System.IO.File.ReadAllText(@"C:\Dev\SLP\AOC2026\Day03\input.txt");

int currentRow = 0;
int currentColumn = 0;

int maxRow = 0;
int maxColumn = 0;
HashSet<(int row, int col)> trees = new HashSet<(int row, int col)>();

foreach(string line in input.Split(Environment.NewLine))
{
	foreach(char c in line)
	{
		if(c == '#')
		{
			trees.Add(( row: currentRow, col: currentColumn ));
		}
		currentColumn++;
	}
	currentRow++;
	maxColumn = currentColumn - 1;
	currentColumn = 0;
}
maxRow = currentRow - 1;

int numOfSquares = 0;
/* Part 1 */

//foreach((int row, int col) tree in trees.Where(t => t.row < maxRow && t.col < maxColumn))
//{
//	// Find corner in the current row
//	foreach((int row, int col) cornerInRow in trees.Where(t => t.row == tree.row && t.col > tree.col))
//	{
//		// Calculate distance
//		int distance = cornerInRow.col - tree.col;
		
//		// Check othe two corners
//		if(trees.Contains((tree.row + distance, tree.col)) && trees.Contains((tree.row + distance, tree.col + distance)))
//		{	
//			numOfSquares++;
//		}
//	}
//}

/* Part 2 */
HashSet<(int row, int col)> checkedTrees = new HashSet<(int row, int col)>();

HashSet<string> foundSquares = new HashSet<string>();

foreach (var tree in trees)
{
    checkedTrees.Add(tree);

    foreach (var potentialCorner in trees.Where(t => !checkedTrees.Contains(t)))
    {
        // Vector from A to B.
        int dx = potentialCorner.col - tree.col;
        int dy = potentialCorner.row - tree.row;

        // Check both 90-degree rotations.
        foreach (int direction in new[] { 1, -1 })
        {
            int perpendicularRow = direction * dx;
            int perpendicularCol = direction * -dy;

            var c = (row: tree.row + perpendicularRow,
                     col: tree.col + perpendicularCol);

            var d = (row: potentialCorner.row + perpendicularRow,
                     col: potentialCorner.col + perpendicularCol);

            if (trees.Contains(c) && trees.Contains(d))
            {
                // Normalize the four corners.
                var corners = new[]
                {
                    tree,
                    potentialCorner,
                    c,
                    d
                }
                .OrderBy(p => p.row)
                .ThenBy(p => p.col);

                string squareKey = string.Join("|",
                    corners.Select(p => $"{p.row},{p.col}"));

                if (foundSquares.Add(squareKey))
                {
                    numOfSquares++;
                }
            }
        }
    }
}

numOfSquares.Dump();