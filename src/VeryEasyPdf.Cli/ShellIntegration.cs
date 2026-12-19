#pragma warning disable CA1416
using Microsoft.Win32;

namespace VeryEasyPdf.Cli;

public static class ShellIntegration
{
    private const string Classes = @"Software\Classes\SystemFileAssociations";

    private static readonly string[] ImageExtensions =
        { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff", ".webp" };

    public static void Install(string exePath)
    {
        Uninstall();

        string pdfRoot = $@"{Classes}\.pdf\shell\VeryEasyPdf";
        using (var menu = Registry.CurrentUser.CreateSubKey(pdfRoot))
        {
            menu.SetValue("MUIVerb", "VeryEasyPdf");
            menu.SetValue("Icon", $"\"{exePath}\"");
            menu.SetValue("SubCommands", "");
        }

        AddVerb(pdfRoot, "01merge", "Merge selected PDFs", $"\"{exePath}\" merge-collect \"%1\"");
        AddVerb(pdfRoot, "01mergeorder", "Merge selected PDFs (choose order)", $"\"{exePath}\" merge-ordered \"%1\"");
        AddVerb(pdfRoot, "02extract", "Extract pages...", $"\"{exePath}\" extract \"%1\"");
        AddVerb(pdfRoot, "02remove", "Delete pages...", $"\"{exePath}\" delete-pages \"%1\"");
        AddVerb(pdfRoot, "02split", "Split into pages", $"\"{exePath}\" split \"%1\"");
        AddVerb(pdfRoot, "03compress1", "Compress (recommended)", $"\"{exePath}\" compress \"%1\" medium");
        AddVerb(pdfRoot, "03compress2", "Compress - best quality", $"\"{exePath}\" compress \"%1\" low");
        AddVerb(pdfRoot, "03compress3", "Compress - smallest size", $"\"{exePath}\" compress \"%1\" strong");
        AddVerb(pdfRoot, "03tojpg", "Convert to JPG", $"\"{exePath}\" pdf2jpg \"%1\"");
        AddVerb(pdfRoot, "04topng", "Convert to PNG", $"\"{exePath}\" pdf2png \"%1\"");
        AddVerb(pdfRoot, "05protect", "Protect with password", $"\"{exePath}\" protect \"%1\"");
        AddVerb(pdfRoot, "06unprotect", "Remove password", $"\"{exePath}\" unprotect \"%1\"");
        AddVerb(pdfRoot, "07rotate90", "Rotate 90 right", $"\"{exePath}\" rotate \"%1\" 90");
        AddVerb(pdfRoot, "08rotate180", "Rotate 180", $"\"{exePath}\" rotate \"%1\" 180");
        AddVerb(pdfRoot, "09rotate270", "Rotate 90 left", $"\"{exePath}\" rotate \"%1\" 270");

        foreach (string ext in ImageExtensions)
        {
            using var verb = Registry.CurrentUser.CreateSubKey($@"{Classes}\{ext}\shell\VeryEasyPdf");
            verb.SetValue("", "Convert to PDF (VeryEasyPdf)");
            verb.SetValue("Icon", $"\"{exePath}\"");
            using var cmd = verb.CreateSubKey("command");
            cmd.SetValue("", $"\"{exePath}\" img2pdf \"%1\"");
        }
    }

    public static void Uninstall()
    {
        Registry.CurrentUser.DeleteSubKeyTree($@"{Classes}\.pdf\shell\VeryEasyPdf", false);
        foreach (string ext in ImageExtensions)
            Registry.CurrentUser.DeleteSubKeyTree($@"{Classes}\{ext}\shell\VeryEasyPdf", false);
    }

    private static void AddVerb(string root, string key, string title, string command)
    {
        using var verb = Registry.CurrentUser.CreateSubKey($@"{root}\shell\{key}");
        verb.SetValue("", title);
        using var cmd = verb.CreateSubKey("command");
        cmd.SetValue("", command);
    }
}



