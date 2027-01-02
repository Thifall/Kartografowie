using System;
using System.Collections.Generic;

namespace Kartografowie.Themes
{
    public static class ThemeCatalog
    {
        public const string Royal = "RoyalCartographer";
        public const string Pixel = "PixelChronicle";
        public static IReadOnlyList<string> Ids { get; } = Array.AsReadOnly(new[] { Royal, Pixel });
        public static bool Contains(string id) => id == Royal || id == Pixel;

        public static string PathFor(string id, bool thumbnail = false)
        {
            if (!Contains(id)) throw new ArgumentException("Unknown theme", nameof(id));
            return "Themes/" + id + (thumbnail ? "/Thumbnail" : "/Definition");
        }
    }
}
