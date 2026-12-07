var input = File.ReadAllLines("Input.txt");
var result = 0;

var colours = "roygbv".ToArray();
var groups = input.GroupBy(i => i).ToArray();

foreach (var group in groups)
{
    var distinct = group.Key.Distinct();

    if ((distinct.Count() == 1) || (distinct.Count() == 2 && distinct.Contains('?')))
    {
        Console.WriteLine($"{group.Key} = x * {group.Count()}");

        result += 1 * group.Count();

        continue;
    }


    var sequences = colours.Select(c => c.ToString()).ToList();

    for (var x = 1; x < group.Key.Length; x++)
    {
        var sequence = group.Key.Substring(0, x);

        var repeat = group.Key.Length / sequence.Length;
        var newSequence = string.Concat(Enumerable.Repeat(sequence, repeat + 1));

        var valid = true;

        for (var i = x; i < group.Key.Length; i++)
        {
            if ((group.Key[i] != '?') && (group.Key[i] != newSequence[i]))
            {
                valid = false;
                break;
            }
        }

        if (valid)
        {
            Console.WriteLine($"{group.Key} = {sequence} * {group.Count()}");

            result += sequence.Length * group.Count();

            break;
        }
    }
}

Console.WriteLine(result);


static string ReplaceAt(string input, int index, char newChar)
{
    var chars = input.ToCharArray();
    chars[index] = newChar;

    return new string(chars);
}





////foreach (var sequence in sequences.ToArray())
////{
////    var repeat = group.Key.Length / sequence.Length;
////    var newSequence = string.Concat(Enumerable.Repeat(sequence, repeat));
////    var valid = true;

////    for (var i = 0; i < group.Key.Length; i++)
////    {
////        if ((group.Key[i] != '?') && (group.Key[i] != newSequence[i]))
////        {
////            valid = false;
////            break;
////        }
////    }

////    if (!valid)
////    {
////        sequences.Remove(sequence);
////        continue;
////    }
////    ;

////    var index = group.Key.IndexOf('?', sequence.Length);

////    sequences.AddRange(colours.Select(c => ReplaceAt(sequence, index, c)));
////}