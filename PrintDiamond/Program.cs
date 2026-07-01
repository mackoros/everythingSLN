using System;
using System.Text;

class Program
{
    static void PrintDiamond(int N)
    {
        int half = N / 2;
        for (var i = -half; i <= half; i++)
        {
            int offset = half - Math.Abs(i);
            var line = new StringBuilder();
            line.Append(' ', N);
            line[half - offset] = 'X';
            line[half + offset] = 'X';
            Console.WriteLine(line);
        }
    }

    static void Main()
    {
        int N;
        do
        {
            Console.Write("Введите N: ");
        }
        while (!int.TryParse(Console.ReadLine(), out N) || N < 1 || N % 2 == 0);

        PrintDiamond(N);
    }
}