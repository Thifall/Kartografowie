using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Cards;
using Kartografowie.General;
using Kartografowie.Shapes;
using Kartografowie.Terrains;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Shapes
{
    public class ShapePreview : MonoBehaviour
    {
        public TerrainSelectedEventSO TerrainSelectedEvent;
        public ShapeSelectedEventSO ShapeSelectedEvent;
        public ForceSingleSquareEventSO ForceSingleSquareEvent;
        public ShapeDrawnEventSO ShapeDrawnEvent;
        public CardDrawEventSO CardDrawEvent;
        [SerializeField] private ShapeView viewPrefab;
        private ShapeView view;
        private ShapeSelector _shapeSelector;

        private GridManager _gridManager;
        private ShapeValidator _shapeValidator;
        private readonly ShapeMove move = new();
        private bool _shapeUsed = true;
        public bool ForcedSquare { get; private set; }
        public bool RequiresRuins => _requiresRuins;
        public bool Ready => _shapeValidator != null;
        public CellType SelectedTerrain => move.Terrain;
        public float CellSize => _gridManager.GetSquareSize();
        public ShapeOption SelectedShape => _shapeSelector.GetSelectedShape();
        public ShapeOption ForcedOption => _shapeSelector.GetSelectedShape();
        private bool _requiresRuins = false;

        private IEnumerator Start()
        {
            _shapeSelector = FindAnyObjectByType<ShapeSelector>();

            while (_gridManager == null)
            {
                _gridManager = FindAnyObjectByType<GridManager>();
                yield return null;
            }

            _shapeValidator = new ShapeValidator(_gridManager, ShapeDrawnEvent);
        }

        internal System.Func<bool> PlacementAllowed { get; set; }
        private bool Locked => PlacementAllowed != null && !PlacementAllowed();

        public Vector3? SelectedPosition => pending;
        private Vector3? pending;
        public bool CanConfirm => !_shapeUsed && pending.HasValue && !Locked && CanPlaceShape();

        public void ConfirmPending()
        {
            if (CanConfirm) ConfirmAt(pending.Value);
        }

        public void CancelSelection() => pending = null;

        public void Hover(Vector3? cursor)
        {
            if (_shapeUsed || Locked) return;
            var target = pending ?? cursor;
            UpdateGhostShape(target ?? _gridManager.GetGridOriginTraverse());
            move.Point(move.Pose.Position, target.HasValue);
            if (view) view.gameObject.SetActive(target.HasValue);
        }

        private void OnEnable()
        {
            TerrainSelectedEvent.OnTerrainSelected += UpdateTerrainSelected;
            ShapeSelectedEvent.OnShapeSelected += UpdateShapeSelected;
            CardDrawEvent.OnCardDrawn += OnCardDrawn;
        }

        private void OnDisable()
        {
            TerrainSelectedEvent.OnTerrainSelected -= UpdateTerrainSelected;
            ShapeSelectedEvent.OnShapeSelected -= UpdateShapeSelected;
            CardDrawEvent.OnCardDrawn -= OnCardDrawn;
        }

        private void UpdateTerrainSelected(CellType terrainSelected)
        {
            move.Terrain = terrainSelected;
        }

        private void UpdateShapeSelected(ShapeOption option)
        {
            if (ForcedSquare) return;
            move.Select(option);
            if (view) view.gameObject.SetActive(false);
        }

        internal void RestoreTurn(SessionData data, DiscoveryCard card)
        {
            pending = null;
            _requiresRuins = data.requiresRuins;
            ForcedSquare = data.forcedSquare;
            _shapeUsed = data.phase != nameof(TurnPhase.Placement);
            _shapeSelector.ResetShape();
            move.Select(null);
            if (_shapeUsed) return;
            if (ForcedSquare) ForceSingleSquareEvent.RaiseEvent();
            else ShapeSelectedEvent.RaiseEvent(card.Options[0]);
            TerrainSelectedEvent.RaiseEvent(ForcedSquare ? CellType.Forest : card.availableTerrains[0]);
        }

        private void OnCardDrawn(DiscoveryCard newCard)
        {
            move.Select(null);
            pending = null;
            ForcedSquare = false;
            if (newCard.IsRuins)
            {
                _requiresRuins = true;
                return;
            }


            if (newCard is AmbushCard)
            {
                Debug.Log("Ambush!");
                _shapeValidator.HandleAmbushShape(newCard as AmbushCard);
                _shapeUsed = true;
                return;
            }

            if (!_shapeValidator.CanFitShape(newCard.Options, _requiresRuins))
            {
                _requiresRuins = false;
                if (!_gridManager.GetAvailableEmptySquares().Any())
                {
                    _shapeUsed = true;
                    ShapeDrawnEvent.RaiseOnShapeDrawnEvent(null);
                    return;
                }
                ForcedSquare = true;
                ForceSingleSquareEvent.RaiseEvent();
            }

            _shapeUsed = false;
        }

        public void RotateShape() => RotateShape(false);

        public void RotateShape(bool clockwise)
        {
            if (Locked || _shapeUsed) return;
            move.Rotate(clockwise);
            RenderPose();
        }

        public void FlipShape()
        {
            if (Locked || _shapeUsed) return;
            move.Flip();
            RenderPose();
        }

        private void RenderPose()
        {
            if (view && move.Option != null)
                view.Show(move.Option.Definition, move.Pose, CellSize, CanPlaceShape());
        }

        public void SelectPosition(Vector3 position)
        {
            if (Locked || _shapeUsed || !_gridManager.IsWithinGridBounds(position)) return;
            pending = position;
            UpdateGhostShape(position);
        }

        public void ConfirmAt(Vector3 position)
        {
            if (Locked || _shapeUsed) return;
            UpdateGhostShape(position);
            StartCoroutine(ConfirmDrawing());
        }

        private void UpdateGhostShape(Vector3 position)
        {
            if (SelectedShape == null) return;
            if (move.Option != SelectedShape) move.Select(SelectedShape);
            move.Point(_gridManager.WorldToGrid(position), true);
            if (!view) view = Instantiate(viewPrefab, transform.parent);
            view.transform.position = position;
            if (!view.gameObject.activeSelf) view.gameObject.SetActive(true);
            RenderPose();
        }

        public bool TryFootprint(System.Collections.Generic.List<Vector2Int> cells, out bool bonus)
        {
            cells.Clear();
            bonus = false;
            if (!LegalPreview) return false;
            for (int i = 0; i < move.Option.Definition.Cells.Count; i++) cells.Add(move.Cell(i));
            bonus = move.Option.GrantsCoin;
            return true;
        }

        public bool LegalPreview => !_shapeUsed && !Locked && move.Visible && CanPlaceShape();

        private bool CanPlaceShape() => ShapeLegality.CanPlace(_gridManager, move, _requiresRuins);

        private IEnumerator ConfirmDrawing()
        {
            if (_shapeUsed || !CanPlaceShape()) yield break;
            var shape = move.Option.Definition;
            var cells = ShapeGeometry.Place(shape.Cells, shape.Pivot, move.Pose);
            var terrain = move.Terrain;
            var placed = move.Option;
            if (view) view.gameObject.SetActive(false);
            _shapeUsed = true;
            _requiresRuins = false;
            pending = null;
            foreach (var cell in cells)
            {
                _gridManager.PaintSquareAtGridPos(cell, terrain);
                yield return new WaitForSeconds(.25f);
            }
            ForcedSquare = false;
            _shapeSelector.ResetShape();
            move.Select(null);
            ShapeDrawnEvent.RaiseOnShapeDrawnEvent(placed);
        }

        public bool WasShapePlaced()
        {
            return _shapeUsed;
        }
    }
}
