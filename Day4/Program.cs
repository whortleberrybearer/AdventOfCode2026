var input = File.ReadAllLines("Input.txt");
var result = 0;

var groups = input.GroupBy(i => i).ToArray();

foreach (var group in groups)
{
    var distinct = group.Key.Distinct();

    if ((distinct.Count() == 1) || (distinct.Count() == 2 && distinct.Contains('?')))
    {
        Console.WriteLine($"{group.Key} = x * {group.Count()}");

        result += 1 * group.Count();
    }
}



Console.WriteLine(result);