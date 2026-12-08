using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ActiveFocus;

internal sealed class AboutDialog : Form
{
    private const string RepositoryUrl = "https://github.com/forrep/active-focus";
    private readonly Font titleFont;

    internal AboutDialog()
    {
        Text = "About ActiveFocus";
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;

        var version = typeof(AboutDialog).Assembly.GetName().Version;
        titleFont = new Font(Font.FontFamily, Font.Size + 5, FontStyle.Bold);

        var close = new Button { Text = "Close", AutoSize = true, DialogResult = DialogResult.OK };
        var content = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(16)
        };
        content.Controls.Add(new Label { Text = "ActiveFocus", AutoSize = true, Font = titleFont });
        content.Controls.Add(new Label { Text = $"Version {version.ToString(3)}", AutoSize = true });
        content.Controls.Add(new Label
        {
            Text = "Highlights the active window or monitor in Windows 11.",
            AutoSize = true,
            Margin = new Padding(3, 10, 3, 10)
        });
        content.Controls.Add(new Label { Text = "Copyright © 2026 Jun Hayama", AutoSize = true });
        content.Controls.Add(CreateLink("MIT License", RepositoryUrl + "/blob/main/LICENSE"));
        content.Controls.Add(CreateLink("GitHub repository", RepositoryUrl));
        content.Controls.Add(close);
        Controls.Add(content);
        AcceptButton = close;
        CancelButton = close;
    }

    private LinkLabel CreateLink(string label, string url)
    {
        var link = new LinkLabel { Text = label, AutoSize = true };
        link.LinkClicked += (_, _) =>
        {
            try
            {
                using var browser = Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Win32Exception ex)
            {
                AppLog.Error(ex);
                MessageBox.Show(this, "Could not open the link in your browser.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        return link;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) titleFont?.Dispose();
    }
}
