var input = File.ReadAllLines("Input.txt");
var result = 0;

for (int y = 0; y < input.Length - 1; y++) 
{
    for (int x = 0; x < input[0].Length - 1; x++)
    {
        if (input[y][x] == '#')
        {
            for (int i = 1; i < input[0].Length - x; i++)
            {
                if (y + i >= input.Length)
                {
                    break;
                }

                if ((input[y + i][x + i] == '#') && (input[y + i][x] == '#') && (input[y][x + i] == '#'))
                {
                    result += 1;
                }
            }
        }
    }
}


Console.WriteLine(result);