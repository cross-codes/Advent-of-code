#!/usr/bin/env -S dotnet fsi
#load "../Core/Runner.fsx"
#r "nuget: Combinatorics, 2.0.0"

open System
open Combinatorics.Collections

let colors = [| 'r'; 'o'; 'y'; 'g'; 'b'; 'v' |]

let repValid (permutation: string) (repl: int) (target: string) =
    let rep = (String.replicate repl permutation).Substring(0, target.Length)
    Seq.forall2 (fun c1 c2 -> c1 = '?' || c1 = c2) target rep

let solvePart01 (input: string array) =
    let mxl = input |> Array.map (fun s -> s.Length) |> Array.max

    let permutations =
        seq {
            for k in 1..mxl do
                for v in Variations(colors, k, GenerateOption.WithRepetition) do
                    yield v |> Seq.toArray |> String
        }
        |> Seq.cache

    input
    |> Array.map (fun s -> permutations |> Seq.find (fun p -> repValid p mxl s))
    |> Array.map (fun s -> s.Length)
    |> Array.sum

let solvePart02 (input: string array) =
    let barcode = String.concat "" input
    let N = barcode.Length

    seq {
        for L in 1..N do
            let mutable ok = true

            for r in 0 .. L - 1 do
                let chars = [| for i in r..L .. N - 1 -> barcode[i] |]
                ok <- ok && chars |> Array.filter ((<>) '?') |> Array.distinct |> Array.length <= 1

            if ok then
                yield L
    }
    |> Seq.head


Runner.runWithSplitInput solvePart01 solvePart02
