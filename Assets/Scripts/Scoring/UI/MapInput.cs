using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class MapInput
    {
        private readonly MapViewport _viewport;
        private readonly Canvas _canvas;
        private readonly ShapePreview _preview;
        private readonly DeckManager _deck;
        private readonly System.Func<bool> _blocked;
        private readonly List<RaycastResult> _hits = new();

        public MapInput(MapViewport viewport, ShapePreview preview, DeckManager deck, Canvas canvas, System.Func<bool> blocked)
        {
            _viewport = viewport;
            _canvas = canvas.rootCanvas;
            _preview = preview;
            _deck = deck;
            _blocked = blocked;
        }

        public bool TrySelect(Vector2 point)
        {
            if (_blocked() || !_deck.Allows(GameCommand.Place) || !_viewport.TryCell(point, out var cell))
                return false;
            var events = EventSystem.current;
            if (events)
            {
                events.RaycastAll(new PointerEventData(events) { position = point }, _hits);
                foreach (var hit in _hits)
                    if (hit.module is GraphicRaycaster) return false;
            }
            // GraphicRaycaster skips newly enabled graphics until their first render.
            var camera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
            var graphics = GraphicRegistry.GetRaycastableGraphicsForCanvas(_canvas);
            for (int i = 0; i < graphics.Count; i++)
            {
                var graphic = graphics[i];
                if (!graphic || !graphic.isActiveAndEnabled || !graphic.raycastTarget) continue;
                if (events && graphic.depth != -1) continue;
                if (RectTransformUtility.RectangleContainsScreenPoint(graphic.rectTransform, point, camera) &&
                    graphic.Raycast(point, camera)) return false;
            }
            _preview.SelectPosition(cell);
            return true;
        }

        public void Tick()
        {
            if (!_deck.Allows(GameCommand.Place) || _blocked()) return;
            Vector2 point = Input.mousePosition;
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) _preview.CancelSelection();
            else if (Input.GetMouseButtonDown(0)) TrySelect(point);
            _preview.Hover(_viewport.TryCell(point, out var position) ? position : (Vector3?)null);
            if (Input.GetKeyDown(KeyCode.R)) _preview.RotateShape(Input.GetKey(KeyCode.LeftAlt));
            if (Input.GetKeyDown(KeyCode.F)) _preview.FlipShape();
        }
    }
}
