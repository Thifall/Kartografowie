using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace Kartografowie
{
    // Keep the default tables available before Addressables starts, including on WebGL.
    public sealed class GameText : ScriptableObject
    {
        [SerializeField] private StringTable[] _tables;
        private static GameText _catalog;
        private static readonly CultureInfo Polish = CultureInfo.GetCultureInfo("pl-PL");
        private static readonly string[] Seasons =
            { "seasons.spring", "seasons.summer", "seasons.autumn", "seasons.winter" };
        private Dictionary<string, string> _entries;

        public static string Season(int index, bool asObject = false) =>
            Get(asObject ? Seasons[index] + ".object" : Seasons[index]);

        public static string Format(string key, params object[] values) =>
            string.Format(Polish, Get(key), values);

        public static string Get(string key)
        {
            if (!_catalog) _catalog = Resources.Load<GameText>("PolishCatalog");
            if (!_catalog) throw new InvalidOperationException("Missing Polish catalog.");
            if (_catalog._entries == null) _catalog.IndexTables();
            if (_catalog._entries.TryGetValue(key, out var value)) return value;
            throw new KeyNotFoundException(key);
        }

        private void OnEnable() => _entries = null;

        private void IndexTables()
        {
            var entries = new Dictionary<string, string>();
            foreach (var table in _tables)
            {
                if (table.LocaleIdentifier.Code != "pl") throw new InvalidOperationException(table.name);
                foreach (var entry in table.Values)
                {
                    if (string.IsNullOrWhiteSpace(entry.LocalizedValue))
                        throw new InvalidOperationException(entry.Key);
                    entries.Add(entry.Key, entry.LocalizedValue);
                }
            }
            _entries = entries;
        }
    }
}
