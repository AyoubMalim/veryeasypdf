#pragma warning disable CA1416
using PdfSharp.Pdf.IO;
using PDFtoImage;

namespace VeryEasyPdf.Core;

public static class PdfToImages
{
    public static IReadOnlyList<string> Run(string inputPath, string format)
    {
        int pageCount;
        using (var document = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import))
            pageCount = document.PageCount;

        bool png = format.Equals("png", StringComparison.OrdinalIgnoreCase);
        string extension = png ? ".png" : ".jpg";
        var outputs = new List<string>();

        for (int i = 0; i < pageCount; i++)
        {
            string outputPath = OutputPath.Next(inputPath, $"page{i + 1}", extension);
            using var pdf = File.OpenRead(inputPath);

            if (png)
                Conversion.SavePng(outputPath, pdf, i, options: new(Dpi: 200));
            else
                Conversion.SaveJpeg(outputPath, pdf, i, options: new(Dpi: 200));

            outputs.Add(outputPath);
        }

        return outputs;
    }
}


