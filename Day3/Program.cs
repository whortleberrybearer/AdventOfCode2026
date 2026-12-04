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

                for (int j = 0; j < input.Length - y; j++)
                {
                    if ((x - j < 0) || (y + i + j >= input.Length) || (x + i - j < 0))
                    {
                        break;
                    }

                    if ((input[y + j][x + i] == '#') && (input[y + i][x - j] == '#') && (input[y + i + j][x + i - j] == '#'))
                    {
                        result += 1;
                    }
                }
            }
        }
    }
}


Console.WriteLine(result);