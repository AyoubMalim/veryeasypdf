namespace VeryEasyPdf.Cli;

public static class SelectionCollector
{
    public static string? Collect(string key, string file, Func<string[], string> action)
    {
        string queueFile = Path.Combine(Path.GetTempPath(), $"veryeasypdf_{key}_queue.txt");
        Append(queueFile, Path.GetFullPath(file));

        using var mutex = new Mutex(true, $@"Local\VeryEasyPdf_{key}", out bool isOwner);
        if (!isOwner)
            return null;

        Thread.Sleep(1200);

        string[] files = File.ReadAllLines(queueFile)
            .Distinct()
            .OrderBy(f => Path.GetFileName(f), new NaturalStringComparer())
            .ToArray();
        File.Delete(queueFile);

        return action(files);
    }

    private static void Append(string queueFile, string line)
    {
        for (int i = 0; i < 50; i++)
        {
            try
            {
                File.AppendAllText(queueFile, line + Environment.NewLine);
                return;
            }
            catch (IOException)
            {
                Thread.Sleep(50);
            }
        }
    }
}


