using System.IO;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ActiveFocus.Tests;

[TestClass]
public sealed class SettingsTests
{
    [TestMethod]
    public void OlderSettingsKeepSavedValuesAndDefaultToNoExclusions()
    {
        Settings settings = Settings.Parse("""{"mode":"monitor","Thickness":32}""");

        Assert.AreEqual(32, settings.Thickness);
        Assert.AreEqual(200, settings.FadeIn);
        Assert.IsFalse(settings.IsExcluded("explorer", "CabinetWClass"));
    }

    [TestMethod]
    [DataRow("Window", "Border")]
    [DataRow("Monitor", "Glow")]
    [DataRow("OldMode", "OldStyle")]
    public void LegacyModeAndStyleAreIgnoredWhileGlowSettingsArePreserved(string mode, string style)
    {
        Settings settings = Settings.Parse($$"""
            {
              "Mode":"{{mode}}", "Style":"{{style}}", "Color":"#102030",
              "Thickness":31, "Opacity":48, "Interval":150, "CornerRadius":12,
              "FocusDelay":25, "FadeIn":300, "TraceFocus":true,
              "ExcludedProcesses":["notepad"], "ExcludedClasses":["CabinetWClass"]
            }
            """);

        using var saved = JsonDocument.Parse(JsonSerializer.Serialize(settings));
        Assert.IsFalse(saved.RootElement.TryGetProperty("Mode", out _));
        Assert.IsFalse(saved.RootElement.TryGetProperty("Style", out _));
        Assert.AreEqual("#102030", settings.Color);
        Assert.AreEqual(31, settings.Thickness);
        Assert.AreEqual(48, settings.Opacity);
        Assert.AreEqual(150, settings.Interval);
        Assert.AreEqual(12, settings.CornerRadius);
        Assert.AreEqual(25, settings.FocusDelay);
        Assert.AreEqual(300, settings.FadeIn);
        Assert.IsTrue(settings.TraceFocus);
        Assert.IsTrue(settings.IsExcluded("NOTEPAD", ""));
        Assert.IsTrue(settings.IsExcluded("", "CabinetWClass"));
    }

    [TestMethod]
    [DataRow("NOTEPAD", "Other", true)]
    [DataRow("other", "cabinetwclass", true)]
    [DataRow("notepad-helper", "CabinetWClassExtra", false)]
    [DataRow("", "", false)]
    public void ExclusionsMatchEitherNameExactlyAndIgnoreCase(string process, string windowClass, bool excluded)
    {
        Settings settings = Settings.Parse("""
            {"ExcludedProcesses":[" notepad "], "ExcludedClasses":["CabinetWClass"]}
            """);

        Assert.AreEqual(excluded, settings.IsExcluded(process, windowClass));
    }

    [TestMethod]
    [DataRow("""{"Thickness":0}""")]
    [DataRow("""{"Opacity":101}""")]
    [DataRow("""{"FadeIn":-1}""")]
    [DataRow("""{"Color":"blue"}""")]
    public void InvalidSettingValuesAreRejected(string json)
    {
        Assert.ThrowsExactly<InvalidDataException>(() => Settings.Parse(json));
    }
}
