#!/usr/bin/env -S dotnet fsi
#load "../Core/Runner.fsx"

let pattern = [| 'r' ; 'o' ; 'y' ; 'g' ; 'b' ; 'v' |]
let waypoints = Seq.initInfinite (fun idx -> pattern[idx % 6])

let simulateMovements (program: seq<char>) =
    program
    |> Seq.fold (fun (currIdx, tot) target ->
        let dist =
            waypoints
            |> Seq.skip currIdx
            |> Seq.findIndex ((=) target)

        1 + currIdx + dist, tot + 1 + dist
    ) (1, 0)
    |> snd

let solvePart01 (input: string) =
    simulateMovements input

let solvePart02 (input: string) =
    let counts = input |> Seq.countBy id |> Map.ofSeq
    let cnt tgt = counts.TryFind tgt |> Option.defaultValue 0

    ['r' ; 'v' ; 'b' ; 'g' ; 'y' ; 'o'] |> Seq.collect (fun c -> Seq.replicate (cnt c) c) |> simulateMovements

Runner.runWithUnmodifiedInput solvePart01 solvePart02
