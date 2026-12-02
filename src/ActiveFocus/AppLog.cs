using System;
using System.IO;

namespace ActiveFocus;

internal static class AppLog
{
    public static string Path => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ActiveFocus", "activefocus.log");
    public static void Error(Exception ex) => Write(ex.ToString());
    public static void Write(string text)
    {
        // Logging is best-effort and must not crash the overlay.
        try
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
            // Cap old logs to avoid unbounded growth when tracing is enabled.
            if (File.Exists(Path) && new FileInfo(Path).Length > 2 * 1024 * 1024)
                File.Move(Path, Path + ".old", true);
            File.AppendAllText(Path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {text}{Environment.NewLine}");
        }
        catch { }
    }
}
