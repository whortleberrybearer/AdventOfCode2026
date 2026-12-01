var input = File.ReadAllLines("Input.txt").Select(l => int.Parse(l)).ToArray();

var grouped = input.GroupBy(i => i).OrderByDescending(g => g.Count()).ToArray();

var result = grouped[0].Key * grouped[1].Key * grouped[2].Key;

Console.WriteLine(result);