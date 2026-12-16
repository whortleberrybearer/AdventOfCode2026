var input = File.ReadAllLines("Input.txt");

var result = 1L;

var yStart = -1;

for (int y = 0; y < input.Length; y++)
{
    if (input[y].Any() && input[y].All(c => c == '#'))
    {
        if (yStart == -1)
        {
            yStart = y;
        }
        else
        {
            result *= ProcessRegion(input.Skip(yStart).Take(y - yStart + 1).ToArray());

            yStart = -1;
        }
    }
}

Console.WriteLine(result);


int ProcessRegion(string[] region)
{
    var result = 0;
    var xStart = -1;

    for (var x = 0; x < region[0].Length; x++)
    {
        if (region.Select(r => r[x]).All(c => c == '#'))
        {
            if (xStart == -1)
            {
                xStart = x;
            }
            else
            {
                result += ProcessBlock(region.Select(r => r.Substring(xStart, x - xStart + 1)).ToArray());

                xStart = x;
            }
        }
    }

    return result;
}

int ProcessBlock(string[] region)
{
    var grid = new char[region.Length][];

    for (var i = 0; i < grid.Length; i++)
    {
        grid[i] = region[i].ToCharArray();
    }

    var startLocation = FindLocation(grid, '@');
    var endLocation = FindLocation(grid, 'S');

    var expansions = new List<Expansion>()
    {
        new Expansion(new List<Coordinate>(), startLocation)
    };

    do
    {
        var toExpand = expansions.First();
        expansions.Remove(toExpand);

        if (toExpand.PreviousCoordinates.Contains(toExpand.CurrentCoordinate))
        {
            continue;
        }
        else if (toExpand.CurrentCoordinate.Equals(endLocation))
        {
            return toExpand.PreviousCoordinates.Count;
        }
        else if ((grid[toExpand.CurrentCoordinate.Y][toExpand.CurrentCoordinate.X] == '.') || (grid[toExpand.CurrentCoordinate.Y][toExpand.CurrentCoordinate.X] == '@'))
        {
            toExpand.PreviousCoordinates.Add(toExpand.CurrentCoordinate);

            expansions.AddRange(
                new Expansion(new List<Coordinate>(toExpand.PreviousCoordinates), new Coordinate(toExpand.CurrentCoordinate.X + 1, toExpand.CurrentCoordinate.Y)),
                new Expansion(new List<Coordinate>(toExpand.PreviousCoordinates), new Coordinate(toExpand.CurrentCoordinate.X - 1, toExpand.CurrentCoordinate.Y)),
                new Expansion(new List<Coordinate>(toExpand.PreviousCoordinates), new Coordinate(toExpand.CurrentCoordinate.X, toExpand.CurrentCoordinate.Y + 1)),
                new Expansion(new List<Coordinate>(toExpand.PreviousCoordinates), new Coordinate(toExpand.CurrentCoordinate.X, toExpand.CurrentCoordinate.Y - 1)));

            expansions = expansions.OrderBy(e => e.PreviousCoordinates.Count).ToList();
        }
    }
    while (expansions.Count > 0);

    throw new Exception();
}

static Coordinate FindLocation(char[][] grid, char location)
{
    for (var y = 0; y < grid.Length; y++)
    {
        for (var x = 0; x < grid[y].Length; x++)
        {
            if (grid[y][x] == location)
            {
                return new Coordinate(x, y);
            }
        }
    }

    throw new Exception();
}

struct Coordinate(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public bool Equals(Coordinate c)
    {
        return c.X == X && c.Y == Y;
    }
}

struct Expansion(List<Coordinate> previousCoordinates, Coordinate currentCoordinate)
{
    public List<Coordinate> PreviousCoordinates { get; } = previousCoordinates;
    public Coordinate CurrentCoordinate { get; } = currentCoordinate;
}