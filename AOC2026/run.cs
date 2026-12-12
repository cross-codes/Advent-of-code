#!/usr/bin/env dotnet

using System.Diagnostics;
using System.Runtime.CompilerServices;

static string GetRepoRoot([CallerFilePath] string callerPath = "") =>
    Path.GetDirectoryName(Path.GetFullPath(callerPath))!;

string daysDir = Path.Combine(GetRepoRoot(), "src", "Days");

var dayFiles = Directory.EnumerateFiles(daysDir)
    .Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
             || f.EndsWith(".fsx", StringComparison.OrdinalIgnoreCase))
    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
    .ToList();

static string FormatElapsed(TimeSpan elapsed) =>
    $"{elapsed.TotalSeconds:F6} s | {elapsed.TotalMicroseconds:F2} us | {elapsed.TotalNanoseconds:F0} ns";

static int RunFile(string label, string filePath, ReadOnlySpan<string> extraArgs)
{
    string[] cleanArgs = [.. extraArgs.ToArray().Where(a => a != "--all")];
    bool hasExplicitMode = cleanArgs.Contains("--samples") || cleanArgs.Contains("--input");

    if (!hasExplicitMode)
    {
        int sampleExit = RunSinglePass($"{label} [samples]", filePath, [.. cleanArgs, "--samples"], defineSamples: true);
        if (sampleExit != 0) return sampleExit;

        return RunSinglePass($"{label} [input]", filePath, [.. cleanArgs, "--input"], defineSamples: false);
    }

    return RunSinglePass(label, filePath, cleanArgs, defineSamples: cleanArgs.Contains("--samples"));
}

static int RunSinglePass(string label, string filePath, ReadOnlySpan<string> runArgs, bool defineSamples)
{
    long start = Stopwatch.GetTimestamp();
    bool isFsharp = filePath.EndsWith(".fsx", StringComparison.OrdinalIgnoreCase);

    List<string> dotnetArgs = isFsharp
        ? [
            "fsi", "--nologo", "--optimize+", "--debug-", "--tailcalls+",
            "--define:RELEASE",
            .. defineSamples ? (string[])["--define:SAMPLE_RUN"] : [],
            filePath, .. runArgs
          ]
        : [
            "run", "-c", "Release",
            defineSamples ? "-p:DefineConstants=RELEASE;SAMPLE_RUN" : "-p:DefineConstants=RELEASE",
            filePath, "--", .. runArgs
          ];

    ProcessStartInfo psi = new("dotnet", dotnetArgs);

    psi.Environment["DOTNET_gcServer"] = "1";
    psi.Environment["DOTNET_GCDynamicAdaptationMode"] = "0";
    psi.Environment["DOTNET_GCConserveMemory"] = "0";
    psi.Environment["DOTNET_TieredCompilation"] = "1";
    psi.Environment["DOTNET_TieredPGO"] = "1";

    using var proc = Process.Start(psi)!;
    try
    {
        proc.PriorityClass = ProcessPriorityClass.High;
    }
    catch
    {
    }

    ConsoleCancelEventHandler onCancel = (_, e) =>
        {
            e.Cancel = true;
            try { proc.Kill(entireProcessTree: true); } catch { }
        };

    Console.CancelKeyPress += onCancel;
    try
    {
        proc.WaitForExit();
    }
    finally
    {
        Console.CancelKeyPress -= onCancel;
    }

    proc.WaitForExit();
    TimeSpan elapsed = Stopwatch.GetElapsedTime(start);

    Console.WriteLine($"[TIME] {label} (process): {FormatElapsed(elapsed)}");
    return proc.ExitCode;
}

bool runAllDays = false;
string? dayTarget = null;
List<string> forwardedArgs = [];

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--all":
            runAllDays = true;
            forwardedArgs.Add("--all");
            break;
        case "--samples" or "--input":
            forwardedArgs.Add(args[i]);
            break;
        case "--from" when i + 1 < args.Length:
            forwardedArgs.Add("--from");
            forwardedArgs.Add(args[++i]);
            break;
        case "--from":
            Console.WriteLine("Missing value for --from");
            return 1;
        default:
            if (args[i].StartsWith('-'))
            {
                Console.WriteLine($"Unknown flag: {args[i]}. Supported flags: --samples, --input, --from, --all");
                return 1;
            }
            if (dayTarget is not null)
            {
                Console.WriteLine($"Unexpected extra argument: {args[i]}");
                return 1;
            }
            dayTarget = args[i];
            break;
    }
}

if (runAllDays && dayTarget is null)
{
    if (dayFiles.Count == 0)
    {
        Console.WriteLine("No day files found in src/Days");
        return 1;
    }

    foreach (string file in dayFiles)
    {
        int code = RunFile(Path.GetFileName(file), file, [.. forwardedArgs]);
        Console.WriteLine("-----------------------");
        if (code != 0) return code;
    }
    return 0;
}

if (dayTarget is null)
{
    Console.WriteLine("Usage: ./run.cs <day01 | 1 | --all> [--samples | --input | --from <marker> | --all]");
    return 1;
}

string normalized = int.TryParse(dayTarget, out int dayNum) ? $"day{dayNum:D2}" : dayTarget;

var matches = dayFiles
    .Where(f => string.Equals(Path.GetFileName(f), normalized, StringComparison.OrdinalIgnoreCase)
             || string.Equals(Path.GetFileNameWithoutExtension(f), normalized, StringComparison.OrdinalIgnoreCase))
    .ToList();

if (matches.Count == 0)
{
    Console.WriteLine($"Unknown day: {dayTarget}");
    return 1;
}

foreach (string file in matches)
{
    int code = RunFile(Path.GetFileName(file), file, [.. forwardedArgs]);
    if (code != 0) return code;
}

return 0;
