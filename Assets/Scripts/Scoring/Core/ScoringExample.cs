using System;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.General;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    [CreateAssetMenu(menuName = "Scoring/Example")]
    public sealed class ScoringExample : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public Vector2Int position;
            public CellType terrain;
            public bool ruins;
        }

        private const int Size = 11;
        [SerializeField] private string ruleKey;
        [SerializeField] private string descriptionKey;
        [SerializeField] private Vector2Int cropOrigin;
        [SerializeField] private Vector2Int cropSize = new(5, 3);
        [SerializeField] private Entry[] cells = Array.Empty<Entry>();

        public string RuleKey => ruleKey;
        public string DescriptionKey => descriptionKey;
        public RectInt Crop => new(cropOrigin, cropSize);

        public ScoringBoard BuildBoard()
        {
            var bounds = new RectInt(0, 0, Size, Size);
            if (!bounds.Contains(cropOrigin) || cropSize.x <= 0 || cropSize.y <= 0 ||
                Crop.xMax > Size || Crop.yMax > Size)
                throw Invalid("Invalid crop");
            if (string.IsNullOrWhiteSpace(descriptionKey)) throw Invalid("Missing description key");

            var entries = new Dictionary<Vector2Int, ScoringCell>();
            foreach (var entry in cells)
            {
                if (!bounds.Contains(entry.position)) throw Invalid($"Off map at {entry.position}");
                if (!entries.TryAdd(entry.position, new ScoringCell(entry.terrain, entry.ruins)))
                    throw Invalid($"Duplicate cell at {entry.position}");
            }
            return new ScoringBoard(Vector2Int.zero, Size, Size, p => entries.GetValueOrDefault(p));
        }

        public ScoreBreakdown Evaluate()
        {
            var rule = ScoreManager.RuleGroups().SelectMany(group => group).SingleOrDefault(r => r.Key == ruleKey);
            if (rule == null) throw Invalid($"Unknown rule {ruleKey}");
            return rule.Evaluate(BuildBoard());
        }

        private InvalidOperationException Invalid(string reason) => new($"{name}: {reason}");

#if UNITY_EDITOR
        [ContextMenu("Validate Example")]
        private void ValidateExample()
        {
            try { Debug.Log($"{name}: {Evaluate().Total}", this); }
            catch (InvalidOperationException error) { Debug.LogError(error.Message, this); }
        }
#endif
    }
}
