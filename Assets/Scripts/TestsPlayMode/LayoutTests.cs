using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Cards;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        private static readonly Vector2Int[] Resolutions =
        {
            new(1024, 768), new(1280, 720), new(1280, 960), new(1366, 768),
            new(1920, 1080), new(1920, 1200), new(2560, 1440), new(2560, 1080)
        };

        [UnityTest]
        public IEnumerator DeskFitsBeforeAndAfterDrawing()
        {
            yield return Scenario(false, true);
            CheckLayout();
            Find<DeckManager>().DrawCard();
            yield return null;
            yield return null;
            CheckLayout();
        }

        // Recreate CanvasScaler's logarithmic MatchWidthOrHeight sizing without changing the host display.
        private static void CheckLayout(string modal = null)
        {
            var root = (RectTransform)GameObject.Find("GameplayDesk").transform;
            var scaler = root.GetComponentInParent<CanvasScaler>();
            Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, scaler.uiScaleMode);
            var view = modal == null ? root : root.Find(modal);
            Assert.IsTrue(view.gameObject.activeInHierarchy);
            var size = root.sizeDelta;
            var failures = new HashSet<string>();
            try
            {
                foreach (var resolution in Resolutions)
                {
                    var reference = scaler.referenceResolution;
                    var scale = Mathf.Pow(resolution.x / reference.x, 1 - scaler.matchWidthOrHeight)
                              * Mathf.Pow(resolution.y / reference.y, scaler.matchWidthOrHeight);
                    root.sizeDelta = (Vector2)resolution / scale - ((RectTransform)root.parent).rect.size;
                    Canvas.ForceUpdateCanvases();
                    var boardRect = BoundsInDesk(root, (RectTransform)GameObject.Find("MapPreview").transform);
                    foreach (var label in view.GetComponentsInChildren<TMP_Text>())
                    {
                        if (string.IsNullOrEmpty(label.text)) continue;
                        if (label.name is "ScoreCalculation" or "ScoreTotal" or "Sources")
                            if (BoundsInDesk(root, label.rectTransform).Overlaps(boardRect))
                                failures.Add($"{resolution} calculation overlaps map: {label.name}");
                        label.ForceMeshUpdate();
                        if (label.isTextOverflowing || label.isTextTruncated)
                            failures.Add($"{resolution} overflow in {label.name}: {label.text}");
                    }
                    var buttons = view.GetComponentsInChildren<Button>();
                    var rects = buttons.Select(b => BoundsInDesk(root, (RectTransform)b.transform)).ToArray();
                    for (int i = 0; i < buttons.Length; i++)
                    {
                        var r = rects[i];
                        if (!root.rect.Contains(r.min) || !root.rect.Contains(r.max))
                            failures.Add($"{resolution} outside desk: {buttons[i].name}");
                        for (int j = 0; j < i; j++)
                            if (r.Overlaps(rects[j]))
                                failures.Add($"{resolution} overlap: {buttons[i].name} and {buttons[j].name}");
                    }
                }
            }
            finally
            {
                root.sizeDelta = size;
                Canvas.ForceUpdateCanvases();
            }
            Assert.IsEmpty(failures, string.Join("\n", failures));
        }

        private static Rect BoundsInDesk(RectTransform desk, RectTransform item)
        {
            var corners = new Vector3[4];
            item.GetWorldCorners(corners);
            Vector2 min = desk.InverseTransformPoint(corners[0]);
            Vector2 max = desk.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(min.x + .01f, min.y + .01f, max.x - .01f, max.y - .01f);
        }
    }
}
