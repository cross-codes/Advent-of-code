#!/usr/bin/env dotnet
#:include ../Core/Runner.cs

using static Direction;
using static Movement;
using System.Diagnostics;
using System.Text.RegularExpressions;

static long SolvePart01(string input)
{
    var rooms = GetRoomGrids();

    List<Dictionary<char, Dictionary<Movement, long>>> roomToShortestPathsForExpansion = [];
    for (int i = 0; i <= 10; i++)
    {
        Dictionary<char, Dictionary<Movement, long>> roomToShortestMundanePaths = [];
        foreach (var (roomName, (rec, @base)) in rooms)
        {
            var shortestPaths = i switch
            {
                0 => DeduceShortestMundaneMovements(@base),
                _ => DeduceShortestMovementsForLayer(i, rec)
            };
            roomToShortestMundanePaths.Add(roomName, shortestPaths);
        }
        roomToShortestPathsForExpansion.Add(roomToShortestMundanePaths);
    }

    return roomToShortestPathsForExpansion[9]['T'][LeftToRight];

    Dictionary<Movement, long> DeduceShortestMovementsForLayer(int layer, List<List<char>> grid)
    {
        int n = grid.Count, m = grid[0].Count;

        (int, int, Direction) up = (0, m >>> 1, Up), down = (n - 1, m >>> 1, Down);
        (int, int, Direction) left = (n >>> 1, 0, Left), right = (n >>> 1, m - 1, Right);

        return new()
        {
            [UpToDown] = BFS(up, down),
            [UpToLeft] = BFS(up, left),
            [UpToRight] = BFS(up, right),
            [DownToUp] = BFS(down, up),
            [DownToLeft] = BFS(down, left),
            [DownToRight] = BFS(down, right),
            [LeftToUp] = BFS(left, up),
            [LeftToDown] = BFS(left, down),
            [LeftToRight] = BFS(left, right),
            [RightToUp] = BFS(right, up),
            [RightToDown] = BFS(right, down),
            [RightToLeft] = BFS(right, left),
            [UpToUp] = 0L,
            [LeftToLeft] = 0L,
            [RightToRight] = 0L,
            [DownToDown] = 0L
        };

        long BFS((int y, int x, Direction direction) start, (int y, int x, Direction direction) target)
        {
            Queue<(int, int, Direction)> queue = [];
            bool[,,] visited = new bool[n, m, 4];
            long[,,] distance = new long[n, m, 4];

            visited[start.y, start.x, (int)start.direction] = true;
            distance[start.y, start.x, (int)start.direction] = 0L;
            queue.Enqueue(start);
            while (queue.Count != 0)
            {
                (int y, int x, Direction direction) curr = queue.Dequeue();
                foreach (var nxt in PossibleNextFrom(curr))
                {
                    if (InBounds(nxt.y, nxt.x) && !visited[nxt.y, nxt.x, (int)nxt.direction])
                    {
                        long innerDistance = 1L;
                        if ((nxt.y, nxt.x) == (curr.y, curr.x))
                        {
                            Movement expectedMovement = GetMovement(curr.direction, nxt.direction);
                            innerDistance = roomToShortestPathsForExpansion[layer - 1][grid[curr.y][curr.x]][expectedMovement];
                        }
                        if (innerDistance != long.MaxValue)
                        {
                            visited[nxt.y, nxt.x, (int)nxt.direction] = true;
                            distance[nxt.y, nxt.x, (int)nxt.direction] = innerDistance + distance[curr.y, curr.x, (int)curr.direction];
                            queue.Enqueue((nxt.y, nxt.x, nxt.direction));
                            if ((nxt.y, nxt.x, nxt.direction) == (target.y, target.x, target.direction)) return distance[nxt.y, nxt.x, (int)nxt.direction];
                        }
                    }
                }
            }

            return long.MaxValue;

            bool InBounds(int y, int x) => y >= 0 && y < n && x >= 0 && x < m;

            List<(int y, int x, Direction direction)> PossibleNextFrom((int y, int x, Direction direction) current)
            {
                var (y, x, dir) = current;

                var neighbor = dir switch
                {
                    Up => (y - 1, x, Down),
                    Down => (y + 1, x, Up),
                    Left => (y, x - 1, Right),
                    Right => (y, x + 1, Left),
                    _ => throw new UnreachableException()
                };

                var results = new List<(int Y, int X, Direction direction)>(4) { neighbor };

                foreach (Direction nextDir in Enum.GetValues<Direction>())
                    if (nextDir != dir) results.Add((y, x, nextDir));

                return results;
            }
        }
    }

    Dictionary<Movement, long> DeduceShortestMundaneMovements(List<List<char>> grid)
    {
        int n = grid.Count, m = grid[0].Count;
        int[] dx = [-1, 0, 1, 0];
        int[] dy = [0, 1, 0, -1];

        (int, int) up = (0, m >>> 1), down = (n - 1, m >>> 1);
        (int, int) left = (n >>> 1, 0), right = (n >>> 1, m - 1);
        return new()
        {
            [UpToDown] = BFS(up, down),
            [UpToLeft] = BFS(up, left),
            [UpToRight] = BFS(up, right),
            [DownToUp] = BFS(down, up),
            [DownToLeft] = BFS(down, left),
            [DownToRight] = BFS(down, right),
            [LeftToUp] = BFS(left, up),
            [LeftToDown] = BFS(left, down),
            [LeftToRight] = BFS(left, right),
            [RightToUp] = BFS(right, up),
            [RightToDown] = BFS(right, down),
            [RightToLeft] = BFS(right, left),
            [UpToUp] = 0L,
            [LeftToLeft] = 0L,
            [RightToRight] = 0L,
            [DownToDown] = 0L
        };

        long BFS((int y, int x) start, (int y, int x) target)
        {
            Queue<(int, int)> queue = [];
            bool[,] visited = new bool[n, m];
            long[,] distance = new long[n, m];

            visited[start.y, start.x] = true;
            distance[start.y, start.x] = 0L;
            queue.Enqueue(start);
            while (queue.Count != 0)
            {
                (int y, int x) = queue.Dequeue();
                if ((y, x) == (target.y, target.x)) return distance[y, x];
                for (int i = 0; i < 4; i++)
                {
                    (int Y, int X) = (y + dy[i], x + dx[i]);
                    if (InBounds(Y, X) && grid[Y][X] != '#' && !visited[Y, X])
                    {
                        visited[Y, X] = true;
                        distance[Y, X] = 1L + distance[y, x];
                        queue.Enqueue((Y, X));
                    }
                }
            }

            return long.MaxValue;

            bool InBounds(int y, int x) => y >= 0 && y < n && x >= 0 && x < m;
        }
    }

    Dictionary<char, (List<List<char>> recursiveExpansion, List<List<char>> mundaneExpansion)> GetRoomGrids()
    {
        Dictionary<char, (List<List<char>> recursiveExpansion, List<List<char>> mundaneExpansion)> rooms = [];
        foreach (string block in input.Split("\n\n\n", StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = block.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

            if (parts is not [var header, var rec, var mundane])
                continue;

            Match match = Patterns.RoomRegex().Match(header.Trim());
            if (!match.Success) continue;

            char roomName = match.Groups["roomName"].Value[0];
            List<List<char>> recursiveExpansion = [.. rec.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToList())];
            List<List<char>> mundaneExpansion = [.. mundane.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToList())];

            rooms.Add(roomName, (recursiveExpansion, mundaneExpansion));
        }

        return rooms;
    }
}

Runner.RunWithUnmodifiedInput(SolvePart01, _ => 0);

static Movement GetMovement(Direction from, Direction to) => (from, to) switch
{
    (Up, Up) => UpToUp,
    (Up, Down) => UpToDown,
    (Up, Left) => UpToLeft,
    (Up, Right) => UpToRight,

    (Down, Up) => DownToUp,
    (Down, Down) => DownToDown,
    (Down, Left) => DownToLeft,
    (Down, Right) => DownToRight,

    (Left, Up) => LeftToUp,
    (Left, Down) => LeftToDown,
    (Left, Left) => LeftToLeft,
    (Left, Right) => LeftToRight,

    (Right, Up) => RightToUp,
    (Right, Down) => RightToDown,
    (Right, Left) => RightToLeft,
    (Right, Right) => RightToRight,

    _ => throw new UnreachableException()
};

enum Direction
{
    Up,
    Down,
    Left,
    Right
}

enum Movement
{
    UpToUp,
    UpToDown,
    UpToLeft,
    UpToRight,

    DownToUp,
    DownToDown,
    DownToLeft,
    DownToRight,

    LeftToUp,
    LeftToDown,
    LeftToLeft,
    LeftToRight,

    RightToUp,
    RightToDown,
    RightToLeft,
    RightToRight
}

partial class Patterns
{
    [GeneratedRegex(@"Room ""(?<roomName>[^""])""")]
    public static partial Regex RoomRegex();
}
