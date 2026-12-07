var input = string.Concat(File.ReadAllLines("Input.txt")).Replace("[", string.Empty).Replace("]", string.Empty).Split(' ');
var result = 0;

var options = new List<string[]>();

for (int i = 0; i < input.Length; i++)
{
    for (int j = 0; j < input.Length; j++)
    {
        for (int k = 0; k < input.Length; k++)
        {
            options.Add(new string[] { input[i], input[j], input[k] });
        }
    }
}

var combinations = new Dictionary<string, string[]>();

foreach (var option in options)
{
    var total = "0";

    for (int i = 0; i < option.Length; i++)
    {
        if (int.TryParse(option[i], out var number))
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
        else if (option[i].StartsWith("*"))
        {
            if (total != "0")
            {
                var multiplier = int.Parse(option[i].Replace("*", string.Empty));

                total = (int.Parse(total) * multiplier).ToString();
            }
        }
        else if (option[i].StartsWith("/"))
        {
            if (total != "0")
            {
                var divisor = int.Parse(option[i].Replace("/", string.Empty));

                total = (int.Parse(total) / divisor).ToString();
            }
        }
        else if (option[i].Contains("->"))
        {
            var split = option[i].Split("->");

            total = total.Replace(split[0], split[1]);
        }
        else if (option[i].Equals("oct"))
        {
            total = Convert.ToString(int.Parse(total), 8);
        }
        else if (option[i].Equals("bksp"))
        {
            total = total.Substring(0, total.Length - 1);

            if (total == string.Empty)
            {
                total = "0";
            }
        }
    }

    combinations[total] = option;
}

result = combinations.Keys.Sum(k => int.Parse(k));

Console.WriteLine(result);