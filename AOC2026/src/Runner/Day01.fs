namespace AOC.Solutions

module Day01 =
    let public solvePart01 (input: string array) =
        input 
        |> Array.map int
        |> Array.countBy id
        |> Array.sortByDescending snd
        |> Array.truncate 3
        |> Array.map fst
        |> Array.reduce (*)

    let public solvePart02 (input: string array) =
        input
        |> Array.map int
        |> Array.countBy id
        |> Array.sortBy snd
        |> Array.truncate 3
        |> Array.map fst
        |> Array.reduce (*)
