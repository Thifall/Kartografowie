using System;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.Themes;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ThemeValidationTests
    {
        [Test]
        public void OptionalIllustrationsNeedBothCropsAndFallbackIsAlwaysRequired()
        {
            var theme = ScriptableObject.CreateInstance<ThemeDefinition>();
            theme.style = ScriptableObject.CreateInstance<DeskStyle>();
            theme.id = ThemeCatalog.Royal;
            var sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.zero);
            try
            {
                var all = Enum.GetValues(typeof(ThemeRole)).Cast<ThemeRole>()
                    .Select(role => new ThemeEntry { role = role, sprite = sprite }).ToArray();
                string[] Errors(params ThemeRole[] omit)
                {
                    theme.entries = all.Where(e => !omit.Contains(e.role)).ToArray();
                    return ThemeValidator.Check(theme, theme.id).ToArray();
                }
                Assert.IsEmpty(Errors());
                Assert.IsEmpty(Errors(ThemeRole.FarmsteadFull, ThemeRole.FarmsteadWide));
                Assert.IsNotEmpty(Errors(ThemeRole.FarmsteadWide));
                Assert.AreEqual(2, Errors(ThemeRole.FallbackFull, ThemeRole.FallbackWide).Length);
                foreach (var role in new[] { ThemeRole.Water, ThemeRole.PrimaryFocus, ThemeRole.SecondaryHover })
                    StringAssert.Contains(theme.id + ": Missing " + role, Errors(role).Single());
                theme.entries = new[] { default(ThemeEntry), new ThemeEntry { role = (ThemeRole)999 } };
                var errors = string.Join(",", ThemeValidator.Check(theme, theme.id));
                StringAssert.Contains("Empty Wood", errors);
                StringAssert.Contains("Unknown role 999", errors);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(sprite);
                UnityEngine.Object.DestroyImmediate(theme.style);
                UnityEngine.Object.DestroyImmediate(theme);
            }
        }
    }
}
