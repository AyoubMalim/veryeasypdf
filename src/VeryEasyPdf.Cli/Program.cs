using VeryEasyPdf.Core;

if (args.Length == 0)
{
    Console.WriteLine("Usage: veryeasypdf merge <file1.pdf> <file2.pdf> ...");
    return 1;
}

try
{
    switch (args[0].ToLowerInvariant())
    {
        case "merge":
            string result = PdfMerger.Merge(args.Skip(1).ToList());
            Console.WriteLine($"Created: {result}");
            return 0;

        default:
            Console.WriteLine($"Unknown command: {args[0]}");
            return 1;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 2;
}
