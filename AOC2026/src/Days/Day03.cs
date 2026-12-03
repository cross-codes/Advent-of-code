#!/usr/bin/env dotnet
#:include ../Core/Runner.cs

static int SolvePart01(string[] grid)
{
    int n = grid.Length, m = grid[0].Length;

    int cnt = 0;
    for (int y = 0; y < n; y++)
        for (int x = 0; x < m; x++)
            if (grid[y][x] == '#')
                for (int d = 1; y + d < n && x + d < m; d++)
                    if (grid[y + d][x + d] == '#' && grid[y + d][x] == '#' && grid[y][x + d] == '#') cnt += 1;

    return cnt;
}

static int SolvePart02(string[] grid)
{
    int n = grid.Length, m = grid[0].Length;
    int cnt = 0;

    for (int y = 0; y < n; y++)
        for (int x = 0; x < m; x++)
            if (grid[y][x] == '#')
                for (int dy = 0; y + dy < n; dy++)
                    for (int dx = 1; x + dx < m; dx++)
                        if (grid[y + dy][x + dx] == '#')
                            if (y + dy + dx < n && x + dx - dy >= 0 && grid[y + dy + dx][x + dx - dy] == '#' && y + dx < n && x - dy >= 0 && grid[y + dx][x - dy] == '#') cnt += 1;

    return cnt;
}

Runner.RunWithSplitInput(SolvePart01, SolvePart02);
