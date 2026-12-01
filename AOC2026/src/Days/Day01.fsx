#!/usr/bin/env -S dotnet fsi
#load "../Core/Runner.fsx"

let solvePart01 (input: string array) =
    input
    |> Array.map int
    |> Array.countBy id
    |> Array.sortByDescending snd
    |> Array.truncate 3
    |> Array.map fst
    |> Array.reduce ( * )

let solvePart02 (input: string array) =
    input
    |> Array.map int
    |> Array.countBy id
    |> Array.sortBy snd
    |> Array.truncate 3 
    |> Array.map fst
    |> Array.reduce ( * )

Runner.runWithSplitInput solvePart01 solvePart02
