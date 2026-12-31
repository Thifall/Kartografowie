using Kartografowie.Assets.Scripts.Grid.Placement;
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
        private GameObject _currentGhostShape;
        private ShapeSelector _shapeSelector;

        private GridManager _gridManager;
        private ShapeValidator _shapeValidator;
        private readonly ShapeMove move = new();
        private DiscoveryCard card;
        private ShapeOption SelectedOption => ForcedSquare ? fallback : card.Options[System.Array.IndexOf(card.availableShapes, SelectedShape)];
        private ShapeOption fallback;
        private bool _shapeUsed = true;
        public bool ForcedSquare { get; private set; }
        public bool RequiresRuins => _requiresRuins;
        public bool Ready => _shapeValidator != null;
        public CellType SelectedTerrain => move.Terrain;
        public float CellSize => _gridManager.GetSquareSize();
        public GameObject SelectedShape => _shapeSelector.GetSelectedShape();
        public GameObject ForcedPrefab => _shapeSelector.GetSelectedShape();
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
            fallback = new ShapeOption(_shapeSelector.SingleDefinition);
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
            if (_currentGhostShape) _currentGhostShape.SetActive(target.HasValue);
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

        private void UpdateShapeSelected(GameObject prefab)
        {
            move.Select(null);
            if (!_shapeUsed && _currentGhostShape != null)
            {
                Destroy(_currentGhostShape);
                _currentGhostShape = null;
            }
        }

        private void OnCardDrawn(DiscoveryCard newCard)
        {
            card = newCard;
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
            if (!_currentGhostShape || move.Option == null) return;
            var definition = move.Option.Definition;
            for (int i = 0; i < definition.Cells.Count; i++)
                _currentGhostShape.transform.GetChild(i).localPosition =
                    (Vector2)(move.Cell(i) - move.Pose.Position) * CellSize;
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
            if (_currentGhostShape == null)
            {

                if (_shapeSelector == null) return;

                GameObject selectedShape = _shapeSelector.GetSelectedShape();
                if (selectedShape == null) return;

                _currentGhostShape = Instantiate(selectedShape, transform.parent, true);
            }

            if (move.Option == null) move.Select(SelectedOption);
            move.Point(_gridManager.WorldToGrid(position), true);
            RenderPose();
            _currentGhostShape.transform.position = position;
            if (!CanPlaceShape())
            {
                SetGhostColor(Color.red);
            }
            else
            {
                SetGhostColor(Color.white);
                SetGhostTransparency(0.5f);
            }
        }

        private readonly System.Collections.Generic.List<Transform> footprint = new();

        public bool TryFootprint(System.Collections.Generic.List<Vector2Int> cells, out bool bonus)
        {
            cells.Clear();
            bonus = false;
            if (Locked || _shapeUsed || !_currentGhostShape || !_currentGhostShape.activeSelf) return false;
            _currentGhostShape.GetComponentsInChildren(false, footprint);
            foreach (var part in footprint)
                if (part != _currentGhostShape.transform)
                    cells.Add(_gridManager.WorldToGrid(part.position));
            bonus = !ForcedSquare && _currentGhostShape.TryGetComponent<Shape>(out var shape) && shape.IsBonusShape;
            return cells.Count > 0;
        }

        public bool LegalPreview => !_shapeUsed && !Locked && _currentGhostShape &&
            _currentGhostShape.activeSelf && CanPlaceShape();

        private bool CanPlaceShape() => ShapeLegality.CanPlace(_gridManager, move, _requiresRuins);

        private IEnumerator ConfirmDrawing()
        {
            if (_shapeUsed || !CanPlaceShape()) yield break;
            var shape = move.Option.Definition;
            var cells = ShapeGeometry.Place(shape.Cells, shape.Pivot, move.Pose);
            var terrain = move.Terrain;
            var placed = ForcedSquare ? null : _currentGhostShape.GetComponent<Shape>();
            if (_currentGhostShape) _currentGhostShape.SetActive(false);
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
            Destroy(_currentGhostShape);
            _currentGhostShape = null;
            ShapeDrawnEvent.RaiseOnShapeDrawnEvent(placed);
        }

        private void SetGhostTransparency(float alpha)
        {
            foreach (SpriteRenderer sr in _currentGhostShape.GetComponentsInChildren<SpriteRenderer>())
            {
                Color c = sr.color;
                c.a = alpha;
                sr.color = c;
            }
        }

        private void SetGhostColor(Color color)
        {
            foreach (SpriteRenderer sr in _currentGhostShape.GetComponentsInChildren<SpriteRenderer>())
            {
                sr.color = color;
            }
        }

        public bool WasShapePlaced()
        {
            return _shapeUsed;
        }
    }
}
