#!/usr/bin/env dotnet
#:include ../Core/Runner.cs

static long SolvePart01(string input)
{
    var grids = GetGrids(input);

    int[] dx = [-1, 0, 1, 0];
    int[] dy = [0, 1, 0, -1];

    long res = 1L;
    Lock gate = new();

    Parallel.For(
        0,
        grids.Count,
        () => 1L,
        (i, _, localProd) =>
        {
            int totDist = 0;
            List<(int y, int x)> robotLocations = GetRobotLocations(grids[i]);
            foreach (var (y, x) in robotLocations) totDist += BFS(grids[i], y, x);
            return localProd * totDist;
        },
        localProd =>
        {
            lock (gate)
                res *= localProd;
        });

    return res;

    int BFS(List<List<char>> grid, int sy, int sx)
    {
        int n = grid.Count, m = grid[0].Count;

        Queue<(int, int)> queue = [];
        bool[,] visited = new bool[n, m];
        int[,] distance = new int[n, m];

        visited[sy, sx] = true;
        distance[sy, sx] = 0;
        queue.Enqueue((sy, sx));
        while (queue.Count != 0)
        {
            (int y, int x) = queue.Dequeue();
            if (grid[y][x] == 'S') return distance[y, x];
            for (int i = 0; i < 4; i++)
            {
                (int Y, int X) = (y + dy[i], x + dx[i]);
                if (InBounds(Y, X) && !visited[Y, X] && grid[Y][X] != '#')
                {
                    visited[Y, X] = true;
                    distance[Y, X] = 1 + distance[y, x];
                    queue.Enqueue((Y, X));
                }
            }
        }

        return -1;

        bool InBounds(int y, int x) => y >= 0 && y < n && x >= 0 && x < m;
    }
}

static long SolvePart02(string input)
{
    var grids = GetGrids(input);

    long totalProduct = 1L;
    Lock gate = new();

    Parallel.For(
        0, grids.Count,
        () => 1L,
        (i, _, localProduct) =>
        {
            int gcnt = grids[i].Sum(row => row.Count(c => c != '#'));
            return localProduct * (gcnt < 256 ? PackedSynchronizedMSBFS(grids[i], GetRobotLocations(grids[i])) : SynchornizedMSBFS(grids[i], GetRobotLocations(grids[i])));
        },
        localProduct => { lock (gate) totalProduct *= localProduct; });

    return totalProduct;

    int SynchornizedMSBFS(List<List<char>> grid, List<(int y, int x)> startLocations)
    {
        int[] dx = [-1, 0, 1, 0];
        int[] dy = [0, 1, 0, -1];

        int n = grid.Count, m = grid[0].Count;
        int nr = startLocations.Count;

        Dictionary<string, Dictionary<int, Queue<(int, int)>>> simQueue = [];
        Queue<string> stateOrder = [];
        HashSet<string> simVisited = [];
        Dictionary<string, int> instructionCount = [];

        string initialState = string.Join('|', startLocations.Select(pos => $"{pos.y},{pos.x}"));

        simQueue.Add(initialState, []);
        instructionCount.Add(initialState, 0);
        stateOrder.Enqueue(initialState);
        simVisited.Add(initialState);

        for (int i = 0; i < nr; i++)
        {
            simQueue[initialState].Add(i, []);
            simQueue[initialState][i].Enqueue(startLocations[i]);
        }

        while (stateOrder.Count > 0)
        {
            string currState = stateOrder.Dequeue();
            var positions = InterpretStateAndDequeue(currState);
            int currInstructions = instructionCount[currState];

            if (AllPositionsCorrespondToAShelter(positions)) return currInstructions;

            for (int i = 0; i < 4; i++)
            {
                Dictionary<int, (int Y, int X)> newPositions = positions.ToDictionary(
                    kvp => kvp.Key,
                    kvp =>
                    {
                        (int Y, int X) = kvp.Value + (dy[i], dx[i]);
                        return (InBounds(Y, X) && grid[Y][X] != '#') ? (Y, X) : kvp.Value;
                    });

                string nextState = WrapIntoStateRepresentation(newPositions);
                if (simVisited.Add(nextState))
                    InterpretStateAndEnqueue(nextState, newPositions, currInstructions + 1);
            }
        }

        return 0;

        void InterpretStateAndEnqueue(string state, Dictionary<int, (int Y, int X)> nextPositions, int steps)
        {
            simQueue[state] = [];
            foreach (var (robot, pos) in nextPositions)
            {
                simQueue[state][robot] = [];
                simQueue[state][robot].Enqueue(pos);
            }

            instructionCount[state] = steps;
            stateOrder.Enqueue(state);
        }

        Dictionary<int, (int y, int x)> InterpretStateAndDequeue(string state)
        {
            var result = simQueue[state].ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Dequeue());
            simQueue.Remove(state);
            return result;
        }

        string WrapIntoStateRepresentation(Dictionary<int, (int y, int x)> positions)
            => string.Join('|', positions.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Value.y},{kvp.Value.x}"));

        bool AllPositionsCorrespondToAShelter(Dictionary<int, (int y, int x)> positions) => positions.Values.All(pair => grid[pair.y][pair.x] == 'S');
        bool InBounds(int y, int x) => y >= 0 && y < n && x >= 0 && x < m;
    }

    int PackedSynchronizedMSBFS(List<List<char>> grid, List<(int y, int x)> startLocations)
    {
        int n = grid.Count, m = grid[0].Count;

        int[,] ids = new int[n, m];
        List<(int y, int x)> coordinates = [];

        int gcnt = 0;
        BitBoard shelters = default;
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < m; x++)
            {
                if (grid[y][x] == '#')
                {
                    ids[y, x] = -1;
                    continue;
                }

                ids[y, x] = gcnt++;
                coordinates.Add((y, x));

                if (grid[y][x] == 'S') shelters = shelters.GetWithSetBit(ids[y, x]);
            }
        }

        int[] dx = [-1, 0, 1, 0];
        int[] dy = [0, 1, 0, -1];

        int[,] neighbours = new int[gcnt, 4];
        for (int id = 0; id < gcnt; id++)
        {
            var (y, x) = coordinates[id];
            for (int i = 0; i < 4; i++)
            {
                var (Y, X) = (y, x) + (dy[i], dx[i]);
                neighbours[id, i] = InBounds(Y, X) ? ids[Y, X] : id;
            }
        }

        BitBoard currPositions = default;
        foreach (var (y, x) in startLocations)
            currPositions = currPositions.GetWithSetBit(ids[y, x]);

        Queue<(BitBoard state, int steps)> queue = [];
        HashSet<BitBoard> visited = [currPositions];
        queue.Enqueue((currPositions, 0));
        while (queue.Count > 0)
        {
            var (positions, steps) = queue.Dequeue();
            if ((positions.Low & ~shelters.Low) == 0 && (positions.High & ~shelters.High) == 0) return steps;

            for (int i = 0; i < 4; i++)
            {
                BitBoard next = default;
                for (int id = 0; id < gcnt; id++)
                    if (positions.IsSet(id))
                        next = next.GetWithSetBit(neighbours[id, i]);

                if (visited.Add(next))
                    queue.Enqueue((next, 1 + steps));
            }
        }

        return 0;

        bool InBounds(int y, int x) => y >= 0 && y < n && x >= 0 && x < m && grid[y][x] != '#';
    }
}

static List<List<List<char>>> GetGrids(string input)
{
    List<List<List<char>>> grids = [];
    List<List<char>> currGrid = [];
    foreach (string line in input.Split(["\r\n", "\r", "\n"], StringSplitOptions.None))
    {
        if (string.IsNullOrWhiteSpace(line) && currGrid.Count > 0) { grids.Add(currGrid); currGrid = []; }
        else currGrid.Add([.. line]);
    }

    if (currGrid.Count > 0) grids.Add(currGrid);

    return grids;
}

static List<(int, int)> GetRobotLocations(List<List<char>> grid)
{
    int n = grid.Count, m = grid[0].Count;

    List<(int y, int x)> robotLocations = [];
    for (int y = 0; y < n; y++)
        for (int x = 0; x < m; x++)
            if (grid[y][x] == '@') robotLocations.Add((y, x));

    return robotLocations;
}

Runner.RunWithUnmodifiedInput(SolvePart01, SolvePart02);

readonly record struct BitBoard(UInt128 Low, UInt128 High)
{
    public bool IsSet(int id) => id < 128
        ? (Low & (UInt128.One << id)) != 0
        : (High & (UInt128.One << (id - 128))) != 0;

    public BitBoard GetWithSetBit(int id) => id < 128
        ? this with { Low = Low | (UInt128.One << id) }
        : this with { High = High | (UInt128.One << (id - 128)) };
}

static class TupleExtensions
{
    extension((int a, int b))
    {
        public static (int, int) operator +((int a, int b) left, (int a, int b) right)
            => (left.a + right.a, left.b + right.b);
    }
}
