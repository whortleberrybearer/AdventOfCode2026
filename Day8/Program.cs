var input = File.ReadAllLines("Input.txt");
var seed = input[0].Replace("Seed: ", string.Empty);
var start = int.Parse(input[1].Replace("Password start: ", string.Empty));
var length = int.Parse(input[2].Replace("Password length: ", string.Empty));

var password = seed;

for (var step = 1; password.Length < start + length; step++)
{
    password += string.Concat(password.Substring(step - 1, step).Reverse());

    Console.WriteLine($"Step {step}: {password}");
}

var result = password.Substring(start - 1, length);

Console.WriteLine();
Console.WriteLine(result);