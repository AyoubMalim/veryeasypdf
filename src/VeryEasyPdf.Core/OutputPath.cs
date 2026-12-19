namespace VeryEasyPdf.Core;

public static class OutputPath
{
    public static string Next(string sourceFile, string suffix, string extension = ".pdf")
    {
        string dir = Path.GetDirectoryName(Path.GetFullPath(sourceFile))!;
        string name = Path.GetFileNameWithoutExtension(sourceFile);
        string stem = suffix.Length == 0 ? name : $"{name}_{suffix}";
        string candidate = Path.Combine(dir, $"{stem}{extension}");

        int i = 1;
        while (File.Exists(candidate))
            candidate = Path.Combine(dir, $"{stem} ({i++}){extension}");

        return candidate;
    }
}
