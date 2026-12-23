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
        private CellType _currentCellType;
        private GridManager _gridManager;
        private ShapeValidator _shapeValidator;
        private ShapePlacementRules _placementRules;
        private bool _shapeUsed = true;
        public bool ForcedSquare { get; private set; }
        public bool RequiresRuins => _requiresRuins;
        public bool Ready => _shapeValidator != null;
        public CellType SelectedTerrain => _currentCellType;
        public float CellSize => _gridManager.GetSquareSize();
        public GameObject SelectedShape => _shapeSelector.GetSelectedShape();
        public GameObject ForcedPrefab => _shapeSelector.GetSelectedShape();
        private bool _requiresRuins = false;
        private bool _altPressed = false;

        private IEnumerator Start()
        {
            _shapeSelector = FindAnyObjectByType<ShapeSelector>();

            while (_gridManager == null)
            {
                _gridManager = FindAnyObjectByType<GridManager>();
                yield return null;
            }

            _shapeValidator = new ShapeValidator(_gridManager, ShapeDrawnEvent);
            _placementRules = new ShapePlacementRules(_gridManager);
        }

        internal System.Func<bool> PlacementAllowed { get; set; }
        private bool Locked => PlacementAllowed != null && !PlacementAllowed();

        public bool ManualConfirmation { get; set; }
        private Vector3? pending;
        public bool CanConfirm => !_shapeUsed && pending.HasValue && _currentGhostShape != null && CanPlaceShape();

        public void ConfirmPending()
        {
            if (CanConfirm) ConfirmAt(pending.Value);
        }

        private void Update()
        {
            if (_shapeUsed || Locked)
            {
                return;
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                RotateShape();
            }
            if (Input.GetKeyDown(KeyCode.F))
            {
                FlipShape();
            }
            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                _altPressed = true;
            }
            if (Input.GetKeyUp(KeyCode.LeftAlt))
            {
                _altPressed = false;
            }
            if (ManualConfirmation)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) pending = null;
                var cursor = GetSnappedPosition();
                bool overMap = _gridManager.IsWithinGridBounds(cursor);
                if (Input.GetMouseButtonDown(0) && overMap) SelectPosition(cursor);
                UpdateGhostShape(pending ?? cursor);
                if (_currentGhostShape != null) _currentGhostShape.SetActive(pending.HasValue || overMap);
                return;
            }
            if (Input.GetMouseButtonDown(0))
            {
                ConfirmAt(GetSnappedPosition());
                return;
            }
            UpdateGhostShape(GetSnappedPosition());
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
            _currentCellType = terrainSelected;
        }

        private void UpdateShapeSelected(GameObject prefab)
        {
            if (!_shapeUsed && _currentGhostShape != null)
            {
                Destroy(_currentGhostShape);
                _currentGhostShape = null;
            }
        }

        private void OnCardDrawn(DiscoveryCard newCard)
        {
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

            if (!_shapeValidator.CanFitShape(newCard.availableShapes, _requiresRuins))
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

        public void RotateShape()
        {
            if (Locked || _shapeUsed) return;
            if (_currentGhostShape == null)
            {
                return;
            }
            var transforms = _currentGhostShape.GetComponentsInChildren<Transform>()
                .Where(t => t != _currentGhostShape.transform).ToArray();
            foreach (Transform t in transforms)
            {
                t.localPosition = _altPressed ?
                    new Vector3(t.localPosition.y, -t.localPosition.x) :
                    new Vector3(-t.localPosition.y, t.localPosition.x);
            }
        }

        public void FlipShape()
        {
            if (Locked || _shapeUsed) return;
            if (_currentGhostShape == null)
            {
                return;
            }
            var transforms = _currentGhostShape.GetComponentsInChildren<Transform>()
                .Where(t => t != _currentGhostShape.transform).ToArray();
            foreach (Transform t in transforms)
            {
                t.localPosition = new Vector3(-t.localPosition.x, t.localPosition.y);
            }
        }

        public void SelectPosition(Vector3 position)
        {
            if (Locked || _shapeUsed || !ManualConfirmation || !_gridManager.IsWithinGridBounds(position)) return;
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

                _currentGhostShape = Instantiate(selectedShape);
            }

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

        private bool CanPlaceShape()
        {
            var positions = _currentGhostShape
               .GetComponentsInChildren<Transform>()
               .Where(t => t != _currentGhostShape.transform)
               .Select(t => t.position);
            return _placementRules.AllowsPlacementAtPositions(positions, _requiresRuins);
        }

        private IEnumerator ConfirmDrawing()
        {
            if (_currentGhostShape == null) yield break;
            if (_shapeUsed) yield break;

            if (!CanPlaceShape())
            {
                Debug.Log("Cannot draw shape here");
                yield break;
            }
            var positions = _currentGhostShape.GetComponentsInChildren<Transform>()
                .Where(t => t != _currentGhostShape.transform)
                .Select(t => t.position)
                .ToArray();
            _currentGhostShape.SetActive(false);
            _shapeUsed = true;
            _requiresRuins = false;
            yield return _gridManager.StartCoroutine(_gridManager.PaintShapeAtWorldPos(positions, _currentCellType));
            //invoke on shape placed event if needed
            var placed = ForcedSquare ? null : _currentGhostShape.GetComponent<Shape>();
            ForcedSquare = false;
            _shapeSelector.ResetShape();
            Destroy(_currentGhostShape);
            _currentGhostShape = null;
            ShapeDrawnEvent.RaiseOnShapeDrawnEvent(placed);
        }

        private Vector3 GetSnappedPosition()
        {
            return _gridManager.GetSquarePositionFromCursorPosition();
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
