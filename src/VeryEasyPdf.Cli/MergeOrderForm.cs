using System.Drawing;
using System.Windows.Forms;

namespace VeryEasyPdf.Cli;

public sealed class MergeOrderForm : Form
{
    private readonly ListView list = new();
    private readonly ComboBox sortBox = new();
    private readonly CheckBox descending = new();

    public string[] Result =>
        list.Items.Cast<ListViewItem>().Select(item => (string)item.Tag!).ToArray();

    public MergeOrderForm(string[] files)
    {
        Text = "VeryEasyPdf - Merge order";
        Size = new Size(780, 500);
        MinimumSize = new Size(620, 380);
        StartPosition = FormStartPosition.CenterScreen;

        list.View = View.Details;
        list.FullRowSelect = true;
        list.MultiSelect = false;
        list.HideSelection = false;
        list.AllowDrop = true;
        list.Dock = DockStyle.Fill;
        list.Columns.Add("#", 40);
        list.Columns.Add("Name", 380);
        list.Columns.Add("Modified", 140);
        list.Columns.Add("Size", 80);
        list.ItemDrag += (s, e) => list.DoDragDrop(e.Item!, DragDropEffects.Move);
        list.DragEnter += (s, e) => e.Effect = DragDropEffects.Move;
        list.DragOver += (s, e) => e.Effect = DragDropEffects.Move;
        list.DragDrop += OnDragDrop;

        var side = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 124,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(8)
        };
        var up = new Button { Text = "Move up", Width = 100, Height = 32 };
        var down = new Button { Text = "Move down", Width = 100, Height = 32 };
        up.Click += (s, e) => Move(-1);
        down.Click += (s, e) => Move(1);
        side.Controls.AddRange(new Control[] { up, down });

        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(8)
        };
        var label = new Label { Text = "Sort by:", AutoSize = true, Margin = new Padding(0, 7, 6, 0) };
        sortBox.DropDownStyle = ComboBoxStyle.DropDownList;
        sortBox.Items.AddRange(new object[] { "Name", "Date modified", "Date created", "Size" });
        sortBox.SelectedIndex = 0;
        descending.Text = "Descending";
        descending.AutoSize = true;
        descending.Margin = new Padding(12, 6, 12, 0);
        var apply = new Button { Text = "Apply sort", AutoSize = true };
        apply.Click += (s, e) => ApplySort();
        var tip = new Label
        {
            Text = "Drag rows or use the buttons to reorder",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(16, 7, 0, 0)
        };
        top.Controls.AddRange(new Control[] { label, sortBox, descending, apply, tip });

        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Padding = new Padding(8)
        };
        var merge = new Button { Text = "Merge", Width = 100, Height = 32, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Cancel", Width = 100, Height = 32, DialogResult = DialogResult.Cancel };
        bottom.Controls.AddRange(new Control[] { merge, cancel });
        AcceptButton = merge;
        CancelButton = cancel;

        Controls.Add(list);
        Controls.Add(side);
        Controls.Add(top);
        Controls.Add(bottom);

        Fill(files);
    }

    public static string[]? Show(string[] files)
    {
        string[]? result = null;

        var thread = new Thread(() =>
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var form = new MergeOrderForm(files);
            form.TopMost = true;
            if (form.ShowDialog() == DialogResult.OK)
                result = form.Result;
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        return result;
    }

    private void Fill(IEnumerable<string> files)
    {
        list.BeginUpdate();
        list.Items.Clear();

        foreach (string file in files)
        {
            var info = new FileInfo(file);
            var item = new ListViewItem("") { Tag = file };
            item.SubItems.Add(info.Name);
            item.SubItems.Add(info.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
            item.SubItems.Add(FormatSize(info.Length));
            list.Items.Add(item);
        }

        list.EndUpdate();
        Renumber();
    }

    private void Renumber()
    {
        for (int i = 0; i < list.Items.Count; i++)
            list.Items[i].Text = (i + 1).ToString();
    }

    private void ApplySort()
    {
        IEnumerable<string> items = Result;

        IOrderedEnumerable<string> sorted = sortBox.SelectedIndex switch
        {
            0 => items.OrderBy(f => Path.GetFileName(f), new NaturalStringComparer()),
            1 => items.OrderBy(f => File.GetLastWriteTime(f)),
            2 => items.OrderBy(f => File.GetCreationTime(f)),
            _ => items.OrderBy(f => new FileInfo(f).Length)
        };

        Fill(descending.Checked ? sorted.Reverse().ToList() : sorted.ToList());
    }

    private void Move(int delta)
    {
        if (list.SelectedItems.Count == 0)
            return;

        ListViewItem item = list.SelectedItems[0];
        int target = item.Index + delta;
        if (target < 0 || target >= list.Items.Count)
            return;

        list.Items.Remove(item);
        list.Items.Insert(target, item);
        item.Selected = true;
        item.EnsureVisible();
        Renumber();
        list.Focus();
    }

    private void OnDragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(typeof(ListViewItem)) is not ListViewItem dragged)
            return;

        Point point = list.PointToClient(new Point(e.X, e.Y));
        ListViewItem? target = list.GetItemAt(point.X, point.Y);
        if (target == null || target == dragged)
            return;

        int index = target.Index;
        list.Items.Remove(dragged);
        list.Items.Insert(index, dragged);
        dragged.Selected = true;
        Renumber();
    }

    private static string FormatSize(long bytes) => bytes switch
    {
        >= 1_048_576 => $"{bytes / 1_048_576.0:0.0} MB",
        >= 1024 => $"{bytes / 1024.0:0} KB",
        _ => $"{bytes} B"
    };
}
