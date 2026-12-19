using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace VeryEasyPdf.Core;

public static class PdfPageEditor
{
    public static string Extract(string inputPath, IReadOnlyCollection<int> pages)
    {
        string outputPath = OutputPath.Next(inputPath, "extracted");
        Write(inputPath, outputPath, _ => pages.OrderBy(p => p));
        return outputPath;
    }

    public static string Delete(string inputPath, IReadOnlyCollection<int> pages)
    {
        string outputPath = OutputPath.Next(inputPath, "removed");
        Write(inputPath, outputPath, count => Enumerable.Range(0, count).Except(pages));
        return outputPath;
    }

    private static void Write(string inputPath, string outputPath, Func<int, IEnumerable<int>> select)
    {
        using var input = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);
        int[] keep = select(input.PageCount).ToArray();

        if (keep.Length == 0)
            throw new InvalidOperationException("No pages left to save.");

        using var output = new PdfDocument();
        foreach (int index in keep)
            output.AddPage(input.Pages[index]);

        output.Save(outputPath);
    }
}
