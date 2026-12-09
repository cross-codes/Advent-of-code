#!/usr/bin/env -S dotnet fsi
#load "../Core/Runner.fsx"
#load "../Utils/AppendRope.fsx"

open System
open System.Text
open AOC2026.Utils

let solvePart01 (input: string array) =
    let parameters = input |> Array.map (String.filter (Char.IsWhiteSpace >> not))

    let seed = StringBuilder(parameters[0].Split(":")[1])
    let startIndex = parameters[1].Split(":")[1] |> int
    let length = parameters[2].Split(":")[1] |> int

    let mutable idx = 0

    while seed.Length <= 1 + startIndex + length do
        let buffer = Array.zeroCreate<char>(1 + idx)
        seed.CopyTo(idx, buffer, 0, 1 + idx)
        Array.rev buffer |> seed.Append |> ignore
        idx <- idx + 1

    seed.ToString(startIndex - 1, length)


let solvePart02 (input: string array) =
    let parameters = input |> Array.map (String.filter (Char.IsWhiteSpace >> not))
    let startIndex = 100000000000000L + (parameters[1].Split(":")[1] |> int64)
    let length = parameters[2].Split(":")[1] |> int64

    let seed =
        parameters[0].Split(":")[1] |> AppendRope.fromString |> AppendRope.Builder

    let mutable idx = 0L

    while seed.size <= 1L + startIndex + length do
        let segment = seed[idx .. (idx <<< 1)] |> AppendRope.rev
        seed.append segment |> ignore
        idx <- idx + 1L

    seed[startIndex - 1L .. startIndex - 2L + length] |> AppendRope.toString


Runner.runWithSplitInput solvePart01 solvePart02
