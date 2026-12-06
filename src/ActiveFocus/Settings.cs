using System;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ActiveFocus;

internal sealed class Settings
{
    private const string FileName = "settings.json";

    public Settings() { }
    public string Mode { get; set; } = "Window";
    public string Style { get; set; } = "Glow";
    public int Thickness { get; set; } = 20;
    public string Color { get; set; } = "#397BFF";
    public int Opacity { get; set; } = 70;
    public int Interval { get; set; } = 100;
    public int CornerRadius { get; set; } = -1;
    public int FocusDelay { get; set; } = 0;
    public int FadeIn { get; set; } = 200;
    public bool TraceFocus { get; set; } = false;
    public string[] ExcludedProcesses { get; set; } = Array.Empty<string>();
    public string[] ExcludedClasses { get; set; } = Array.Empty<string>();

    internal bool IsExcluded(string process, string windowClass) =>
        Matches(ExcludedProcesses, process) || Matches(ExcludedClasses, windowClass);

    static bool Matches(string[] exclusions, string value) =>
        value.Length > 0 && exclusions != null &&
        Array.Exists(exclusions, entry => Is(entry?.Trim(), value));

    static string GetPath()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrEmpty(localAppData))
            throw new InvalidOperationException("Windows did not provide a Local AppData directory.");

        return Path.Combine(localAppData, "ActiveFocus", FileName);
    }

    public static Settings Load()
    {
        string path = GetPath();
        if (File.Exists(path))
            return Parse(File.ReadAllText(path));

        Settings settings = new Settings();
        settings.Save(overwrite: false);
        return settings;
    }

    public void Save(bool overwrite = true)
    {
        Validate();
        string path = GetPath();
        string directory = Path.GetDirectoryName(path);
        Directory.CreateDirectory(directory);
        string temporaryPath = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(this, new JsonSerializerOptions
                { WriteIndented = true }) + Environment.NewLine);
            File.Move(temporaryPath, path, overwrite);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    internal static Settings Parse(string json)
    {
        Settings s = JsonSerializer.Deserialize<Settings>(json, new JsonSerializerOptions
            { PropertyNameCaseInsensitive = true }) ?? throw new InvalidDataException("settings.json must contain an object.");
        s.Validate();
        return s;
    }

    void Validate()
    {
        if (!Is(Mode, "Window") && !Is(Mode, "Monitor")) throw new InvalidDataException("Mode must be Window or Monitor.");
        if (!Is(Style, "Glow") && !Is(Style, "Border")) throw new InvalidDataException("Style must be Glow or Border.");
        if (Color == null || !Regex.IsMatch(Color, @"\A#[0-9a-fA-F]{6}\z")) throw new InvalidDataException("Color must be #RRGGBB.");
        Range(nameof(Thickness), Thickness, 1, 60);
        Range(nameof(Opacity), Opacity, 1, 100);
        Range(nameof(Interval), Interval, 50, 1000);
        Range(nameof(CornerRadius), CornerRadius, -1, 40);
        Range(nameof(FocusDelay), FocusDelay, 0, 2000);
        Range(nameof(FadeIn), FadeIn, 0, 2000);
    }
    public static bool Is(string value, string expected) => string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);
    static void Range(string name, int value, int min, int max)
    {
        if (value < min || value > max) throw new InvalidDataException($"{name} must be between {min} and {max}.");
    }
}
