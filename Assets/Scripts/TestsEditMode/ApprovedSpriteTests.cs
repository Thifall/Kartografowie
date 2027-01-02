using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Kartografowie.Themes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public sealed class ApprovedSpriteTests
    {
        [TestCase(ThemeCatalog.Royal, 1)]
        [TestCase(ThemeCatalog.Pixel, 2)]
        public void RolePathAndContentMatchTheReviewedSprite(string id, int column)
        {
            var root = Path.GetDirectoryName(Application.dataPath);
            var baseline = File.ReadAllLines(Path.Combine(root, "docs/themes/ApprovedSprites.tsv"));
            Assert.AreEqual(id, baseline[0].Split('\t')[column]);
            var index = Resources.Load<ThemeDefinition>(ThemeCatalog.PathFor(id)).CreateIndex();
            var seen = new HashSet<ThemeRole>();
            using var sha = SHA256.Create();
            for (int i = 1; i < baseline.Length; i++)
            {
                var fields = baseline[i].Split('\t');
                var role = (ThemeRole)Enum.Parse(typeof(ThemeRole), Path.GetFileName(fields[0]));
                Assert.IsTrue(seen.Add(role), $"Duplicate role {role}");
                var path = $"Assets/ThemeArt/{id}/{fields[0]}.png";
                Assert.AreEqual(path, AssetDatabase.GetAssetPath(index[role]), role.ToString());
                var hash = sha.ComputeHash(File.ReadAllBytes(Path.Combine(root, path)));
                Assert.AreEqual(fields[column], BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant(), path);
            }

            CollectionAssert.AreEquivalent(index.Keys, seen);
            Assert.AreEqual(seen.Count, Directory.GetFiles(Path.Combine(root, "Assets/ThemeArt", id),
                "*.png", SearchOption.AllDirectories).Length);
        }
    }
}
