using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ActiveFocus;

internal sealed class SettingsDialog : Form
{
    readonly Button colorButton;
    readonly NumericUpDown thickness, opacity, interval, cornerRadius, focusDelay, fadeIn;
    readonly CheckBox traceFocus;
    readonly TextBox excludedProcesses, excludedClasses;
    readonly Action<Settings> applySettings;
    readonly BindingList<ForegroundObservation> foregroundHistory;
    ForegroundHistoryDialog historyDialog;

    Color overlayColor;
    Settings saved;
    readonly Button save = new Button { Text = "Save", AutoSize = true };
    readonly Button apply = new Button { Text = "Apply", AutoSize = true };

    internal SettingsDialog(Settings settings, Action<Settings> applySettings,
        BindingList<ForegroundObservation> foregroundHistory)
    {
        this.applySettings = applySettings;
        this.foregroundHistory = foregroundHistory;
        Text = "ActiveFocus Settings";
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Padding = new Padding(16),
            Dock = DockStyle.Fill
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        Controls.Add(layout);

        overlayColor = ColorTranslator.FromHtml(settings.Color);
        colorButton = new Button { AutoSize = true };
        UpdateColorButton();
        colorButton.Click += ChooseColor;

        thickness = Number(1, 60, settings.Thickness);
        opacity = Number(1, 100, settings.Opacity);
        interval = Number(50, 1000, settings.Interval);
        cornerRadius = Number(-1, 40, settings.CornerRadius);
        focusDelay = Number(0, 2000, settings.FocusDelay);
        fadeIn = Number(0, 2000, settings.FadeIn);
        traceFocus = new CheckBox { Text = "Log focus changes", AutoSize = true, Checked = settings.TraceFocus };
        excludedProcesses = ExclusionsBox("Excluded processes, one per line", settings.ExcludedProcesses);
        excludedClasses = ExclusionsBox("Excluded window classes, one per line", settings.ExcludedClasses);
        var history = new Button { Text = "Foreground history…", AutoSize = true };
        history.Click += (_, _) => OpenHistory();
        var exclusions = new GroupBox
        {
            Text = "Exclusions",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            Padding = new Padding(8),
            Margin = new Padding(3, 8, 3, 4)
        };
        var exclusionLayout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Dock = DockStyle.Fill
        };
        exclusionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        exclusionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var exclusionHint = new Label
        {
            Text = "Enter one name per line. Press Enter to start a new line.",
            AutoSize = true,
            Margin = new Padding(3, 3, 3, 6)
        };
        exclusionLayout.Controls.Add(exclusionHint, 0, exclusionLayout.RowCount++);
        exclusionLayout.SetColumnSpan(exclusionHint, 2);
        AddRow(exclusionLayout, "Process names", excludedProcesses);
        AddRow(exclusionLayout, "Window classes", excludedClasses);
        excludedProcesses.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        excludedClasses.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        history.Anchor = AnchorStyles.Right;
        exclusionLayout.Controls.Add(history, 1, exclusionLayout.RowCount++);
        exclusions.Controls.Add(exclusionLayout);

        AddRow(layout, "Color", colorButton);
        AddRow(layout, "Thickness (px)", thickness);
        AddRow(layout, "Glow opacity (%)", opacity);
        AddRow(layout, "Glow corner radius (−1 for auto)", cornerRadius);
        AddRow(layout, "Focus delay (ms)", focusDelay);
        AddRow(layout, "Glow fade-in (ms)", fadeIn);
        layout.Controls.Add(exclusions, 0, layout.RowCount++);
        layout.SetColumnSpan(exclusions, 2);
        AddRow(layout, "Polling interval (ms)", interval);
        AddRow(layout, "Diagnostics", traceFocus);

        saved = ReadSettings();
        foreach (var input in new Control[] { colorButton, thickness, opacity, interval, cornerRadius,
            focusDelay, fadeIn, excludedProcesses, excludedClasses })
            input.TextChanged += UpdateButtons;
        traceFocus.CheckedChanged += UpdateButtons;
        UpdateButtons(this, EventArgs.Empty);

        save.Click += (_, _) =>
        {
            if (ApplyChanges())
                DialogResult = DialogResult.OK;
        };
        apply.Click += (_, _) => ApplyChanges();
        var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
        AcceptButton = save;
        CancelButton = cancel;
        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 12, 0, 0),
            WrapContents = false
        };
        buttons.Controls.AddRange(new Control[] { apply, cancel, save });
        layout.Controls.Add(buttons, 0, layout.RowCount++);
        layout.SetColumnSpan(buttons, 2);
    }

    static TextBox ExclusionsBox(string label, string[] entries)
    {
        var box = new TextBox
        {
            AccessibleName = label,
            Multiline = true,
            AcceptsReturn = true,
            WordWrap = false,
            ScrollBars = ScrollBars.Both,
            Width = 350,
            Lines = entries ?? Array.Empty<string>()
        };
        // PreferredHeight includes one text line and the control's border.
        box.Height = box.PreferredHeight + 2 * box.Font.Height + SystemInformation.HorizontalScrollBarHeight;
        return box;
    }

    void OpenHistory()
    {
        if (historyDialog != null && !historyDialog.IsDisposed)
        {
            historyDialog.Activate();
            return;
        }
        historyDialog = new ForegroundHistoryDialog(foregroundHistory,
            name => AddExclusion(excludedProcesses, name),
            name => AddExclusion(excludedClasses, name)) { Icon = Icon };
        historyDialog.Show(this);
    }

    static void AddExclusion(TextBox box, string name)
    {
        name = name.Trim();
        if (Array.Exists(ReadExclusions(box), entry => string.Equals(entry, name, StringComparison.OrdinalIgnoreCase)))
            return;

        if (box.TextLength > 0 && !box.Text.EndsWith('\n'))
            box.AppendText(Environment.NewLine);
        box.AppendText(name);
        box.ScrollToCaret();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) historyDialog?.Dispose();
        base.Dispose(disposing);
    }

    static NumericUpDown Number(int minimum, int maximum, int value) =>
        new NumericUpDown { Minimum = minimum, Maximum = maximum, Value = value, Width = 85 };

    static void AddRow(TableLayoutPanel layout, string text, Control input)
    {
        int row = layout.RowCount++;
        layout.Controls.Add(new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        input.AccessibleName = text;
        input.Anchor = AnchorStyles.Left;
        layout.Controls.Add(input, 1, row);
    }

    void ChooseColor(object sender, EventArgs e)
    {
        using var picker = new ColorDialog { Color = overlayColor, FullOpen = true };
        if (picker.ShowDialog(this) == DialogResult.OK)
        {
            overlayColor = picker.Color;
            UpdateColorButton();
        }
    }

    string ColorHex => $"#{overlayColor.R:X2}{overlayColor.G:X2}{overlayColor.B:X2}";

    void UpdateColorButton()
    {
        colorButton.Text = ColorHex;
        colorButton.BackColor = overlayColor;
        colorButton.ForeColor = overlayColor.GetBrightness() < 0.5 ? Color.White : Color.Black;
    }

    void UpdateButtons(object sender, EventArgs e)
    {
        // Reading NumericUpDown.Value while typing commits partial input.
        static bool Changed(NumericUpDown input, int original) =>
            int.TryParse(input.Text, out int value) && Math.Clamp(value, input.Minimum, input.Maximum) != original;

        save.Enabled = apply.Enabled = ColorHex != saved.Color
            || Changed(thickness, saved.Thickness)
            || Changed(opacity, saved.Opacity)
            || Changed(interval, saved.Interval)
            || Changed(cornerRadius, saved.CornerRadius)
            || Changed(focusDelay, saved.FocusDelay)
            || Changed(fadeIn, saved.FadeIn)
            || traceFocus.Checked != saved.TraceFocus
            || !ReadExclusions(excludedProcesses).SequenceEqual(saved.ExcludedProcesses)
            || !ReadExclusions(excludedClasses).SequenceEqual(saved.ExcludedClasses);
    }

    Settings ReadSettings()
    {
        return new Settings
        {
            Color = ColorHex,
            Thickness = (int)thickness.Value,
            Opacity = (int)opacity.Value,
            Interval = (int)interval.Value,
            CornerRadius = (int)cornerRadius.Value,
            FocusDelay = (int)focusDelay.Value,
            FadeIn = (int)fadeIn.Value,
            TraceFocus = traceFocus.Checked,
            ExcludedProcesses = ReadExclusions(excludedProcesses),
            ExcludedClasses = ReadExclusions(excludedClasses)
        };
    }

    bool ApplyChanges()
    {
        var settings = ReadSettings();
        try
        {
            applySettings(settings);
            saved = settings;
            UpdateButtons(this, EventArgs.Empty);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
        {
            AppLog.Error(ex);
            MessageBox.Show(this, "Could not apply settings.\n\n" + ex.Message, Text,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        return true;
    }

    static string[] ReadExclusions(TextBox box) =>
        box.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
}
