using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ActiveFocus;

internal sealed class SettingsDialog : Form
{
    readonly ComboBox mode;
    readonly ComboBox style;
    readonly Button colorButton;
    readonly NumericUpDown thickness, opacity, interval, cornerRadius, focusDelay, fadeIn;
    readonly CheckBox traceFocus;
    readonly Action<Settings> applySettings;
    Color overlayColor;

    internal SettingsDialog(Settings settings, Action<Settings> applySettings)
    {
        this.applySettings = applySettings;
        Text = "ActiveFocus Settings";
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;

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

        mode = Choice(Settings.Is(settings.Mode, "Window"), "Active window", "Active monitor");
        style = Choice(Settings.Is(settings.Style, "Glow"), "Top glow", "Full border");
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

        AddRow(layout, "Highlight", mode);
        AddRow(layout, "Style", style);
        AddRow(layout, "Color", colorButton);
        AddRow(layout, "Thickness (px)", thickness);
        AddRow(layout, "Glow opacity (%)", opacity);
        AddRow(layout, "Polling interval (ms)", interval);
        AddRow(layout, "Glow corner radius (−1 for auto)", cornerRadius);
        AddRow(layout, "Focus delay (ms)", focusDelay);
        AddRow(layout, "Glow fade-in (ms)", fadeIn);
        AddRow(layout, "Diagnostics", traceFocus);

        var save = new Button { Text = "Save", AutoSize = true };
        save.Click += (_, _) =>
        {
            if (ApplyChanges())
                DialogResult = DialogResult.OK;
        };
        var apply = new Button { Text = "Apply", AutoSize = true };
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

    static ComboBox Choice(bool firstSelected, string first, string second)
    {
        var choice = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
        choice.Items.AddRange(new object[] { first, second });
        choice.SelectedIndex = firstSelected ? 0 : 1;
        return choice;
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

    bool ApplyChanges()
    {
        var settings = new Settings
        {
            Mode = mode.SelectedIndex == 0 ? "Window" : "Monitor",
            Style = style.SelectedIndex == 0 ? "Glow" : "Border",
            Color = ColorHex,
            Thickness = (int)thickness.Value,
            Opacity = (int)opacity.Value,
            Interval = (int)interval.Value,
            CornerRadius = (int)cornerRadius.Value,
            FocusDelay = (int)focusDelay.Value,
            FadeIn = (int)fadeIn.Value,
            TraceFocus = traceFocus.Checked
        };
        try
        {
            applySettings(settings);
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
}
