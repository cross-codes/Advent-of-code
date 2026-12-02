namespace AOC.Core.Utils

open System
open System.IO

module FileReader =
    let private repoRoot =
        Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, "..", ".."))

    let inputsDir = Path.Combine(repoRoot, "Inputs")
    let casesDir = Path.Combine(repoRoot, "Cases")

    let inputPath (day: int) =
        Path.Combine(inputsDir, $"day{day:D2}.txt")

    let casesPath (day: int) =
        Path.Combine(casesDir, $"day{day:D2}.txt")

    let readText (day: int) : string = File.ReadAllText(inputPath day).Trim()

    let readLines (day: int) : string array =
        File.ReadAllLines(inputPath day)
        |> Array.filter (fun line -> not (String.IsNullOrWhiteSpace line))

    let readFileLines (path: string) : string array =
        File.ReadAllLines path
        |> Array.filter (fun line -> not (String.IsNullOrWhiteSpace line))

    let tryReadCases (day: int) : string option =
        let path = casesPath day

        if File.Exists path then
            Some(File.ReadAllText path)
        else
            None
