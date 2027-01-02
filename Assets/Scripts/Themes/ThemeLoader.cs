using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Kartografowie.Themes
{
    // One acquisition owns one release, even if the cached definition is shared.
    public interface IThemeSource
    {
        Task<ThemeDefinition> AcquireAsync(string id);
        void Release(ThemeDefinition definition);
    }

    public sealed class LocalThemeSource : IThemeSource
    {
        // Keep live definitions reachable during a Unity unused-assets sweep.
        private static readonly Dictionary<ThemeDefinition, int> Roots = new();

        public Sprite Thumbnail(string id) => Resources.Load<Sprite>(ThemeCatalog.PathFor(id, true));

        public async Task<ThemeDefinition> AcquireAsync(string id)
        {
            var request = Resources.LoadAsync<ThemeDefinition>(ThemeCatalog.PathFor(id));
            await request;
            var definition = request.asset as ThemeDefinition;
            if (!definition) throw new InvalidOperationException($"Missing theme: {id}");
            Roots.TryGetValue(definition, out var references);
            Roots[definition] = references + 1;
            return definition;
        }

        public void Release(ThemeDefinition definition)
        {
            if (--Roots[definition] > 0) return;
            Roots.Remove(definition);
            // Do not unload individual sprites or materials shared with other views.
            Resources.UnloadUnusedAssets();
        }
    }

    public sealed class ThemeLease : IDisposable
    {
        private IThemeSource source;
        private Dictionary<ThemeRole, Sprite> index;
        public ThemeDefinition Definition { get; private set; }

        internal ThemeLease(IThemeSource source, ThemeDefinition definition)
        {
            this.source = source;
            Definition = definition;
            index = definition.CreateIndex();
        }

        public Sprite this[ThemeRole role] =>
            (index ?? throw new ObjectDisposedException(nameof(ThemeLease)))[role];

        public Sprite Illustration(string cardId, bool wide)
        {
            var key = ThemeDefinition.Illustration(cardId, wide);
            if (index == null) throw new ObjectDisposedException(nameof(ThemeLease));
            return index.TryGetValue(key, out var sprite)
                ? sprite : this[ThemeDefinition.Illustration(null, wide)];
        }

        public void Dispose()
        {
            if (source == null) return;
            var owner = source;
            var definition = Definition;
            Definition = null;
            index = null;
            source = null;
            owner.Release(definition);
        }
    }

    // Main thread only. The caller keeps its active lease until all views have switched.
    public sealed class ThemeLoader
    {
        private readonly IThemeSource source;

        public ThemeLoader(IThemeSource source) =>
            this.source = source ?? throw new ArgumentNullException(nameof(source));

        public async Task<ThemeLease> PrepareAsync(string id, CancellationToken token = default)
        {
            if (!ThemeCatalog.Contains(id)) throw new ArgumentException("Unknown theme", nameof(id));
            token.ThrowIfCancellationRequested();
            // ResourceRequest cannot be interrupted. Drain it before discarding a cancelled result.
            var definition = await source.AcquireAsync(id);
            try
            {
                token.ThrowIfCancellationRequested();
                var errors = ThemeValidator.Check(definition, id);
                if (errors.Count != 0) throw new InvalidOperationException(string.Join("\n", errors));
                return new ThemeLease(source, definition);
            }
            catch
            {
                if (definition) source.Release(definition);
                throw;
            }
        }
    }
}
