using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Cards;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Kartografowie.Assets.Scripts.Shapes
{
    public class ShapeValidator
    {
        private readonly GridManager _gridManager;
        private readonly ShapeDrawnEventSO _shapeDrawnEvent;

        public ShapeValidator(GridManager gridManager, ShapeDrawnEventSO shapeDrawnEvent)
        {
            _gridManager = gridManager;
            _shapeDrawnEvent = shapeDrawnEvent;
        }

        public bool IsOverInvalidCells(GameObject shapePreview, bool requiresRuins)
        {
            Transform[] ghostCells = shapePreview.GetComponentsInChildren<Transform>().Where(t => t != shapePreview.transform).ToArray();
            foreach (Transform cell in ghostCells)
            {
                if (!_gridManager.IsWithinGridBounds(cell.position) || _gridManager.IsSquareRestricted(cell.position))
                {
                    return true;
                }
            }
            //we're in bounds, and not over restricted squares
            //now we check if ruins are required, we check for at elast one cell hovering ruins square
            if (requiresRuins)
            {
                foreach (Transform cell in ghostCells)
                {
                    if (_gridManager.HasRuinsAtPosition(cell.position))
                    {
                        //we found ruins square, so we return false as we are over good squares
                        return false;
                    }
                }
                //if none ruins found, we are over invalid squares
                return true;
            }
            //all checks passed, squares are OK
            return false;
        }

        public bool CanFitShape(GameObject[] availableShapes, bool requiresRuinsSquare = false, bool shouldRotate = true)
        {
            var anchors = _gridManager.GetAvailableEmptySquares(requiresRuinsSquare).ToArray();
            if (anchors.Length == 0) return false;
            foreach (var shape in availableShapes)
            foreach (var offsets in Orientations(shape, shouldRotate))
            foreach (var anchor in anchors)
                if (TryFit(offsets, anchor.GridPosition, out _)) return true;
            return false;
        }

        // Every ring starts at the same relative corner. A thin ring has only one line.
        public static IEnumerable<Vector2Int> RingOrder(int left, int right, int bottom, int top,
            AmbushStartingCorner corner, bool clockwise)
        {
            var directions = GetDirections(corner, clockwise);
            while (left <= right && bottom <= top)
            {
                var point = GetStartingCorner(corner, left, right, bottom, top);
                if (left == right || bottom == top)
                {
                    var end = new Vector2Int(left + right, bottom + top) - point;
                    var step = new Vector2Int(System.Math.Sign(end.x - point.x), System.Math.Sign(end.y - point.y));
                    yield return point;
                    while (point != end)
                    {
                        point += step;
                        yield return point;
                    }
                    yield break;
                }
                foreach (var direction in directions)
                {
                    int length = direction.x == 0 ? top - bottom : right - left;
                    for (int i = 0; i < length; i++)
                    {
                        yield return point;
                        point += direction;
                    }
                }
                left++;
                right--;
                bottom++;
                top--;
            }
        }

        public void HandleAmbushShape(AmbushCard card)
        {
            var bounds = _gridManager.GetGridBounds();
            var offsets = Orientations(card.availableShapes[0], false).First();
            foreach (var point in RingOrder(bounds.minX, bounds.maxX, bounds.minY, bounds.maxY,
                         card.startingCorner, card.clockwiseCheck))
            {
                if (!TryFit(offsets, point, out var cells)) continue;
                _gridManager.StartCoroutine(PaintSquares(card, cells));
                return;
            }
            _shapeDrawnEvent.RaiseOnShapeDrawnEvent(null);
        }

        private IEnumerator PaintSquares(AmbushCard card, Vector2Int[] cells)
        {
            foreach (var point in cells)
            {
                _gridManager.PaintSquareAtGridPos(point, card.availableTerrains[0]);
                yield return new WaitForSeconds(.5f);
            }
            _shapeDrawnEvent.RaiseOnShapeDrawnEvent(null);
        }

        public static Vector2Int GetStartingCorner(AmbushStartingCorner startingCorner, int minX, int maxX, int minY, int maxY)
        {
            return startingCorner switch
            {
                AmbushStartingCorner.BOTTOM_LEFT => new Vector2Int(minX, minY),
                AmbushStartingCorner.BOTTOM_RIGHT => new Vector2Int(maxX, minY),
                AmbushStartingCorner.TOP_LEFT => new Vector2Int(minX, maxY),
                AmbushStartingCorner.TOP_RIGHT => new Vector2Int(maxX, maxY),
                _ => new Vector2Int(0, 0)
            };
        }

        private static Vector2Int[] GetDirections(AmbushStartingCorner startingCorner, bool clockwiseCheck)
        {
            return (startingCorner, clockwiseCheck) switch
            {
                //clockwise options
                (AmbushStartingCorner.BOTTOM_LEFT, true) =>
                    new Vector2Int[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left },
                (AmbushStartingCorner.BOTTOM_RIGHT, true) =>
                    new Vector2Int[] { Vector2Int.left, Vector2Int.up, Vector2Int.right, Vector2Int.down },
                (AmbushStartingCorner.TOP_LEFT, true) =>
                    new Vector2Int[] { Vector2Int.right, Vector2Int.down, Vector2Int.left, Vector2Int.up },
                (AmbushStartingCorner.TOP_RIGHT, true) =>
                    new Vector2Int[] { Vector2Int.down, Vector2Int.left, Vector2Int.up, Vector2Int.right },
                //counterclockwise options
                (AmbushStartingCorner.BOTTOM_LEFT, false) =>
                    new Vector2Int[] { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down },
                (AmbushStartingCorner.BOTTOM_RIGHT, false) =>
                    new Vector2Int[] { Vector2Int.up, Vector2Int.left, Vector2Int.down, Vector2Int.right },
                (AmbushStartingCorner.TOP_LEFT, false) =>
                    new Vector2Int[] { Vector2Int.down, Vector2Int.right, Vector2Int.up, Vector2Int.left },
                (AmbushStartingCorner.TOP_RIGHT, false) =>
                    new Vector2Int[] { Vector2Int.left, Vector2Int.down, Vector2Int.right, Vector2Int.up },
                //should not occur, but never know :)
                _ => new Vector2Int[] { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down }
            };
        }

        private IEnumerable<Vector2Int[]> Orientations(GameObject shape, bool free)
        {
            var offsets = shape.GetComponentsInChildren<Transform>()
                .Where(t => t != shape.transform)
                .Select(t => Vector2Int.RoundToInt((Vector2)t.localPosition / _gridManager.GetSquareSize()))
                .Distinct().ToArray();
            yield return offsets;
            if (!free) yield break;
            for (int i = 1; i < 8; i++)
            {
                offsets = offsets.Select(p => i == 4 ? new Vector2Int(-p.x, p.y)
                    : new Vector2Int(-p.y, p.x)).ToArray();
                yield return offsets;
            }
        }

        private bool TryFit(Vector2Int[] offsets, Vector2Int anchor, out Vector2Int[] cells)
        {
            cells = null;
            if (_gridManager.IsSquareRestricted(anchor)) return false;
            foreach (var pivot in offsets)
            {
                var origin = anchor - pivot;
                bool fits = true;
                foreach (var offset in offsets)
                {
                    if (!_gridManager.IsSquareRestricted(origin + offset)) continue;
                    fits = false;
                    break;
                }
                if (!fits) continue;
                cells = new Vector2Int[offsets.Length];
                for (int i = 0; i < offsets.Length; i++) cells[i] = origin + offsets[i];
                return true;
            }
            return false;
        }
    }
}
