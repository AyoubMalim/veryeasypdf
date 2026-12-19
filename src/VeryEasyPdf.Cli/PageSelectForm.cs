using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VeryEasyPdf.Core;

namespace VeryEasyPdf.Cli;

public sealed class PageSelectForm : Form
{
    private const int ThumbWidth = 110;
    private const int ThumbHeight = 150;

    private readonly ListView list = new();
    private readonly ImageList images = new();
    private readonly TextBox rangeBox = new();
    private readonly Button action = new();
    private readonly Label status = new();
    private readonly string path;
    private readonly int pageCount;

    public PageSelectForm(string path, string actionText)
    {
        this.path = path;
        pageCount = PdfThumbnails.PageCount(path);

        Text = $"VeryEasyPdf - {Path.GetFileName(path)}";
        Size = new Size(820, 600);
        MinimumSize = new Size(560, 400);
        StartPosition = FormStartPosition.CenterScreen;

        images.ImageSize = new Size(ThumbWidth, ThumbHeight);
        images.ColorDepth = ColorDepth.Depth32Bit;
        var blank = new Bitmap(ThumbWidth, ThumbHeight);
        using (var g = Graphics.FromImage(blank))
            g.Clear(Color.WhiteSmoke);
        for (int i = 0; i < pageCount; i++)
            images.Images.Add(blank);

        list.View = View.LargeIcon;
        list.LargeImageList = images;
        list.MultiSelect = true;
        list.HideSelection = false;
        list.Dock = DockStyle.Fill;
        for (int i = 0; i < pageCount; i++)
            list.Items.Add(new ListViewItem($"Page {i + 1}", i));
        list.SelectedIndexChanged += (s, e) => UpdateStatus();

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        var label = new Label { Text = "Pages:", AutoSize = true, Margin = new Padding(0, 7, 6, 0) };
        rangeBox.Width = 160;
        var select = new Button { Text = "Select", AutoSize = true };
        var selectAll = new Button { Text = "Select all", AutoSize = true };
        var clear = new Button { Text = "Clear", AutoSize = true };
        var hint = new Label
        {
            Text = "Example: 1-3,5,8-",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(12, 7, 0, 0)
        };
        select.Click += (s, e) => SelectRange();
        rangeBox.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SelectRange();
            }
        };
        selectAll.Click += (s, e) =>
        {
            foreach (ListViewItem item in list.Items)
                item.Selected = true;
            list.Focus();
        };
        clear.Click += (s, e) =>
        {
            list.SelectedIndices.Clear();
            list.Focus();
        };
        top.Controls.AddRange(new Control[] { label, rangeBox, select, selectAll, clear, hint });

        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Padding = new Padding(8)
        };
        action.Text = actionText;
        action.AutoSize = true;
        action.MinimumSize = new Size(140, 32);
        action.DialogResult = DialogResult.OK;
        action.Enabled = false;
        var cancel = new Button { Text = "Cancel", Width = 100, Height = 32, DialogResult = DialogResult.Cancel };
        status.AutoSize = true;
        status.Margin = new Padding(12, 9, 0, 0);
        bottom.Controls.AddRange(new Control[] { action, cancel, status });
        CancelButton = cancel;

        Controls.Add(list);
        Controls.Add(top);
        Controls.Add(bottom);

        UpdateStatus();
    }

    public static int[]? Show(string path, string actionText)
    {
        int[]? result = null;

        var thread = new Thread(() =>
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var form = new PageSelectForm(path, actionText);
            form.TopMost = true;
            if (form.ShowDialog() == DialogResult.OK)
                result = form.list.SelectedIndices.Cast<int>().OrderBy(i => i).ToArray();
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        return result;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        LoadThumbnails();
    }

    private void LoadThumbnails()
    {
        for (int i = 0; i < pageCount; i++)
        {
            if (IsDisposed)
                return;

            try
            {
                byte[] png = PdfThumbnails.Render(path, i, 40);
                using var stream = new MemoryStream(png);
                using var source = new Bitmap(stream);
                using Bitmap fitted = Fit(source);
                images.Images[i] = fitted;
                list.RedrawItems(i, i, false);
            }
            catch (Exception)
            {
                continue;
            }

            Application.DoEvents();
        }
    }

    private static Bitmap Fit(Image source)
    {
        double scale = Math.Min((ThumbWidth - 6.0) / source.Width, (ThumbHeight - 6.0) / source.Height);
        int width = (int)(source.Width * scale);
        int height = (int)(source.Height * scale);
        int x = (ThumbWidth - width) / 2;
        int y = (ThumbHeight - height) / 2;

        var canvas = new Bitmap(ThumbWidth, ThumbHeight);
        using var g = Graphics.FromImage(canvas);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.FillRectangle(Brushes.White, x, y, width, height);
        g.DrawImage(source, x, y, width, height);
        g.DrawRectangle(Pens.Silver, x, y, width - 1, height - 1);
        return canvas;
    }

    private void SelectRange()
    {
        try
        {
            int[] pages = PageRanges.Parse(rangeBox.Text, pageCount);
            list.SelectedIndices.Clear();
            foreach (int page in pages)
                list.SelectedIndices.Add(page);
            if (pages.Length > 0)
                list.EnsureVisible(pages[0]);
            list.Focus();
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            MessageBox.Show(this, ex.Message, "Invalid pages", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateStatus()
    {
        int count = list.SelectedIndices.Count;
        status.Text = $"{count} of {pageCount} selected";
        action.Enabled = count > 0;
    }
}

