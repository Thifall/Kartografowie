using System;
using NUnit.Framework;
using Kartografowie.Themes;

namespace Kartografowie.TestsEditorMode
{
    public class ThemeContractTests
    {
        [Test]
        public void RolesAreUniqueAndPathsDoNotIncludeUnknownThemes()
        {
            var roles = Enum.GetValues(typeof(ThemeRole));
            Assert.AreEqual(58, roles.Length);
            CollectionAssert.AllItemsAreUnique(roles);
            foreach (var id in ThemeCatalog.Ids)
                Assert.AreNotEqual(ThemeCatalog.PathFor(id), ThemeCatalog.PathFor(id, true));
            Assert.Throws<ArgumentException>(() => ThemeCatalog.PathFor("../Data"));
        }

        [Test]
        public void DuplicateRolesCannotSilentlyOverrideArt()
        {
            var theme = UnityEngine.ScriptableObject.CreateInstance<ThemeDefinition>();
            try
            {
                theme.entries = new[] { new ThemeEntry(), new ThemeEntry() };
                Assert.Throws<ArgumentException>(() => theme.CreateIndex());
            }
            finally { UnityEngine.Object.DestroyImmediate(theme); }
        }
    }
}
