using PdfSharp.Drawing;
using PdfSharp.Pdf;
using SkiaSharp;

namespace VeryEasyPdf.Core;

public static class ImagesToPdf
{
    public static string Run(IReadOnlyList<string> images)
    {
        string outputPath = OutputPath.Next(images[0], "");

        var streams = new List<Stream>();
        var loaded = new List<XImage>();

        try
        {
            using var document = new PdfDocument();

            foreach (string path in images)
            {
                XImage image;
                string ext = Path.GetExtension(path).ToLowerInvariant();

                if (ext is ".jpg" or ".jpeg")
                {
                    image = XImage.FromFile(path);
                }
                else
                {
                    using var bitmap = SKBitmap.Decode(path);
                    using var skImage = SKImage.FromBitmap(bitmap);
                    using var data = skImage.Encode(SKEncodedImageFormat.Png, 100);
                    var stream = new MemoryStream(data.ToArray());
                    streams.Add(stream);
                    image = XImage.FromStream(stream);
                }

                loaded.Add(image);

                double width = image.PixelWidth * 0.75;
                double height = image.PixelHeight * 0.75;

                PdfPage page = document.AddPage();
                page.Width = XUnit.FromPoint(width);
                page.Height = XUnit.FromPoint(height);

                using var gfx = XGraphics.FromPdfPage(page);
                gfx.DrawImage(image, 0, 0, width, height);
            }

            document.Save(outputPath);
        }
        finally
        {
            foreach (var image in loaded) image.Dispose();
            foreach (var stream in streams) stream.Dispose();
        }

        return outputPath;
    }
}

