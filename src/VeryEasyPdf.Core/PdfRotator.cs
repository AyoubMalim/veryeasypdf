using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace VeryEasyPdf.Core;

public static class PdfRotator
{
    public static string Rotate(string inputPath, int degrees)
    {
        string outputPath = OutputPath.Next(inputPath, "rotated");

        using var document = PdfReader.Open(inputPath, PdfDocumentOpenMode.Modify);
        foreach (PdfPage page in document.Pages)
            page.Rotate = ((page.Rotate + degrees) % 360 + 360) % 360;

        document.Save(outputPath);
        return outputPath;
    }
}
