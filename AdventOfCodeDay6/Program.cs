using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

class Programm
{
    static void Main()
    {
        void Part1()
        {
            var lines = File.ReadAllLines("input.txt");

            // Jede Zeile in Tokens zerlegen (Spalten)
            var rows = lines
                .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .ToList();

            // Anzahl Spalten = Anzahl Tokens in der ersten Zeile
            int numCols = rows[0].Length;

            //part1
            long total = 0;

            for (int col = 0; col < numCols; col++)
            {
                // Spalte zusammensetzen
                var column = rows.Select(r => r[col]).ToList();

                string op = column.Last();
                if (op != "+" && op != "*") continue;

                var numbers = column.Take(column.Count - 1)
                                    .Select(s => long.Parse(s))
                                    .ToList();

                long result = (op == "+")
                    ? numbers.Sum()
                    : numbers.Aggregate(1L, (acc, n) => acc * n);

                total += result;
            }
            Console.WriteLine($"Summe ist = {total}");
        }


        // Part 2: Cephalopod math
        void part2()
        {
            var lines = File.ReadAllLines("input.txt").ToList();
            int width = lines.Max(l => l.Length);
            int height = lines.Count;
            var grid = lines.Select(l => l.PadRight(width)).ToArray();

            bool IsSeparatorCol(int c) => grid.All(row => row[c] == ' ');

            // Blöcke finden
            var blocks = new List<(int start, int end)>();
            int col = 0;
            while (col < width)
            {
                while (col < width && IsSeparatorCol(col)) col++;
                if (col >= width) break;
                int start = col;
                while (col < width && !IsSeparatorCol(col)) col++;
                int end = col - 1;
                blocks.Add((start, end));
            }

            long total2 = 0;
            foreach (var block in blocks.AsEnumerable().Reverse())
            {
                // Operator unten
                char op = ' ';
                for (int c = block.start; c <= block.end; c++)
                {
                    char ch = grid[height - 1][c];
                    if (ch == '+' || ch == '*') { op = ch; break; }
                }
                if (op != '+' && op != '*') continue;

                // Zahlen spaltenweise zusammensetzen
                var numbers = new List<long>();
                for (int c = block.start; c <= block.end; c++)
                {
                    var digits = new List<char>();
                    for (int r = 0; r < height - 1; r++)
                    {
                        char ch = grid[r][c];
                        if (char.IsDigit(ch)) digits.Add(ch);
                    }
                    if (digits.Count > 0)
                        numbers.Add(long.Parse(new string(digits.ToArray())));
                }

                long result = (op == '+')
                    ? numbers.Sum()
                    : numbers.Aggregate(1L, (acc, n) => acc * n);

                total2 += result;
            }       
            Console.WriteLine($"cephalopods is = {total2}");
        }
        Part1();
        part2();
    }
}


