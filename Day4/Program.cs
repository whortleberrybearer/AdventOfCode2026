var input = File.ReadAllLines("Input.txt");
var result = 0;

var colours = "roygbv".ToArray();
var groups = input.GroupBy(i => i).ToArray();

foreach (var group in groups)
{
    for (var i = 1; i <= group.Key.Length; i++)
    {
        var parts = new List<string>();

        while ((parts.Count * i) < group.Key.Length)
        {
            // Overflow at the end
            //var part = group.Key.Substring(parts.Count * i, i);
            var part = string.Concat(group.Key.Skip(parts.Count * i).Take(i));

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
            Console.WriteLine($"{group.Key} = {i} * {group.Count()}");
            result += i * group.Count();
            break;
        }
        else
        {
            var f = 0;
        }
    }






    //var distinct = group.Key.Distinct();

    //if ((distinct.Count() == 1) || (distinct.Count() == 2 && distinct.Contains('?')))
    //{
    //    Console.WriteLine($"{group.Key} = x * {group.Count()}");

    //    result += 1 * group.Count();

    //    continue;
    //}


    //var sequences = new List<string>() { "" };

    //for (var i = 0; i < group.Key.Length; i++)
    //{
    //    var c = group.Key[i];

    //    if (c == '?')
    //    {
    //        sequences = sequences.SelectMany(s => colours.Select(c => s + c)).ToList();
    //    }
    //    else
    //    {
    //        sequences = sequences.Select(s => s + c).ToList();
    //    }

    //    foreach (var sequence in sequences)
    //    {

    //        var repeat = group.Key.Length / sequence.Length;
    //        var newSequence = string.Concat(Enumerable.Repeat(sequence, repeat + 1));

    //        var valid = true;

    //        for (var j = i + 1; j < group.Key.Length; j++)
    //        {
    //            if ((group.Key[j] != '?') && (group.Key[j] != newSequence[j]))
    //            {
    //                valid = false;
    //                break;
    //            }
    //        }

    //        if (valid)
    //        {
    //            Console.WriteLine($"{group.Key} = {sequence} * {group.Count()}");

    //            result += sequence.Length * group.Count();

    //            i = group.Key.Length;
    //            break;
    //        }
    //    }
    //}
}

Console.WriteLine(result);