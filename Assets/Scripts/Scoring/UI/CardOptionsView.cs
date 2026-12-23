using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using Kartografowie.Shapes;
using UnityEngine;
using UnityEngine.UI;
using static Kartografowie.Assets.Scripts.Scoring.UI.CartographerDesk;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    [System.Serializable]
    internal sealed class CardOptionsView
    {
        [SerializeField] private DeskButton optionPrefab;
        [SerializeField] private GameObject bonusCoin;
        [SerializeField] private RectTransform terrainRow, shapeRow;
        private readonly List<(DeskButton button, System.Func<bool> selected)> _buttons = new();
        static readonly string[] Terrain = { "", "terrain.forest", "terrain.field", "terrain.village", "terrain.water", "", "", "scoring.monsters" };

        public void Clear()
        {
            foreach (var item in _buttons)
            {
                item.button.gameObject.SetActive(false);
                Object.Destroy(item.button.gameObject);
            }
            _buttons.Clear();
        }

        public void UpdateSelection()
        {
            foreach (var item in _buttons) item.button.SetOption(item.selected());
        }

        private DeskButton Add(RectTransform row, string name, float x, float width,
            UnityEngine.Events.UnityAction choose, System.Func<bool> selected)
        {
            var button = Object.Instantiate(optionPrefab, row);
            button.name = name;
            Place((RectTransform)button.transform, x, 0, width, 1);
            button.Button.onClick.AddListener(choose);
            _buttons.Add((button, selected));
            return button;
        }

        public void Show(DeckManager deck, ShapePreview preview)
        {
            var terrains = deck.TerrainOptions;
            float width = Mathf.Min(.36f, .91f / terrains.Count);
            for (int i = 0; i < terrains.Count; i++)
            {
                var terrain = terrains[i];
                var button = Add(terrainRow, "Terrain " + terrain, .5f + (i - terrains.Count * .5f) * width,
                    width - .012f, () => deck.SelectTerrain(terrain), () => preview.SelectedTerrain == terrain);
                var icon = Box(button.transform, "Symbol", .18f, .06f, .64f, .57f, "FFFFFF").GetComponent<Image>();
                icon.sprite = Generals.CellTypeIcons[terrain];
                icon.preserveAspect = true;
                var label = button.Label;
                Place(label.rectTransform, .02f, .65f, .96f, .31f);
                label.fontSizeMax = Mathf.Min(21, label.fontSizeMax);
                label.text = GameText.Get(Terrain[(int)terrain]);
            }

            var shapes = deck.ShapeOptions;
            for (int i = 0; i < shapes.Count; i++)
            {
                var prefab = shapes[i];
                var button = Add(shapeRow, "Shape " + (i + 1), .5f + (i - shapes.Count * .5f) * .45f,
                    .43f, () => deck.SelectShape(prefab), () => preview.SelectedShape == prefab);
                button.Label.gameObject.SetActive(false);
                bool bonus = !preview.ForcedSquare && prefab.GetComponent<Shape>().IsBonusShape;
                ShapeIcon(button.transform, prefab.transform, bonus, preview.CellSize);
                if (!bonus) continue;
                var coin = Object.Instantiate(bonusCoin, button.transform);
                coin.name = "BonusCoin";
                Place((RectTransform)coin.transform, .74f, .62f, .22f, .33f);
                var image = coin.GetComponent<Image>();
                image.preserveAspect = true;
                image.raycastTarget = false;
                coin.AddComponent<BonusCoinSpin>();
            }
            UpdateSelection();
        }

        void ShapeIcon(Transform parent, Transform shape, bool bonus, float cellSize)
        {
            var points = shape.Cast<Transform>().Select(t=>t.localPosition/cellSize).ToArray();
            if (points.Length==0) return;
            var bounds = new Bounds(points[0],Vector3.zero);
            foreach (var point in points) bounds.Encapsulate(point);
            var space = Box(parent,"Icon",.04f,.08f,bonus?.69f:.92f,.84f);
            var area = Box(space,"Shape",0,0,1,1);
            var fit = area.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = (bounds.size.x+1.4f)/(bounds.size.y+1.4f);
            float w = 1/(bounds.size.x+1.4f), h = 1/(bounds.size.y+1.4f);
            foreach (var p in points)
                Box(area,"Cell",(p.x-bounds.min.x+.25f)*w,(bounds.max.y-p.y+.25f)*h,.9f*w,.9f*h,"FFF0D0");
        }

    }
}
