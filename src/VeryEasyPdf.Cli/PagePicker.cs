using VeryEasyPdf.Core;

namespace VeryEasyPdf.Cli;

public static class PagePicker
{
    public static int[] Pick(string[] args, string actionText)
    {
        if (args.Length > 2)
            return PageRanges.Parse(args[2], PdfThumbnails.PageCount(args[1]));

        return PageSelectForm.Show(args[1], actionText) ?? throw new OperationCanceledException();
    }
}
