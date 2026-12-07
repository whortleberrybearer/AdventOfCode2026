var input = File.ReadAllLines("Input.txt");
var result = 0;

var lights = new Dictionary<int, List<int>>();

foreach (var line in input)
{
    var split = line.Split('-', ',').Select(s => int.Parse(s)).ToArray();

    if (!lights.TryGetValue(split[0], out var fromLinks))
    {
        fromLinks = new List<int>();

        lights.Add(split[0], fromLinks);
    }
    
    foreach (var toLight in split.Skip(1))
    {
        if (!lights.TryGetValue(toLight, out var toLinks))
        {
            toLinks = new List<int>();

            lights.Add(toLight, toLinks);
        }

        fromLinks.Add(toLight);
        toLinks.Add(split[0]);
    }
}

Console.WriteLine(result);