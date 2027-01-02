using System;
using UnityEngine;

namespace Kartografowie.Themes
{
    public sealed class ThemePreference
    {
        private const string Key = "Kartografowie.VisualTheme";
        private readonly Func<string> read;
        private readonly Action<string> write;

        public ThemePreference() : this(() => PlayerPrefs.GetString(Key, ""), id =>
        {
            PlayerPrefs.SetString(Key, id);
            PlayerPrefs.Save();
        }) { }

        public ThemePreference(Func<string> read, Action<string> write)
        {
            this.read = read ?? throw new ArgumentNullException(nameof(read));
            this.write = write ?? throw new ArgumentNullException(nameof(write));
        }

        public string Read()
        {
            var id = read();
            return ThemeCatalog.Contains(id) ? id : ThemeCatalog.Royal;
        }

        public void Save(string id)
        {
            if (!ThemeCatalog.Contains(id)) throw new ArgumentException("Unknown theme", nameof(id));
            write(id);
        }
    }
}
