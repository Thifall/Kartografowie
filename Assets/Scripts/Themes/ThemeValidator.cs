using System;
using System.Collections.Generic;

namespace Kartografowie.Themes
{
    public static class ThemeValidator
    {
        public static List<string> Check(ThemeDefinition theme, string expectedId)
        {
            var errors = new List<string>();
            void Fail(string key) => errors.Add($"{expectedId}: {key}");
            if (!theme) { Fail("Missing definition"); return errors; }
            if (!ThemeCatalog.Contains(expectedId) || expectedId != theme.id) Fail("Invalid ID");
            if (!theme.style) Fail("Missing DeskStyle");

            var seen = new HashSet<ThemeRole>();
            foreach (var item in theme.entries ?? Array.Empty<ThemeEntry>())
            {
                if (!Enum.IsDefined(typeof(ThemeRole), item.role)) Fail($"Unknown role {item.role}");
                if (!seen.Add(item.role)) Fail($"Duplicate {item.role}");
                if (!item.sprite) Fail($"Empty {item.role}");
            }

            foreach (ThemeRole role in Enum.GetValues(typeof(ThemeRole)))
            {
                if (role == ThemeRole.FarmsteadFull || role == ThemeRole.FarmsteadWide) continue;
                if (!seen.Contains(role)) Fail($"Missing {role}");
            }
            if (seen.Contains(ThemeRole.FarmsteadFull) != seen.Contains(ThemeRole.FarmsteadWide))
                Fail("Incomplete FarmsteadFull/FarmsteadWide pair");
            return errors;
        }
    }
}
