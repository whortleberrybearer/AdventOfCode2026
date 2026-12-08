using System.Text.RegularExpressions;

var input = File.ReadAllLines("Input.txt");

var result = FindLocation(input, "SHOVEL", new Dictionary<string, (int, int)>());

(int, int) FindLocation(string[] lines, string find, Dictionary<string, (int, int)> items)
{
    var line = input.First(i => i.StartsWith(find + " "));

    if (line.Contains(" is at "))
    {
        Match match = Regex.Match(line, @"(?<item>\w+) is at (?<x>\d+),(?<y>\d+)");

        var location = (int.Parse(match.Groups["x"].Value), int.Parse(match.Groups["y"].Value));

        Console.WriteLine($"{match.Groups["item"].Value} = {location.Item1},{location.Item2}");

        return items[match.Groups["item"].Value] = location;
    }
    else if (line.Contains(" is between "))
    {
        Match match = Regex.Match(line, @"^(?<item>\w+)\s+is\s+between\s+(?<fromItem>\w+)\s+and\s+(?<toItem>\w+)$");

        if (!items.TryGetValue(match.Groups["fromItem"].Value, out var from))
        {
            from = FindLocation(lines, match.Groups["fromItem"].Value, items);
        }

        if (!items.TryGetValue(match.Groups["toItem"].Value, out var to))
        {
            to = FindLocation(lines, match.Groups["toItem"].Value, items);
        }

        var location = ((from.Item1 + to.Item1) / 2, (from.Item2 + to.Item2) / 2);

        Console.WriteLine($"{match.Groups["item"].Value} = {location.Item1},{location.Item2}");

        return items[match.Groups["item"].Value] = location;
    }
    else if (line.Contains(" is "))
    {
        Match match = Regex.Match(line, @"^(?<item>\w+)\s+is\s+(?<x>[+-]?\d+)\s*,\s*(?<y>[+-]?\d+)\s+from\s+(?<origin>\w+)$");

        if (!items.TryGetValue(match.Groups["origin"].Value, out var origin))
        {
            origin = FindLocation(lines, match.Groups["origin"].Value, items);
        }

        var location = (origin.Item1 + int.Parse(match.Groups["x"].Value), origin.Item2 + int.Parse(match.Groups["y"].Value));

        Console.WriteLine($"{match.Groups["item"].Value} = {location.Item1},{location.Item2}");

        return items[match.Groups["item"].Value] = location;
    }

    throw new Exception();
}

Console.WriteLine(result);