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


    var sequences = new List<string>() { "" };

    for (var x = 0; x < group.Key.Length; x++)
    {
        var c = group.Key[x];

        if (c == '?')
        {
            sequences = sequences.SelectMany(s => colours.Select(c => s + c)).ToList();
        }
        else
        {
            sequences = sequences.Select(s => s + c).ToList();
        }

        foreach (var sequence in sequences)
        {

            var repeat = group.Key.Length / sequence.Length;
            var newSequence = string.Concat(Enumerable.Repeat(sequence, repeat + 1));

            var valid = true;

            for (var i = x + 1; i < group.Key.Length; i++)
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

                x = group.Key.Length;
                break;
            }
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