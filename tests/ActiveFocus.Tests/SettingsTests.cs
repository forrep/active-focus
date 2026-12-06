using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ActiveFocus.Tests;

[TestClass]
public sealed class SettingsTests
{
    [TestMethod]
    public void OlderSettingsKeepSavedValuesAndDefaultToNoExclusions()
    {
        Settings settings = Settings.Parse("""{"mode":"monitor","Thickness":32}""");

        Assert.AreEqual("monitor", settings.Mode);
        Assert.AreEqual(32, settings.Thickness);
        Assert.AreEqual(200, settings.FadeIn);
        Assert.IsFalse(settings.IsExcluded("explorer", "CabinetWClass"));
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
    [DataRow("""{"Mode":"Desktop"}""")]
    [DataRow("""{"Color":"blue"}""")]
    public void InvalidSettingValuesAreRejected(string json)
    {
        Assert.ThrowsExactly<InvalidDataException>(() => Settings.Parse(json));
    }
}
