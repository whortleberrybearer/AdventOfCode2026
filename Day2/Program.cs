var input = File.ReadAllLines("Input.txt")[0];

var result = 0;

var colours = "roygbv";

var currentIndex = 0;

for (var i = 0; i < input.Length; i++)
{
    var nextIndex = colours.IndexOf(input[i]);

    var steps = (nextIndex - currentIndex + colours.Length) % colours.Length;

    if (steps == 0)
    {
        steps = colours.Length;
    }

    result += steps;

    currentIndex = nextIndex;
}


Console.WriteLine(result);