using System;
using Kartografowie.Themes;
using NUnit.Framework;

namespace Kartografowie.TestsEditorMode
{
    public class ThemePreferenceTests
    {
        [TestCase(null)]
        [TestCase("")]
        [TestCase("PixelChronicle ")]
        [TestCase("missing")]
        [TestCase("{")]
        public void InvalidPreferenceFallsBackWithoutWriting(string value)
        {
            var preference = new ThemePreference(() => value, _ => Assert.Fail("Unexpected write"));
            Assert.AreEqual(ThemeCatalog.Royal, preference.Read());
        }

        [Test]
        public void RestartPreservesChoiceAndRejectsUnknownValues()
        {
            string stored = null;
            ThemePreference Open() => new ThemePreference(() => stored, id => stored = id);
            Open().Save(ThemeCatalog.Pixel);
            Assert.Throws<ArgumentException>(() => Open().Save("invalid"));
            Assert.AreEqual(ThemeCatalog.Pixel, Open().Read());
        }
    }
}
