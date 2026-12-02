using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ActiveFocus;

internal sealed class Settings
{
    public Settings() { }
    public string Mode { get; set; } = "Window";
    public string Style { get; set; } = "Glow";
    public int Thickness { get; set; } = 14;
    public string Color { get; set; } = "#397BFF";
    public int Opacity { get; set; } = 70;
    public int Interval { get; set; } = 100;
    public int CornerRadius { get; set; } = -1;
    public int FocusDelay { get; set; } = 50;
    public int FadeIn { get; set; } = 160;
    public bool TraceFocus { get; set; } = false;

    public static Settings Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "settings.json");
        Settings s = File.Exists(path)
            ? JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), new JsonSerializerOptions
                { PropertyNameCaseInsensitive = true }) ?? throw new InvalidDataException("settings.json must contain an object.")
            : new Settings();
        if (!Is(s.Mode, "Window") && !Is(s.Mode, "Monitor")) throw new InvalidDataException("Mode must be Window or Monitor.");
        if (!Is(s.Style, "Glow") && !Is(s.Style, "Border")) throw new InvalidDataException("Style must be Glow or Border.");
        if (s.Color == null || !Regex.IsMatch(s.Color, @"\A#[0-9a-fA-F]{6}\z")) throw new InvalidDataException("Color must be #RRGGBB.");
        Range(nameof(Thickness), s.Thickness, 1, 60);
        Range(nameof(Opacity), s.Opacity, 1, 100);
        Range(nameof(Interval), s.Interval, 50, 1000);
        Range(nameof(CornerRadius), s.CornerRadius, -1, 40);
        Range(nameof(FocusDelay), s.FocusDelay, 0, 2000);
        Range(nameof(FadeIn), s.FadeIn, 0, 2000);
        return s;
    }
    public static bool Is(string value, string expected) => string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);
    static void Range(string name, int value, int min, int max)
    {
        if (value < min || value > max) throw new InvalidDataException($"{name} must be between {min} and {max}.");
    }
}
