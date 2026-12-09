#!/usr/bin/env dotnet
#:include ../Core/Runner.cs
#:include ../Utils/DisjointSetForest.cs

using static PropertyDeducer.CellProperty;
using AOC2026.Utils;

static long SolvePart01(string[] input)
{
    char[][] grid = [.. input.Select(s => s.ToCharArray())];
    return TryGetMaximallyDeduced(grid, out var deduced) ? GetPrintingμs(deduced) : -1;
}

static long SolvePart02(string[] input)
{
    char[][] initial = [.. input.Select(s => s.ToCharArray())];
    if (!TryGetMaximallyDeduced(initial, out var grid)) return -1;

    int n = grid.Length, m = grid[0].Length;
    int totalTraces = n * m - grid.Sum(row => row.Count(c => c == '#'));

    int currNd = grid.Sum(row => row.Count(c => c == '.')), Nd = -1;
    while (currNd != Nd)
    {
        PropertyDeducer pd = new(grid);
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < m; x++)
            {
                if (grid[y][x] == '.')
                {
                    var replacements = DeduceReplacements(y, x, pd);
                    List<char> good = [];
                    foreach (char rep in replacements)
                        if (!ReplacementCreatesCycleOrImpossibilities(y, x, rep, grid, totalTraces)) good.Add(rep);

                    if (good.Count == 1) grid[y][x] = good[0];
                }
            }
        }

        Nd = currNd;
        currNd = grid.Sum(row => row.Count(c => c == '.'));
    }

    return GetPrintingμs(grid);
}

Runner.RunWithSplitInput(SolvePart01, SolvePart02);

static DisjointSetForest GetDSU(char[][] grid)
{
    int n = grid.Length, m = grid[0].Length;
    DisjointSetForest dsu = new(n * m);

    for (int y = 0; y < n; y++)
        for (int x = 0; x < m; x++)
        {
            char c = grid[y][x];
            if (c is '#' or '.') continue;

            if (c is '-' or 'F' or 'L' && x + 1 < m && grid[y][x + 1] is '-' or '7' or 'J')
                dsu.Unite(Equiv(y, x), Equiv(y, x + 1));

            if (c is '|' or 'F' or '7' && y + 1 < n && grid[y + 1][x] is '|' or 'L' or 'J')
                dsu.Unite(Equiv(y, x), Equiv(y + 1, x));
        }

    return dsu;

    int Equiv(int y, int x) => y * m + x;
}

static bool ReplacementCreatesCycleOrImpossibilities(int y, int x, char rep, char[][] grid, int totalTraces)
{
    int n = grid.Length, m = grid[0].Length;

    char prev = grid[y][x];
    grid[y][x] = rep;
    bool deduced = TryGetMaximallyDeduced(grid, out var modified);
    grid[y][x] = prev;

    if (!deduced) return true;

    var dsu = GetDSU(modified);
    for (int i = 0; i < dsu.parents.Length; i++)
        if (dsu.parents[i] == i && dsu.hasCycle[i] && dsu.sizes[i] < totalTraces)
            return true;

    return false;
}

static bool TryGetMaximallyDeduced(char[][] grid, out char[][] deduced)
{
    deduced = [.. grid.Select(row => row.ToArray())];
    int n = deduced.Length, m = deduced[0].Length;

    bool changed = true;
    while (changed)
    {
        changed = false;
        PropertyDeducer pd = new(deduced);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < m; x++)
                if (deduced[y][x] == '.')
                {
                    var replacements = DeduceReplacements(y, x, pd);
                    if (replacements.Count == 1) { deduced[y][x] = replacements[0]; changed = true; }
                    else if (replacements.Count == 0) return false;
                }
    }

    return true;
}

static List<char> DeduceReplacements(int y, int x, PropertyDeducer pd)
{
    var up = pd.GetCellProperties(y - 1, x);
    var down = pd.GetCellProperties(y + 1, x);
    var left = pd.GetCellProperties(y, x - 1);
    var right = pd.GetCellProperties(y, x + 1);

    List<char> replacements = [];

    if (up.HasAny(ConnectsBelow, NonDeducible)
        && down.HasAny(ConnectsAbove, NonDeducible)
        && !left.HasFlag(ConnectsRight)
        && !right.HasFlag(ConnectsLeft)) replacements.Add('|');

    if (!up.HasFlag(ConnectsBelow)
        && !down.HasFlag(ConnectsAbove)
        && left.HasAny(ConnectsRight, NonDeducible)
        && right.HasAny(ConnectsLeft, NonDeducible)) replacements.Add('-');

    if (!up.HasFlag(ConnectsBelow)
        && down.HasAny(ConnectsAbove, NonDeducible)
        && !left.HasFlag(ConnectsRight)
        && right.HasAny(ConnectsLeft, NonDeducible)) replacements.Add('F');

    if (!up.HasFlag(ConnectsBelow)
        && down.HasAny(ConnectsAbove, NonDeducible)
        && left.HasAny(ConnectsRight, NonDeducible)
        && !right.HasFlag(ConnectsLeft)) replacements.Add('7');

    if (up.HasAny(ConnectsBelow, NonDeducible)
        && !down.HasFlag(ConnectsAbove)
        && !left.HasFlag(ConnectsRight)
        && right.HasAny(ConnectsLeft, NonDeducible)) replacements.Add('L');

    if (up.HasAny(ConnectsBelow, NonDeducible)
        && !down.HasFlag(ConnectsAbove)
        && left.HasAny(ConnectsRight, NonDeducible)
        && !right.HasFlag(ConnectsLeft)) replacements.Add('J');

    return replacements;
}

static long GetPrintingμs(char[][] grid)
{
    Dictionary<char, int> baseμs = new()
    {
        ['|'] = 2,  // | is a vertical trace. It connects to the tiles above and below it
        ['-'] = 3,  // - is a horizontal trace. It connects to its left and right
        ['F'] = 5,  // F connects to the tile below it and the tile to the right.
        ['7'] = 7,  // 7 connects to the tile below it and the tile to the left
        ['L'] = 11, // L connects to the tile above it and the tile to the right
        ['J'] = 13  // J connects to the tile above it and the tile to the left
    };

    long resμs = 0L;
    for (int y = 0; y < grid.Length; y++)
        for (int x = 0; x < grid[0].Length; x++)
            if (grid[y][x] != '#' && grid[y][x] != '.')
                resμs += baseμs[grid[y][x]] * GetPositionFactor(y, x);

    return resμs;

    long GetPositionFactor(int y, int x) => 1 + y + (x * 1000L);
}

class PropertyDeducer(char[][] grid)
{
    private bool InBounds(int y, int x) => y >= 0 && y < grid.Length && x >= 0 && x < grid[0].Length;

    public CellProperty GetCellProperties(int y, int x)
    {
        if (!InBounds(y, x)) return IsOutOfBounds;

        return grid[y][x] switch
        {
            '|' => ConnectsAbove | ConnectsBelow,
            '-' => ConnectsRight | ConnectsLeft,
            'F' => ConnectsBelow | ConnectsRight,
            '7' => ConnectsBelow | ConnectsLeft,
            'L' => ConnectsAbove | ConnectsRight,
            'J' => ConnectsAbove | ConnectsLeft,
            '#' => IsAnObstruction,
            _ => NonDeducible
        };
    }

    [Flags]
    public enum CellProperty
    {
        None = 0,
        ConnectsAbove = 1 << 0,
        ConnectsBelow = 1 << 1,
        ConnectsLeft = 1 << 2,
        ConnectsRight = 1 << 3,
        IsAnObstruction = 1 << 4,
        IsOutOfBounds = 1 << 5,
        NonDeducible = 1 << 6,
    }
}

static class CellPropertyExtensions
{
    public static bool HasAny(this PropertyDeducer.CellProperty cell, params ReadOnlySpan<PropertyDeducer.CellProperty> flags)
    {
        foreach (var flag in flags) if ((cell & flag) != 0) return true;
        return false;
    }
}
