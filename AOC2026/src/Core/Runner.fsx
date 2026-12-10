#load "FileReader.fsx"

open System
open System.Diagnostics
open System.IO
open System.Runtime
open System.Text
open System.Text.RegularExpressions
open System.Threading
open AOC.Core.Utils

type private TestCase =
    {
        Name: string
        Part: int
        Input: string
        Expected: string
    }

type private RunMode =
    | All
    | SamplesOnly
    | InputOnly

type private RunOptions = { Mode: RunMode; From: string option }

let formatElapsed (elapsed: TimeSpan) =
    $"{elapsed.TotalSeconds:F6} s | {elapsed.TotalMicroseconds:F2} us | {elapsed.TotalNanoseconds:F0} ns"

let private resolveScriptAndDay () =
    let rawArgs = Environment.GetCommandLineArgs()

    let scriptIdx =
        rawArgs
        |> Array.tryFindIndex (fun a -> a.EndsWith(".fsx", StringComparison.OrdinalIgnoreCase))

    let scriptPath, scriptArgs =
        match scriptIdx with
        | Some idx -> rawArgs.[idx], rawArgs.[idx + 1 ..] |> Array.toList
        | None -> Environment.CurrentDirectory, []

    let fileName = Path.GetFileNameWithoutExtension scriptPath
    let digits = fileName |> Seq.filter Char.IsDigit |> Seq.toArray |> String
    let day = if String.IsNullOrEmpty digits then 1 else int digits
    scriptPath, day, scriptArgs

let private parseOptions (args: string list) =
    let rec loop opts remaining =
        match remaining with
        | [] -> opts
        | "--samples" :: rest -> loop { opts with Mode = SamplesOnly } rest
        | "--input" :: rest -> loop { opts with Mode = InputOnly } rest
        | "--all" :: rest -> loop { opts with Mode = All } rest
        | "--from" :: marker :: rest -> loop { opts with From = Some marker } rest
        | [ "--from" ] -> invalidArg "args" "Missing value for --from"
        | unknown :: _ ->
            invalidArg "args" $"Unknown flag: {unknown}. Supported flags: --samples, --input, --from, --all"

    loop { Mode = All; From = None } args

let private sectionRegex =
    Regex(@"^@(input|expected)_([12])\s*$", RegexOptions.IgnoreCase)

let private parseCases (day: int) (opts: RunOptions) : TestCase list =
    match FileReader.tryReadCases day with
    | None -> []
    | Some raw ->
        let mutable lines =
            raw.ReplaceLineEndings(Environment.NewLine).Split Environment.NewLine

        match opts.From with
        | Some marker ->
            let idx =
                match Array.IndexOf(lines, marker) with
                | i when i >= 0 -> i
                | _ -> Array.IndexOf(lines, $"@input_{marker}")

            if idx < 0 then
                invalidOp $"Marker '{marker}' not found in Cases/day{day:D2}.txt"

            lines <- lines.[idx..]
        | None -> ()

        let sections = ResizeArray<string * int * string>()
        let buffer = ResizeArray<string>()
        let mutable currentHeader: (string * int) option = None

        let flush () =
            match currentHeader with
            | None -> ()
            | Some(kind, part) ->
                let mutable startIdx = 0

                while startIdx < buffer.Count && String.IsNullOrWhiteSpace buffer.[startIdx] do
                    startIdx <- startIdx + 1

                let mutable endIdx = buffer.Count - 1

                while endIdx >= startIdx && String.IsNullOrWhiteSpace buffer.[endIdx] do
                    endIdx <- endIdx - 1

                let content =
                    if endIdx < startIdx then
                        ""
                    else
                        String.Join(Environment.NewLine, buffer.GetRange(startIdx, endIdx - startIdx + 1))

                sections.Add(kind, part, content)
                buffer.Clear()

        for line in lines do
            let m = sectionRegex.Match line

            if m.Success then
                flush ()
                let kind = m.Groups.[1].Value.ToLowerInvariant()
                let part = int m.Groups.[2].Value
                currentHeader <- Some(kind, part)
            elif currentHeader.IsSome then
                buffer.Add line

        flush ()

        let rawPairs = ResizeArray<int * string * string>()
        let mutable i = 0

        while i < sections.Count do
            match sections.[i] with
            | "input", part, input ->
                if i + 1 < sections.Count then
                    match sections.[i + 1] with
                    | "expected", expPart, expected when expPart = part ->
                        rawPairs.Add(part, input, expected)
                        i <- i + 2
                    | _ ->
                        rawPairs.Add(part, input, "-")
                        i <- i + 1
                else
                    rawPairs.Add(part, input, "-")
                    i <- i + 1
            | "expected", part, _ ->
                invalidOp $"Found @expected_{part} without a preceding @input_{part} in Cases/day{day:D2}.txt"
            | _ -> i <- i + 1

        let totalPerPart = rawPairs |> Seq.countBy (fun (part, _, _) -> part) |> dict

        let seenPerPart = Collections.Generic.Dictionary<int, int>()

        [
            for part, input, expected in rawPairs do
                let count =
                    match seenPerPart.TryGetValue part with
                    | true, c -> c + 1
                    | false, _ -> 1

                seenPerPart.[part] <- count

                let name =
                    if totalPerPart.[part] > 1 then
                        $"Sample Part {part} #{count}"
                    else
                        $"Sample Part {part}"

                yield
                    {
                        Name = name
                        Part = part
                        Input = input
                        Expected = expected
                    }
        ]

let private writeColored (color: ConsoleColor) (text: string) =
    Console.ForegroundColor <- color
    Console.WriteLine text
    Console.ResetColor()

let private executeSingle (label: string) (expected: string option) (compute: unit -> obj) =
    GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking = true, compacting = true)

    let previousMode = GCSettings.LatencyMode
    GCSettings.LatencyMode <- GCLatencyMode.Batch

    let actualObj, elapsed =
        try
            let start = Stopwatch.GetTimestamp()
            let res = compute ()
            res, Stopwatch.GetElapsedTime start
        finally
            GCSettings.LatencyMode <- previousMode

    let actual = string actualObj

    match expected with
    | None
    | Some "-" -> writeColored ConsoleColor.White $"[OUT]  {label} => {actual}"
    | Some exp when actual = exp -> writeColored ConsoleColor.Green $"[PASS] {label} => {actual}"
    | Some exp -> writeColored ConsoleColor.Red $"[FAIL] {label} => found {actual}, expected {exp}"

    writeColored ConsoleColor.DarkGray $"  [TIME] {formatElapsed elapsed}"
    elapsed

let runWithUnmodifiedInput (solvePart01: string -> 'a) (solvePart02: string -> 'b) =
    Console.OutputEncoding <- UTF8Encoding false
    let cores = Environment.ProcessorCount
    ThreadPool.SetMinThreads(cores, cores) |> ignore

    let _, day, scriptArgs = resolveScriptAndDay ()
    let opts = parseOptions scriptArgs

    let dispatch part rawInput =
        match part with
        | 1 -> box (solvePart01 rawInput)
        | 2 -> box (solvePart02 rawInput)
        | _ -> failwith $"Unknown part: {part}"

    let mutable totalElapsed = TimeSpan.Zero

    let cases =
        match opts.Mode with
        | All
        | SamplesOnly -> parseCases day opts
        | InputOnly -> []

    for tc in cases do
        totalElapsed <-
            totalElapsed
            + executeSingle tc.Name (Some tc.Expected) (fun () -> dispatch tc.Part tc.Input)

    let runRealInput =
        match opts.Mode with
        | All
        | InputOnly -> File.Exists(FileReader.inputPath day)
        | SamplesOnly -> false

    if runRealInput then
        let rawInput = FileReader.readText day

        let startPart =
            if opts.From.IsSome && not cases.IsEmpty then
                cases |> List.map (fun c -> c.Part) |> List.min
            else
                1

        for part in [ startPart..2 ] do
            totalElapsed <-
                totalElapsed
                + executeSingle $"Input Part {part}" None (fun () -> dispatch part rawInput)

    writeColored ConsoleColor.Cyan $"[TOTAL] {formatElapsed totalElapsed}"

let runWithSplitInput (solvePart01: string array -> 'a) (solvePart02: string array -> 'b) =
    let toLines (raw: string) =
        raw.ReplaceLineEndings(Environment.NewLine).Split Environment.NewLine
        |> Array.filter (fun line -> not (String.IsNullOrWhiteSpace line))

    runWithUnmodifiedInput (toLines >> solvePart01) (toLines >> solvePart02)
