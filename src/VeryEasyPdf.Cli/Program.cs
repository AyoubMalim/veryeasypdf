using VeryEasyPdf.Cli;
using VeryEasyPdf.Core;

if (args.Length == 0)
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  veryeasypdf merge <file1.pdf> <file2.pdf> ...");
    Console.WriteLine("  veryeasypdf split <file.pdf>");
    Console.WriteLine("  veryeasypdf rotate <file.pdf> [90|180|270]");
    Console.WriteLine("  veryeasypdf pdf2jpg <file.pdf>");
    Console.WriteLine("  veryeasypdf pdf2png <file.pdf>");
    Console.WriteLine("  veryeasypdf img2pdf <image1> <image2> ...");
    Console.WriteLine("  veryeasypdf protect <file.pdf> [password]");
    Console.WriteLine("  veryeasypdf unprotect <file.pdf> [password]");
    Console.WriteLine("  veryeasypdf extract <file.pdf> [pages]");
    Console.WriteLine("  veryeasypdf delete-pages <file.pdf> [pages]");
    Console.WriteLine("  veryeasypdf compress <file.pdf> [low|medium|strong]");
    Console.WriteLine("  veryeasypdf install");
    Console.WriteLine("  veryeasypdf uninstall");
    return 1;
}

try
{
    switch (args[0].ToLowerInvariant())
    {
        case "merge":
            Console.WriteLine($"Created: {PdfMerger.Merge(args.Skip(1).ToList())}");
            return 0;

        case "merge-collect":
            string? merged = SelectionCollector.Collect("merge", args[1], files => PdfMerger.Merge(files));
            if (merged != null)
                Console.WriteLine($"Created: {merged}");
            return 0;

        case "merge-ordered":
            string? orderedMerge = SelectionCollector.Collect("mergeordered", args[1], files => PdfMerger.Merge(MergeOrder.Choose(files)));
            if (orderedMerge != null)
                Console.WriteLine($"Created: {orderedMerge}");
            return 0;

        case "split":
            foreach (string file in PdfSplitter.SplitPages(args[1]))
                Console.WriteLine($"Created: {file}");
            return 0;

        case "rotate":
            int degrees = args.Length > 2 ? int.Parse(args[2]) : 90;
            Console.WriteLine($"Created: {PdfRotator.Rotate(args[1], degrees)}");
            return 0;

        case "pdf2jpg":
        case "pdf2png":
            string format = args[0].Substring(3);
            foreach (string file in PdfToImages.Run(args[1], format))
                Console.WriteLine($"Created: {file}");
            return 0;

        case "img2pdf":
            string? pdf = SelectionCollector.Collect("img2pdf", args[1], files => ImagesToPdf.Run(files));
            if (pdf != null)
                Console.WriteLine($"Created: {pdf}");
            return 0;

        case "protect":
            string newPassword = args.Length > 2 ? args[2] : ConsolePrompt.ReadNew();
            Console.WriteLine($"Created: {PdfProtector.Protect(args[1], newPassword)}");
            return 0;

        case "unprotect":
            string currentPassword = args.Length > 2 ? args[2] : ConsolePrompt.Read("Enter password");
            Console.WriteLine($"Created: {PdfProtector.Unprotect(args[1], currentPassword)}");
            return 0;

        case "extract":
            Console.WriteLine($"Created: {PdfPageEditor.Extract(args[1], PagePicker.Pick(args, "Extract selected pages"))}");
            return 0;

        case "delete-pages":
            Console.WriteLine($"Created: {PdfPageEditor.Delete(args[1], PagePicker.Pick(args, "Delete selected pages"))}");
            return 0;

        case "compress":
            CompressionLevel compressionLevel = args.Length > 2
                ? Enum.Parse<CompressionLevel>(args[2], true)
                : CompressionLevel.Medium;
            string compressed = PdfCompressor.Compress(args[1], compressionLevel);
            long sizeBefore = new FileInfo(args[1]).Length;
            long sizeAfter = new FileInfo(compressed).Length;
            Console.WriteLine($"Created: {compressed} ({sizeBefore / 1024} KB -> {sizeAfter / 1024} KB)");
            return 0;

        case "install":
            ShellIntegration.Install(Environment.ProcessPath!);
            Console.WriteLine("Context menu installed.");
            return 0;

        case "uninstall":
            ShellIntegration.Uninstall();
            Console.WriteLine("Context menu removed.");
            return 0;

        default:
            Console.WriteLine($"Unknown command: {args[0]}");
            return 1;
    }
}
catch (OperationCanceledException)
{
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    if (!Console.IsInputRedirected)
    {
        Console.WriteLine("Press any key to close...");
        Console.ReadKey(true);
    }
    return 2;
}




