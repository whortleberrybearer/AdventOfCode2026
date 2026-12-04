var input = File.ReadAllLines("Input.txt")[0];

var result = 0;

var colours = "roygbv";

var currentIndex = 0;

////for (var i = 0; i < input.Length; i++)
////{
////    var nextIndex = colours.IndexOf(input[i]);

////    var steps = (nextIndex - currentIndex + colours.Length) % colours.Length;

////    if (steps == 0)
////    {
////        steps = colours.Length;
////    }

////    result += steps;

////    currentIndex = nextIndex;
////}
///

var groupedInput = input.GroupBy(i => i).ToDictionary(g => g.Key, g => g.ToArray());
var previousIndex = colours.Length;

result += groupedInput['r'].Length * colours.Length;

for (var i = colours.Length - 1; i > 0; i--)
{
    if (groupedInput.TryGetValue(colours[i], out var instances))
    {
        result += (i - previousIndex) + colours.Length;
        result += (instances.Length - 1) * colours.Length;

        previousIndex = i;
    }
}

Console.WriteLine(result);