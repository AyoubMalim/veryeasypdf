namespace VeryEasyPdf.Core;

public static class PageRanges
{
    public static int[] Parse(string text, int pageCount)
    {
        var result = new SortedSet<int>();

        foreach (string part in text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string[] bounds = part.Split('-');
            int start;
            int end;

            if (bounds.Length == 1)
            {
                start = end = int.Parse(bounds[0]);
            }
            else if (bounds.Length == 2)
            {
                start = bounds[0].Length == 0 ? 1 : int.Parse(bounds[0]);
                end = bounds[1].Length == 0 ? pageCount : int.Parse(bounds[1]);
            }
            else
            {
                throw new FormatException($"Invalid range: {part}");
            }

            if (start < 1 || end > pageCount || start > end)
                throw new FormatException($"Invalid range: {part} (document has {pageCount} pages)");

            for (int page = start; page <= end; page++)
                result.Add(page - 1);
        }

        return result.ToArray();
    }
}
