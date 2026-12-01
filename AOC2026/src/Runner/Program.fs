open System.Diagnostics
open AOC.Core.Utils
open AOC.Solutions

let time (label: string) (f: unit -> unit) =
    let sw = Stopwatch.StartNew()
    f ()
    sw.Stop()
    printfn $"[TIME] {label} took {sw.ElapsedMilliseconds}ms"

let day01 () =
    let input = FileReader.readLines 1
    input |> Day01.solvePart01 |> printfn "Part 1: %A"
    input |> Day01.solvePart02 |> printfn "Part 2: %A"

let days =
    [ "day01", day01 ]

[<EntryPoint>]
let main args =
    match args with
    | [| dayArg |] when dayArg = "all" ->
        for name, f in days do
            time name f
            printfn "-----------------------"

        0

    | [| dayArg |] ->
        match days |> List.tryFind (fun (name, _) -> name = dayArg) with
        | Some(name, f) -> time name f
        | None -> printfn "Unknown day: %s" dayArg

        0

    | _ ->
        printfn "Usage: dotnet run -- day<number> | all"
        1
