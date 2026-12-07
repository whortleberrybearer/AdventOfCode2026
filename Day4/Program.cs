var input = File.ReadAllLines("Input.txt");
var result = 0;

var key = string.Concat(input);

for (var i = 1; i <= key.Length; i++)
{
    var parts = new List<string>();

    while ((parts.Count * i) < key.Length)
    {
        var part = string.Concat(key.Skip(parts.Count * i).Take(i));

        parts.Add(part.PadRight(i, '?'));
    }

    var valid = true;
    for (var x = 0; x < i; x++)
    {
        var distinct = parts.Select(p => p[x]).Distinct().ToArray();

        if ((distinct.Length > 2) || (distinct.Length == 2 && !distinct.Contains('?')))
        {
            valid = false;
            break;
        }
    }

    if (valid)
    {
        result += i;
        break;
    }
}

Console.WriteLine(result);