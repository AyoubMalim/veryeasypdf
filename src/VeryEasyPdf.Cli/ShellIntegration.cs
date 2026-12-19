#pragma warning disable CA1416
using Microsoft.Win32;

namespace VeryEasyPdf.Cli;

public static class ShellIntegration
{
    private const string Root = @"Software\Classes\SystemFileAssociations\.pdf\shell\VeryEasyPdf";

    public static void Install(string exePath)
    {
        Uninstall();
        using (var menu = Registry.CurrentUser.CreateSubKey(Root))
        {
            menu.SetValue("MUIVerb", "VeryEasyPdf");
            menu.SetValue("Icon", $"\"{exePath}\"");
            menu.SetValue("SubCommands", "");
        }

        AddVerb("01merge", "Merge selected PDFs", $"\"{exePath}\" merge-collect \"%1\"");
        AddVerb("02split", "Split into pages", $"\"{exePath}\" split \"%1\"");
        AddVerb("03rotate90", "Rotate 90 right", $"\"{exePath}\" rotate \"%1\" 90");
        AddVerb("04rotate180", "Rotate 180", $"\"{exePath}\" rotate \"%1\" 180");
        AddVerb("05rotate270", "Rotate 90 left", $"\"{exePath}\" rotate \"%1\" 270");
    }

    public static void Uninstall()
    {
        Registry.CurrentUser.DeleteSubKeyTree(Root, false);
    }

    private static void AddVerb(string key, string title, string command)
    {
        using var verb = Registry.CurrentUser.CreateSubKey($@"{Root}\shell\{key}");
        verb.SetValue("", title);
        using var cmd = verb.CreateSubKey("command");
        cmd.SetValue("", command);
    }
}

