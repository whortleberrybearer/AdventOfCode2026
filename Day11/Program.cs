using System.Text.RegularExpressions;

var input = File.ReadAllLines("Input.txt");
var result = 0L;

var pattern = new Regex(@"
        ^\s*(?<target>\w+)\s*=\s*
        (?<left>-?\w+)\s*
        (?<op>[-+*/])\s*
        (?<right>-?\w+)
        (?:\s+if\s+
            (?<condVar>\w+)\s*
            (?<cmp><=|>=|==|!=|<|>)\s*
            (?<condVal>-?\d+)
        )?\s*$",
    RegexOptions.IgnorePatternWhitespace);
var acc = 2026L;

foreach (var line in input)
{
    var m = pattern.Match(line);
    var sum = 0L;

    if (m.Groups["left"].Value == "acc")
    {
        var right = long.Parse(m.Groups["right"].Value);

        if (m.Groups["op"].Value == "+")
        {
            sum = acc + right;
        }
        else
        {
            sum = acc - right;
        }
    }
    else
    {
        var left = long.Parse(m.Groups["left"].Value);

        if (m.Groups["op"].Value == "+")
        {
            sum = left + acc;
        }
        else
        {
            sum = left - acc;
        }
    }

    if (line.Contains(" if "))
    {
        var condVal = long.Parse(m.Groups["condVal"].Value);

        if (m.Groups["cmp"].Value == ">")
        {
            if (acc > condVal)
            {
                acc = sum;
            }
        }
        else
        {
            if (acc < condVal)
            {
                acc = sum;
            }
        }
    }
    else
    {
        acc = sum;
    }
}

result = acc;

Console.WriteLine(result);