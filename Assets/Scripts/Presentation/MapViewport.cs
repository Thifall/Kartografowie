using Kartografowie.Assets.Scripts.Grid.Runtime;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    // Use the square fitted by the same AspectRatioFitter as the edit-time grid.
    public sealed class MapViewport
    {
        private readonly Camera _camera;
        private readonly GridManager _grid;
        private readonly RectTransform _square;
        private readonly Camera _canvasCamera;
        private readonly Vector3[] _corners = new Vector3[4];
        private Rect _cameraBounds;
        public Rect Bounds { get; private set; }

        public MapViewport(Camera camera, GridManager grid, RectTransform square)
        {
            _camera = camera;
            _grid = grid;
            _square = square;
            var canvas = square.GetComponentInParent<Canvas>().rootCanvas;
            _canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var group = square.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0;
            group.blocksRaycasts = false;
            group.interactable = false;
            Canvas.ForceUpdateCanvases();
            Refresh();
        }

        public void Refresh()
        {
            _square.GetWorldCorners(_corners);
            var min = RectTransformUtility.WorldToScreenPoint(_canvasCamera, _corners[0]);
            var max = RectTransformUtility.WorldToScreenPoint(_canvasCamera, _corners[2]);
            Fit(Rect.MinMaxRect(min.x, min.y, max.x, max.y));
        }

        public void Fit(Rect area)
        {
            var pixels = _camera.pixelRect;
            if (area.width <= 0 || area.height <= 0 || pixels.height <= 0) return;
            if (_cameraBounds == pixels && Bounds == area) return;
            _cameraBounds = pixels;
            Bounds = area;
            float scale = 11 * _grid.GetSquareSize() / Mathf.Min(area.width, area.height);
            var offset = (area.center - pixels.center) * scale;
            var center = _grid.GetSquareByPosition(new Vector2Int(5, 5)).transform.position;
            _camera.orthographicSize = pixels.height * scale * .5f;
            _camera.transform.position = new Vector3(center.x - offset.x, center.y - offset.y,
                _camera.transform.position.z);
        }

        public bool TryCell(Vector2 point, out Vector3 position)
        {
            position = default;
            if (!Bounds.Contains(point)) return false;
            var world = _camera.ScreenToWorldPoint(point);
            position = _grid.SnapToCell(world);
            return _grid.IsWithinGridBounds(position);
        }
    }
}
