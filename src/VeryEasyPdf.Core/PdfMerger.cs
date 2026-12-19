using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace VeryEasyPdf.Core;

public static class PdfMerger
{
    public static string Merge(IReadOnlyList<string> inputs)
    {
        string outputPath = OutputPath.Next(inputs[0], "merged");

        using var output = new PdfDocument();
        foreach (string path in inputs)
        {
            using var input = PdfReader.Open(path, PdfDocumentOpenMode.Import);
            foreach (PdfPage page in input.Pages)
                output.AddPage(page);
        }

        output.Save(outputPath);
        return outputPath;
    }
}
