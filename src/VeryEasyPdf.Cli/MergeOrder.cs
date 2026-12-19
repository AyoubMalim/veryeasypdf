namespace VeryEasyPdf.Cli;

public static class MergeOrder
{
    public static string[] Choose(string[] files)
    {
        return MergeOrderForm.Show(files) ?? throw new OperationCanceledException();
    }
}
