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

do
{
    var corners = lights.Where(o => o.Value.Count == 2).ToArray();

    foreach (var corner in corners)
    {
        lights.Remove(corner.Key);

        foreach (var link in corner.Value)
        {
            lights[link].Remove(corner.Key);

            if (lights[link].Count == 1)
            {
                var sss = 0;
            }
        }
    }
}
while (lights.Count > 5);

result = lights.OrderBy(l => l.Value.Count).Last().Key;

Console.WriteLine(result);