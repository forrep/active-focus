using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ActiveFocus;

internal sealed record ForegroundObservation(DateTime Time, IntPtr Window, string ProcessName, string WindowClass)
{
    public string WindowHandle => $"0x{Window.ToInt64():X}";
}

internal sealed class ForegroundHistoryDialog : Form
{
    readonly Font headerFont;

    internal ForegroundHistoryDialog(BindingList<ForegroundObservation> observations)
    {
        Text = "Foreground history";
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        ClientSize = new Size(690, 380);

        var alwaysOnTop = new CheckBox
        {
            Text = "Always on top",
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(8, 5, 8, 5)
        };
        alwaysOnTop.CheckedChanged += (_, _) => TopMost = alwaysOnTop.Checked;

        headerFont = new Font(Font, FontStyle.Bold);
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.CellSelect,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = headerFont,
                BackColor = SystemColors.Control,
                ForeColor = SystemColors.ControlText,
                Padding = new Padding(3, 4, 3, 4)
            },
            ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText
        };
        AddColumn(grid, "Time", nameof(ForegroundObservation.Time), 110);
        grid.Columns[0].DefaultCellStyle.Format = "HH:mm:ss.fff";
        AddColumn(grid, "Process", nameof(ForegroundObservation.ProcessName), 160);
        AddColumn(grid, "Window class", nameof(ForegroundObservation.WindowClass), 230);
        grid.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        AddColumn(grid, "HWND", nameof(ForegroundObservation.WindowHandle), 105);
        Controls.Add(grid);
        Controls.Add(alwaysOnTop);
        grid.DataSource = observations;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) headerFont?.Dispose();
    }

    static void AddColumn(DataGridView grid, string header, string property, int width)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }
}
