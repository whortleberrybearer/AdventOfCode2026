using System.Drawing;

var input = File.ReadAllLines("Input.txt");
var result = 0;

var grid = new char[input.Length][];

for (var y = 0; y < input.Length; y++)
{
    grid[y] = input[y].ToCharArray();
}

for (var y = 0;  y < grid.Length; y++)
{
    for (var x = 0; x < grid[y].Length; x++)
    {
        if (grid[y][x] == '.')
        {
            if (!CanGoUp(y, x))
            {
                if (!CanGoLeft(y, x))
                {
                    grid[y][x] = 'F';
                }
                else if (!CanGoRight(y, x))
                {
                    grid[y][x] = '7';
                }
            }
            else if (!CanGoDown(y, x))
            {
                if (!CanGoLeft(y, x))
                {
                    grid[y][x] = 'L';
                }
                else if (!CanGoRight(y, x))
                {
                    grid[y][x] = 'J';
                }
            }
        }
    }
}

for (var y = 0; y < grid.Length; y++)
{
    for (var x = 1; x < input[y].Length - 1; x++)
    {
        if (grid[y][x] == '.')
        {
            if (new[] { '-', 'F', 'L' }.Contains(grid[y][x - 1]) && new[] { '-', '7', 'J' }.Contains(grid[y][x + 1]))
            {
                grid[y][x] = '-';
            }
        }
    }
}

for (var x = 0; x < input[0].Length; x++) 
{
    for (var y = 1; y < grid.Length - 1; y++)
    {
        if (grid[y][x] == '.')
        {
            if (new[] { '|', 'F', '7' }.Contains(grid[y - 1][x]) && new[] { '|', 'L', 'J' }.Contains(grid[y + 1][x]))
            {
                grid[y][x] = '|';
            }
        }
    }
}

for (var y = 0; y < grid.Length; y++)
{
    for (var x = 0; x < grid[y].Length; x++)
    {
        Console.Write(grid[y][x]);
    }

    Console.WriteLine();
}

for (var y = 0; y < input.Length; y++)
{
    for (var x = 0; x < grid[y].Length; x++)
    {
        if (!new[] { '.', '#' }.Contains(grid[y][x]))
        {
            var factor = 1 + (y) + (x * 1000);

            result += factor * grid[y][x] switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
            };
        }
    }
}

Console.WriteLine(result);




bool CanGoUp(int y, int x)
{
    if (y -1 < 0)
    {
        return false;
    }
    else if (new[] { '#', 'L', 'J', '-' }.Contains(grid[y - 1][x]))
    {
        return false;
    }

    return true;
}

bool CanGoDown(int y, int x)
{
    if (y + 1 >= grid.Length)
    {
        return false;
    }
    else if (new[] { '#', 'F', '7', '-' }.Contains(grid[y + 1][x]))
    {
        return false;
    }

    return true;
}

bool CanGoLeft(int y, int x)
{
    if (x - 1 < 0)
    {
        return false;
    }
    else if (new[] { '#', 'J', '7', '|' }.Contains(grid[y][x - 1]))
    {
        return false;
    }

    return true;
}

bool CanGoRight(int y, int x)
{
    if (x + 1 >= grid[y].Length)
    {
        return false;
    }
    else if (new[] { '#', 'F', 'L', '|' }.Contains(grid[y][x + 1]))
    {
        return false;
    }

    return true;
}