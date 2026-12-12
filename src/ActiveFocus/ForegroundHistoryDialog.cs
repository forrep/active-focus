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

    internal ForegroundHistoryDialog(BindingList<ForegroundObservation> observations,
        Action<string> excludeProcess, Action<string> excludeClass)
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
            MultiSelect = false,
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
        var add = new Button { Text = "Add to exclusions", AutoSize = true, Enabled = false };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        toolbar.Controls.AddRange(new Control[] { alwaysOnTop, add });

        Action<string> SelectedAction()
        {
            if (grid.CurrentCell?.Value is not string value || string.IsNullOrWhiteSpace(value))
                return null;
            return grid.CurrentCell.OwningColumn.DataPropertyName switch
            {
                nameof(ForegroundObservation.ProcessName) => excludeProcess,
                nameof(ForegroundObservation.WindowClass) => excludeClass,
                _ => null
            };
        }

        grid.CurrentCellChanged += (_, _) => add.Enabled = SelectedAction() != null;
        grid.DataBindingComplete += (_, _) => add.Enabled = SelectedAction() != null;
        add.Click += (_, _) => SelectedAction()?.Invoke((string)grid.CurrentCell.Value);
        Controls.Add(grid);
        Controls.Add(toolbar);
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
