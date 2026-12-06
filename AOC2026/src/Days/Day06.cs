#!/usr/bin/env dotnet
#:include ../Core/Runner.cs
#:package MathNet.Numerics@*

using System.Diagnostics;
using MathNet.Numerics.LinearAlgebra;

static int SolvePart01(string[] input)
{
    Dictionary<int, HashSet<int>> G = [];
    foreach (string line in input)
    {
        string[] parts = line.Split('-');
        int u = int.Parse(parts[0]);
        if (!G.TryGetValue(u, out var setU)) G[u] = setU = [];

        foreach (int v in parts[1].Split(',').Select(int.Parse))
        {
            setU.Add(v);
            if (!G.TryGetValue(v, out var setV)) G[v] = setV = [];
            setV.Add(u);
        }
    }

    while (!OneLayerLeft())
    {
        List<int> toRemove = [];
        foreach (int u in G.Keys) if (G[u].Count != 4) toRemove.Add(u);

        foreach (int u in toRemove)
        {
            G.Remove(u);
            foreach (int v in G.Keys) G[v].Remove(u);
        }
    }

    foreach (int u in G.Keys) if (G[u].Count == 4) return u;

    throw new UnreachableException();

    bool OneLayerLeft()
    {
        int cnt = 0;
        foreach (int u in G.Keys) if (G[u].Count == 4) cnt += 1;
        return cnt == 1;
    }
}

static (double, double) SolvePart02(string[] input)
{
    Dictionary<int, HashSet<int>> G = [];
    foreach (string line in input)
    {
        string[] parts = line.Split('-');
        int u = int.Parse(parts[0]);
        if (!G.TryGetValue(u, out var setU)) G[u] = setU = [];

        foreach (int v in parts[1].Split(',').Select(int.Parse))
        {
            setU.Add(v);
            if (!G.TryGetValue(v, out var setV)) G[v] = setV = [];
            setV.Add(u);
        }
    }

    int n = (int)Math.Sqrt(G.Count);
    int[,] lighting = new int[n, n];
    HashSet<int> visited = [];

    int st = G.Keys.First(u => G[u].Count == 2);
    lighting[0, 0] = st;
    visited.Add(st);

    for (int x = 1; x < n; x++)
    {
        int tgtD = (x == n - 1) ? 2 : 3;
        st = G[st].First(v => !visited.Contains(v) && G[v].Count == tgtD);
        lighting[0, x] = st;
        visited.Add(st);
    }

    for (int y = 1; y < n; y++)
    {
        for (int x = 0; x < n; x++)
        {
            int above = lighting[y - 1, x];
            int curr = G[above].First(v => !visited.Contains(v));
            lighting[y, x] = curr;
            visited.Add(curr);
        }
    }

    (int y, int x) c1 = GetCoordinatesOf(1);
    (int y, int x) c2 = GetCoordinatesOf(2);
    (int y, int x) c3 = GetCoordinatesOf(3);

    (double a, double b, double tx, double c, double d, double ty) = GetAffineTransformCoefficients((c1.x, c1.y, 47, 30), (c2.x, c2.y, 29, 59), (c3.x, c3.y, 56, 35));

    (int y, int x) old = GetCoordinatesOf(2026);

    return (a * old.x + b * old.y + tx, c * old.x + d * old.y + ty);

    (int, int) GetCoordinatesOf(int u)
    {
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                if (lighting[y, x] == u) return (y, x);

        return (-1, -1);
    }

    // X = ax + by + tx
    // Y = cx + dy + ty
    // (a, c) -> (X, Y) delta for horizontal
    // (b, d) -> (X, Y) delta for vertical
    (double, double, double, double, double, double) GetAffineTransformCoefficients((int x, int y, double rx, double ry) p1, (int x, int y, double rx, double ry) p2, (int x, int y, double rx, double ry) p3)
    {
        var A = Matrix<double>.Build.DenseOfArray(new double[,]{
            {p1.x, p1.y, 1},
            {p2.x, p2.y, 1},
            {p3.x, p3.y, 1}
        });

        var kx = A.Solve(Vector<double>.Build.Dense([p1.rx, p2.rx, p3.rx]));
        var ky = A.Solve(Vector<double>.Build.Dense([p1.ry, p2.ry, p3.ry]));

        return (kx[0], kx[1], kx[2], ky[0], ky[1], ky[2]);
    }
}

Runner.RunWithSplitInput(SolvePart01, SolvePart02);
