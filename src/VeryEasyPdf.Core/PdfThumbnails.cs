#pragma warning disable CA1416
using PdfSharp.Pdf.IO;
using PDFtoImage;
using SkiaSharp;

namespace VeryEasyPdf.Core;

public static class PdfThumbnails
{
    public static int PageCount(string path)
    {
        using var document = PdfReader.Open(path, PdfDocumentOpenMode.Import);
        return document.PageCount;
    }

    public static byte[] Render(string path, int page, int dpi)
    {
        using var pdf = File.OpenRead(path);
        using SKBitmap bitmap = Conversion.ToImage(pdf, page, options: new(Dpi: dpi));
        using SKData data = bitmap.Encode(SKEncodedImageFormat.Png, 80);
        return data.ToArray();
    }
}
