using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Kartografowie.Themes;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public sealed class ThemeLoadingTests
    {
        private sealed class Source : IThemeSource
        {
            public int Loads;
            public readonly List<ThemeDefinition> Released = new();
            public readonly TaskCompletionSource<ThemeDefinition> Pending = new();
            public Task<ThemeDefinition> AcquireAsync(string id)
            {
                Loads++;
                return id == ThemeCatalog.Royal
                    ? Task.FromResult(Resources.Load<ThemeDefinition>(ThemeCatalog.PathFor(id)))
                    : Pending.Task;
            }
            public void Release(ThemeDefinition definition) => Released.Add(definition);
        }

        [Test]
        public async Task CancellationDrainsPendingRequestWithoutReleasingActiveTheme()
        {
            var source = new Source();
            var loader = new ThemeLoader(source);
            using var active = await loader.PrepareAsync(ThemeCatalog.Royal);
            var pixel = Resources.Load<ThemeDefinition>(ThemeCatalog.PathFor(ThemeCatalog.Pixel));
            using var cancellation = new CancellationTokenSource();
            var next = loader.PrepareAsync(ThemeCatalog.Pixel, cancellation.Token);
            cancellation.Cancel();
            source.Pending.SetResult(pixel);
            try { await next; Assert.Fail("Cancelled request completed"); }
            catch (OperationCanceledException) { }
            CollectionAssert.AreEqual(new[] { pixel }, source.Released);
            Assert.AreSame(active[ThemeRole.FarmsteadFull], active.Illustration("farmstead", false));
            Assert.AreSame(active[ThemeRole.FallbackWide], active.Illustration("rift", true));
            Assert.AreEqual(2, source.Loads);
            var royal = active.Definition;
            active.Dispose();
            active.Dispose();
            CollectionAssert.AreEqual(new[] { pixel, royal }, source.Released);
            Assert.Throws<ObjectDisposedException>(() => active.Illustration("rift", false));
        }

        [Test]
        public async Task LocalSourceCanShareAnActiveDefinition()
        {
            var source = new LocalThemeSource();
            var loader = new ThemeLoader(source);
            foreach (var id in ThemeCatalog.Ids)
            {
                Assert.IsNotNull(source.Thumbnail(id));
                using var first = await loader.PrepareAsync(id);
                using var second = await loader.PrepareAsync(id);
                Assert.AreSame(first.Definition, second.Definition);
                first.Dispose();
                Assert.IsNotNull(second[ThemeRole.Forest]);
            }
        }

        [Test]
        public async Task InvalidCandidateIsReleasedExactlyOnce()
        {
            var source = new Source();
            var invalid = ScriptableObject.CreateInstance<ThemeDefinition>();
            try
            {
                source.Pending.SetResult(invalid);
                try { await new ThemeLoader(source).PrepareAsync(ThemeCatalog.Pixel); Assert.Fail(); }
                catch (InvalidOperationException) { }
                CollectionAssert.AreEqual(new[] { invalid }, source.Released);
            }
            finally { UnityEngine.Object.DestroyImmediate(invalid); }
        }
    }
}
