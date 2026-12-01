namespace AOC.Core.Utils

open System
open System.IO

module FileReader =
    let private findInputsDir () =
        let rec walk (dir: DirectoryInfo | null) =
            match dir with
            | null -> None
            | dir ->
                let candidate = Path.Combine(dir.FullName, "Inputs")
                if Directory.Exists candidate then Some candidate
                else walk dir.Parent
        walk (DirectoryInfo AppContext.BaseDirectory)

    let private resolvePath (day: int) : string =
        let fileName = $"day{day:D2}.txt"
        match findInputsDir () with
        | Some dir -> Path.Combine(dir, fileName)
        | None -> Path.Combine("Inputs", fileName)

    let readText (day: int) : string =
        File.ReadAllText(resolvePath day).Trim()

    let readLines (day: int) : string array =
        File.ReadAllLines(resolvePath day)
        |> Array.filter (fun line -> not (String.IsNullOrWhiteSpace line))
