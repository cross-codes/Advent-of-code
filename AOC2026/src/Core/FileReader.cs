using System.Runtime.CompilerServices;

static class FileReader {
    static string GetCoreDir([CallerFilePath] string path = "") =>
        Path.GetDirectoryName(Path.GetFullPath(path))!;

    public static readonly string RepoRoot = Path.GetFullPath(Path.Combine(GetCoreDir(), "..", ".."));
    public static readonly string InputsDir = Path.Combine(RepoRoot, "Inputs");
    public static readonly string CasesDir = Path.Combine(RepoRoot, "Cases");

    public static string InputPath(int day) => Path.Combine(InputsDir, $"day{day:D2}.txt");
    public static string CasesPath(int day) => Path.Combine(CasesDir, $"day{day:D2}.txt");

    public static string ReadText(int day) =>
        File.ReadAllText(InputPath(day)).Trim();

    public static string[] ReadLines(int day) =>
        [.. File.ReadAllLines(InputPath(day)).Where(line => !string.IsNullOrWhiteSpace(line))];

    public static string[] ReadFileLines(string path) =>
        [.. File.ReadAllLines(path).Where(line => !string.IsNullOrWhiteSpace(line))];

    public static string? TryReadCases(int day) {
        string path = CasesPath(day);
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }
}
