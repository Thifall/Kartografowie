using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Events;
using Kartografowie.General;
using Kartografowie.Shapes;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public class CoinTracker : System.IDisposable
    {
        private readonly OnCoinAddedEventSO _onCoinAddedEvent;
        private readonly GridManager _gridManager;
        private readonly HashSet<Vector2Int> _visitedMountains = new();

        private readonly ShapeDrawnEventSO source;
        public void Subscribe()
        {
            source.OnShapeDrawn -= OnShapeDrawn;
            source.OnShapeDrawn += OnShapeDrawn;
        }

        public void Dispose() => source.OnShapeDrawn -= OnShapeDrawn;

        private readonly List<ScoreContribution> awards = new();
        private readonly System.Func<string> currentCardId;
        internal bool HasPaid(Vector2Int p) => _visitedMountains.Contains(p);
        public int CoinsCount => awards.Count;
        internal IEnumerable<ScoreContribution> Awards => awards.AsReadOnly();

        public CoinTracker(ShapeDrawnEventSO drawnEventSO, OnCoinAddedEventSO onCoinAddedEvent, GridManager gridManager,
            System.Func<string> currentCardId = null)
        {
            this.currentCardId = currentCardId;
            source = drawnEventSO;
            Subscribe();
            _onCoinAddedEvent = onCoinAddedEvent;
            _gridManager = gridManager;
        }

        private void OnShapeDrawn(ShapeOption shape)
        {
            if (shape != null && shape.GrantsCoin)
            {
                AddCoin(ScoreGeometry.CardCoin, System.Array.Empty<Vector2Int>(), currentCardId?.Invoke());
            }

            foreach (var pair in _gridManager.GetSquares(c => c.CurrentCellType == CellType.Mountain))
            {
                var p = pair.Key;
                if (_visitedMountains.Contains(p)) continue;
                if (Generals.Directions.Any(d => _gridManager.TryGetCell(p + d, out var neighbor)
                    && neighbor.CurrentCellType == CellType.Default)) continue;
                _visitedMountains.Add(p);
                AddCoin(ScoreGeometry.MountainCoin, new[] { p });
            }
        }

        private void AddCoin(ScoreGeometry geometry, Vector2Int[] cells, string sourceId = null)
        {
            awards.Add(new ScoreContribution(Rules.Coins.CoinsScoringRule.RuleKey, 1, geometry, cells, sourceId));
            _onCoinAddedEvent.RaiseOnCoinAddedEvent();
        }
    }
}
