#:include FileReader.cs

using System.Diagnostics;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

static partial class Runner
{
    readonly record struct TestCase(string Name, int Part, string Input, string Expected);

    enum RunMode { All, SamplesOnly, InputOnly }

    readonly record struct RunOptions(RunMode Mode, string? From);

    [GeneratedRegex(@"^@(input|expected)_([12])\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex SectionRegex();

    public static string FormatElapsed(TimeSpan elapsed) =>
        $"{elapsed.TotalSeconds:F6} s | {elapsed.TotalMicroseconds:F2} us | {elapsed.TotalNanoseconds:F0} ns";

    public static void RunWithSplitInput<T1, T2>(
        Func<string[], T1> solvePart01,
        Func<string[], T2> solvePart02,
        [CallerFilePath] string callerPath = ""
    )
    {
        static string[] ToLines(string raw) =>
            [.. raw.ReplaceLineEndings(Environment.NewLine)
                .Split(Environment.NewLine)
                .Where(line => !string.IsNullOrWhiteSpace(line))];

        RunWithUnmodifiedInput(raw => solvePart01(ToLines(raw)), raw => solvePart02(ToLines(raw)), callerPath);
    }

    public static void RunWithUnmodifiedInput<T1, T2>(
        Func<string, T1> solvePart01,
        Func<string, T2> solvePart02,
        [CallerFilePath] string callerPath = ""
    )
    {
        Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        int cores = Environment.ProcessorCount;
        ThreadPool.SetMinThreads(cores, cores);

        int day = ParseDayNumber(callerPath);
        RunOptions opts = ParseOptions(Environment.GetCommandLineArgs().AsSpan(1));

        object? Dispatch(int part, string rawInput) => part switch
        {
            1 => solvePart01(rawInput),
            2 => solvePart02(rawInput),
            _ => throw new ArgumentOutOfRangeException(nameof(part), $"Unknown part: {part}")
        };

        var totalElapsed = TimeSpan.Zero;
        List<TestCase> cases = opts.Mode is RunMode.All or RunMode.SamplesOnly
            ? ParseCases(day, opts)
            : [];

        foreach (TestCase tc in cases)
        {
            totalElapsed += ExecuteSingle(tc.Name, tc.Expected, () => Dispatch(tc.Part, tc.Input));
        }

        if (opts.Mode is RunMode.All or RunMode.InputOnly && File.Exists(FileReader.InputPath(day)))
        {
            string rawInput = FileReader.ReadText(day);
            int startPart = opts.From is not null && cases.Count > 0 ? cases.Min(c => c.Part) : 1;

            for (int part = startPart; part <= 2; part++)
            {
                totalElapsed += ExecuteSingle($"Input Part {part}", null, () => Dispatch(part, rawInput));
            }
        }

        WriteColored(ConsoleColor.Cyan, $"[TOTAL] {FormatElapsed(totalElapsed)}");
    }

    static TimeSpan ExecuteSingle(string label, string? expected, Func<object?> compute)
    {
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
        GCLatencyMode previousMode = GCSettings.LatencyMode;
        GCSettings.LatencyMode = GCLatencyMode.Batch;

        object? actualObj;
        TimeSpan elapsed;
        try
        {
            long start = Stopwatch.GetTimestamp();
            actualObj = compute();
            elapsed = Stopwatch.GetElapsedTime(start);
        }
        finally
        {
            GCSettings.LatencyMode = previousMode;
        }

        string actual = actualObj?.ToString() ?? string.Empty;

        if (expected is null or "-")
        {
            WriteColored(ConsoleColor.White, $"[OUT]  {label} => {actual}");
        }
        else if (string.Equals(actual, expected, StringComparison.Ordinal))
        {
            WriteColored(ConsoleColor.Green, $"[PASS] {label} => {actual}");
        }
        else
        {
            WriteColored(ConsoleColor.Red, $"[FAIL] {label} => found {actual}, expected {expected}");
        }

        WriteColored(ConsoleColor.DarkGray, $"  [TIME] {FormatElapsed(elapsed)}");
        return elapsed;
    }

    static int ParseDayNumber(string callerPath)
    {
        string fileName = Path.GetFileNameWithoutExtension(callerPath);
        string digits = new([.. fileName.Where(char.IsDigit)]);
        return digits.Length > 0 ? int.Parse(digits) : 1;
    }

    static RunOptions ParseOptions(ReadOnlySpan<string> args)
    {
        var mode = RunMode.All;
        string? from = null;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--samples":
                    mode = RunMode.SamplesOnly;
                    break;
                case "--input":
                    mode = RunMode.InputOnly;
                    break;
                case "--all":
                    mode = RunMode.All;
                    break;
                case "--from" when i + 1 < args.Length:
                    from = args[++i];
                    break;
                case "--from":
                    throw new ArgumentException("Missing value for --from", nameof(args));
                default:
                    throw new ArgumentException(
                        $"Unknown flag: {args[i]}. Supported flags: --samples, --input, --from, --all",
                        nameof(args)
                    );
            }
        }

        return new RunOptions(mode, from);
    }

    static List<TestCase> ParseCases(int day, RunOptions opts)
    {
        string? raw = FileReader.TryReadCases(day);
        if (raw is null)
        {
            return [];
        }

        string[] lines = raw.ReplaceLineEndings(Environment.NewLine).Split(Environment.NewLine);

        if (opts.From is not null)
        {
            int start = Array.IndexOf(lines, opts.From);
            if (start < 0)
            {
                start = Array.IndexOf(lines, $"@input_{opts.From}");
            }
            if (start < 0)
            {
                throw new InvalidOperationException($"Marker '{opts.From}' not found in Cases/day{day:D2}.txt");
            }
            lines = lines[start..];
        }

        List<(string Kind, int Part, string Content)> sections = [];
        List<string> buffer = [];
        (string Kind, int Part)? currentHeader = null;

        void Flush()
        {
            if (currentHeader is not { } header)
            {
                return;
            }

            int startIdx = 0;
            while (startIdx < buffer.Count && string.IsNullOrWhiteSpace(buffer[startIdx]))
            {
                startIdx++;
            }

            int endIdx = buffer.Count - 1;
            while (endIdx >= startIdx && string.IsNullOrWhiteSpace(buffer[endIdx]))
            {
                endIdx--;
            }

            string content = endIdx < startIdx
                ? string.Empty
                : string.Join(Environment.NewLine, buffer[startIdx..(endIdx + 1)]);

            sections.Add((header.Kind, header.Part, content));
            buffer.Clear();
        }

        foreach (string line in lines)
        {
            Match m = SectionRegex().Match(line);
            if (m.Success)
            {
                Flush();
                currentHeader = (m.Groups[1].Value.ToLowerInvariant(), int.Parse(m.Groups[2].Value));
            }
            else if (currentHeader is not null)
            {
                buffer.Add(line);
            }
        }
        Flush();

        List<(int Part, string Input, string Expected)> rawPairs = [];
        int i = 0;
        while (i < sections.Count)
        {
            var (kind, part, content) = sections[i];
            if (kind == "input")
            {
                if (i + 1 < sections.Count && sections[i + 1] is ("expected", int expPart, string expected) && expPart == part)
                {
                    rawPairs.Add((part, content, expected));
                    i += 2;
                }
                else
                {
                    rawPairs.Add((part, content, "-"));
                    i += 1;
                }
            }
            else
            {
                throw new FormatException($"Found @expected_{part} without a preceding @input_{part} in Cases/day{day:D2}.txt");
            }
        }

        Dictionary<int, int> totalPerPart = rawPairs
            .CountBy(p => p.Part)
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        Dictionary<int, int> seenPerPart = [];
        List<TestCase> cases = [];

        foreach (var (part, input, expected) in rawPairs)
        {
            int count = seenPerPart.GetValueOrDefault(part) + 1;
            seenPerPart[part] = count;
            string name = totalPerPart[part] > 1 ? $"Sample Part {part} #{count}" : $"Sample Part {part}";
            cases.Add(new TestCase(name, part, input, expected));
        }

        return cases;
    }

    static void WriteColored(ConsoleColor color, string text)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
