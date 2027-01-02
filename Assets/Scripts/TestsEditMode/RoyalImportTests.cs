using Kartografowie.Themes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class RoyalImportTests
    {
        [Test]
        public void DefinitionContainsTheApprovedSample()
        {
            const string id = ThemeCatalog.Royal;
            var theme = Resources.Load<ThemeDefinition>(ThemeCatalog.PathFor(id));
            Assert.IsEmpty(ThemeValidator.Check(theme, id));
            var index = theme.CreateIndex();
            Assert.AreEqual(58, index.Count);
            foreach (var item in index)
            {
                var path = AssetDatabase.GetAssetPath(item.Value);
                Assert.AreEqual($"Assets/ThemeArt/{id}/{item.Key}.png", path);
                Assert.AreEqual(FilterMode.Bilinear, item.Value.texture.filterMode, path);
                Assert.AreEqual(1, item.Value.texture.mipmapCount, path);
            }

            Assert.AreEqual(1024, index[ThemeRole.FarmsteadFull].texture.width);
            Assert.AreEqual(288, index[ThemeRole.FarmsteadWide].texture.height);
            var thumbnail = Resources.Load<Sprite>(ThemeCatalog.PathFor(id, true));
            Assert.IsNotNull(thumbnail);
            Assert.AreEqual(320, thumbnail.texture.width);
            Assert.AreEqual(1, AssetDatabase.GetDependencies(AssetDatabase.GetAssetPath(thumbnail)).Length);
        }
    }
}
