namespace AOC2026.Utils;

public class DisjointSetForest
{
    public int[] sizes, parents;
    public bool[] hasCycle;

    public DisjointSetForest(int n)
    {
        sizes = new int[n];
        parents = new int[n];
        hasCycle = new bool[n];

        for (int i = 0; i < n; i++) MakeSet(i);
    }

    private void MakeSet(int u)
    {
        parents[u] = u;
        sizes[u] = 1;
    }

    public int FindSet(int u)
    {
        if (parents[u] == u) return u;
        else return parents[u] = FindSet(parents[u]);
    }

    public bool Unite(int x, int y)
    {
        int xRoot = FindSet(x), yRoot = FindSet(y);
        if (xRoot == yRoot)
        {
            hasCycle[xRoot] = true;
            return false;
        }

        if (sizes[xRoot] < sizes[yRoot]) (xRoot, yRoot) = (yRoot, xRoot);

        sizes[xRoot] += sizes[yRoot];
        hasCycle[xRoot] |= hasCycle[yRoot];
        parents[yRoot] = xRoot;

        return true;
    }
}
