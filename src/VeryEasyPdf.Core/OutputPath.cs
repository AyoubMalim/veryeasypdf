namespace VeryEasyPdf.Core;

public static class OutputPath
{
    public static string Next(string sourceFile, string suffix, string extension = ".pdf")
    {
        string dir = Path.GetDirectoryName(Path.GetFullPath(sourceFile))!;
        string name = Path.GetFileNameWithoutExtension(sourceFile);
        string candidate = Path.Combine(dir, $"{name}_{suffix}{extension}");

        int i = 1;
        while (File.Exists(candidate))
            candidate = Path.Combine(dir, $"{name}_{suffix} ({i++}){extension}");

        return candidate;
    }
}
