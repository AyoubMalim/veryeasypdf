using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace VeryEasyPdf.Core;

public static class PdfSplitter
{
    public static IReadOnlyList<string> SplitPages(string inputPath)
    {
        var outputs = new List<string>();

        using var input = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);
        for (int i = 0; i < input.PageCount; i++)
        {
            using var output = new PdfDocument();
            output.AddPage(input.Pages[i]);

            string outputPath = OutputPath.Next(inputPath, $"page{i + 1}");
            output.Save(outputPath);
            outputs.Add(outputPath);
        }

        return outputs;
    }
}
