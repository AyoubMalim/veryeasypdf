using System.Diagnostics;

namespace VeryEasyPdf.Core;

public enum CompressionLevel
{
    Low,
    Medium,
    Strong
}

public static class PdfCompressor
{
    public static string Compress(string inputPath, CompressionLevel level)
    {
        string gs = FindGhostscript()
            ?? throw new FileNotFoundException("Ghostscript was not found. Install it with: winget install ArtifexSoftware.GhostScript");

        string outputPath = OutputPath.Next(inputPath, "compressed");

        string preset = level switch
        {
            CompressionLevel.Low => "/printer",
            CompressionLevel.Strong => "/screen",
            _ => "/ebook"
        };

        var startInfo = new ProcessStartInfo(gs)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        foreach (string argument in new[]
        {
            "-sDEVICE=pdfwrite",
            "-dCompatibilityLevel=1.5",
            $"-dPDFSETTINGS={preset}",
            "-dNOPAUSE",
            "-dQUIET",
            "-dBATCH",
            $"-sOutputFile={outputPath}",
            inputPath
        })
            startInfo.ArgumentList.Add(argument);

        using var process = Process.Start(startInfo)!;
        Task<string> output = process.StandardOutput.ReadToEndAsync();
        string error = process.StandardError.ReadToEnd();
        output.Wait();
        process.WaitForExit();

        if (process.ExitCode != 0 || !File.Exists(outputPath))
        {
            if (File.Exists(outputPath))
                File.Delete(outputPath);
            throw new InvalidOperationException($"Compression failed. {error.Trim()}");
        }

        if (new FileInfo(outputPath).Length >= new FileInfo(inputPath).Length)
        {
            File.Delete(outputPath);
            throw new InvalidOperationException("The file is already well optimized, compression would not reduce its size.");
        }

        return outputPath;
    }

    private static string? FindGhostscript()
    {
        string[] names = OperatingSystem.IsWindows()
            ? new[] { "gswin64c.exe", "gswin32c.exe" }
            : new[] { "gs" };

        foreach (string name in names)
        {
            string bundled = Path.Combine(AppContext.BaseDirectory, "tools", "gs", "bin", name);
            if (File.Exists(bundled))
                return bundled;
        }

        string pathVariable = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (string directory in pathVariable.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (string name in names)
            {
                string candidate = Path.Combine(directory.Trim('"'), name);
                if (File.Exists(candidate))
                    return candidate;
            }
        }

        if (OperatingSystem.IsWindows())
        {
            string[] roots =
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
            };

            foreach (string root in roots)
            {
                string gsRoot = Path.Combine(root, "gs");
                if (!Directory.Exists(gsRoot))
                    continue;

                IEnumerable<string> versions = Directory.GetDirectories(gsRoot)
                    .OrderByDescending(d => Version.TryParse(Path.GetFileName(d).Substring(2), out Version? v) ? v : new Version(0, 0));

                foreach (string version in versions)
                {
                    foreach (string name in names)
                    {
                        string candidate = Path.Combine(version, "bin", name);
                        if (File.Exists(candidate))
                            return candidate;
                    }
                }
            }
        }

        return null;
    }
}
