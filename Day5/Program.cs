var input = string.Concat(File.ReadAllLines("Input.txt")).Replace("[", string.Empty).Replace("]", string.Empty).Split(' ');
var result = 0;

var combinations = new List<string>() { "0" };
var newCombinations = new Queue<string>();
newCombinations.Enqueue("0");

while (newCombinations.Any())
{
    var combination = newCombinations.Dequeue();

    foreach (var button in input)
    {
        var newCombination = PressButton(button, combination);

        if (newCombination.Length > 4)
        {
            continue;
        }

        if (!combinations.Contains(newCombination))
        {
            combinations.Add(newCombination);

            newCombinations.Enqueue(newCombination);
        }
    }
}

result = combinations.Sum(c => int.Parse(c));

Console.WriteLine(result);

static string PressButton(string button, string total)
{
    if (int.TryParse(button, out var number))
    {
        if (total == "0")
        {
            total = number.ToString();
        }
        else
        {
            total += number.ToString();
        }
    }
    else if (button.StartsWith("*"))
    {
        if (total != "0")
        {
            var multiplier = int.Parse(button.Replace("*", string.Empty));

            total = (int.Parse(total) * multiplier).ToString();
        }
    }
    else if (button.StartsWith("/"))
    {
        if (total != "0")
        {
            var divisor = int.Parse(button.Replace("/", string.Empty));

            total = (int.Parse(total) / divisor).ToString();
        }
    }
    else if (button.Contains("->"))
    {
        var split = button.Split("->");

        total = total.Replace(split[0], split[1]);
    }
    else if (button.Equals("oct"))
    {
        total = Convert.ToString(int.Parse(total), 8);
    }
    else if (button.Equals("bksp"))
    {
        total = total.Substring(0, total.Length - 1);

        if (total == string.Empty)
        {
            total = "0";
        }
    }

    return total;
}