using System.Text;

namespace VeryEasyPdf.Cli;

public static class ConsolePrompt
{
    public static string Read(string label)
    {
        Console.Write($"{label}: ");
        var text = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return text.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (text.Length > 0)
                    text.Length--;
                continue;
            }

            if (!char.IsControl(key.KeyChar))
                text.Append(key.KeyChar);
        }
    }

    public static string ReadNew()
    {
        string first = Read("Enter password");
        string second = Read("Confirm password");

        if (first.Length == 0)
            throw new InvalidOperationException("Password cannot be empty.");
        if (first != second)
            throw new InvalidOperationException("Passwords do not match.");

        return first;
    }
}
