using VeryEasyPdf.Core;

namespace VeryEasyPdf.Cli;

public static class MergeCollector
{
    private static readonly string QueueFile =
        Path.Combine(Path.GetTempPath(), "veryeasypdf_merge_queue.txt");

    public static string? Collect(string file)
    {
        Append(Path.GetFullPath(file));

        using var mutex = new Mutex(true, @"Local\VeryEasyPdf_Merge", out bool isOwner);
        if (!isOwner)
            return null;

        Thread.Sleep(1200);

        string[] files = File.ReadAllLines(QueueFile)
            .Distinct()
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        File.Delete(QueueFile);

        return PdfMerger.Merge(files);
    }

    private static void Append(string line)
    {
        for (int i = 0; i < 50; i++)
        {
            try
            {
                File.AppendAllText(QueueFile, line + Environment.NewLine);
                return;
            }
            catch (IOException)
            {
                Thread.Sleep(50);
            }
        }
    }
}
