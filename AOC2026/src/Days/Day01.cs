#!/usr/bin/env dotnet
#:include ../Core/Runner.cs

static int SolvePart01(string[] input) =>
    input
        .Select(int.Parse)
        .CountBy(id => id)
        .OrderByDescending(pair => pair.Value)
        .Take(3)
        .Select(pair => pair.Key)
        .Aggregate((acc, id) => acc * id);

static int SolvePart02(string[] input) =>
    input
        .Select(int.Parse)
        .CountBy(id => id)
        .OrderBy(pair => pair.Value)
        .Take(3)
        .Select(pair => pair.Key)
        .Aggregate((acc, id) => acc * id);

Runner.RunWithSplitInput(SolvePart01, SolvePart02);
