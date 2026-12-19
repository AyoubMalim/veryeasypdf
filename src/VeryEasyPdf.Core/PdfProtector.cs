using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;

namespace VeryEasyPdf.Core;

public static class PdfProtector
{
    public static string Protect(string inputPath, string password)
    {
        string outputPath = OutputPath.Next(inputPath, "protected");

        using var document = PdfReader.Open(inputPath, PdfDocumentOpenMode.Modify);
        document.SecuritySettings.UserPassword = password;
        document.SecuritySettings.OwnerPassword = password;

        document.Save(outputPath);
        return outputPath;
    }

    public static string Unprotect(string inputPath, string password)
    {
        string outputPath = OutputPath.Next(inputPath, "unlocked");

        using var input = PdfReader.Open(inputPath, password, PdfDocumentOpenMode.Import);
        using var output = new PdfDocument();
        foreach (PdfPage page in input.Pages)
            output.AddPage(page);

        output.Save(outputPath);
        return outputPath;
    }
}
