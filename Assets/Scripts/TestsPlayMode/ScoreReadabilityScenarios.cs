using System.Collections;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.General;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator CalculationsStayOutsideTheBoard()
        {
            foreach (bool assisted in new[] { false, true })
            {
                yield return Scenario(false, true, assisted);
                var grid = Find<GridManager>();
                // Field Pond: 7 water and 8 field awards exceed the default label limit.
                for (int y = 0; y < 3; y++)
                for (int x = 0; x < 5; x++)
                    grid.GetSquareByPosition(new Vector2Int(x, y)).CellState.SetCellType(
                        (x + y) % 2 == 1 ? CellType.Water : CellType.Field);
                var scores = Find<ScoreManager>();
                scores.ShapeDrawnEvent.RaiseOnShapeDrawnEvent(null);
                var pond = Object.FindObjectsByType<EdictCard>().Single(c => c.Slot == Edicts.Edict_B);
                var click = new PointerEventData(EventSystem.current);
                pond.OnPointerEnter(click);
                yield return new WaitForSecondsRealtime(.35f);
                Assert.IsNull(GameObject.Find("ScoreCalculation"));
                var graphic = GameObject.Find("BoardScore").GetComponent<ScoreOutline>();
                Assert.AreEqual(60, graphic.SegmentCount);
                Assert.AreEqual(assisted ? 15 : 0, graphic.GetComponentsInChildren<TMP_Text>().Length);
                pond.OnPointerClick(click);
                yield return new WaitForSecondsRealtime(.2f);
                Canvas.ForceUpdateCanvases();
                var terms = pond.transform.Find("ScoreCalculation").GetComponent<TMP_Text>();
                Assert.That(terms.text, Does.Contain("Woda"));
                Assert.That(pond.transform.Find("ScoreTotal").GetComponent<TMP_Text>().text, Does.Contain("15 pkt"));
                Assert.AreEqual(15, graphic.GetComponentsInChildren<TMP_Text>().Length);
                CheckLayout();
                var mesh = graphic.canvasRenderer.GetMesh();
                var colors = mesh.colors32.Distinct().ToArray();
                Assert.IsTrue(colors.Contains(new Color32(56, 37, 27, 255)));
                Assert.IsTrue(colors.Contains(new Color32(255, 240, 204, 255)));
                foreach (var label in graphic.GetComponentsInChildren<TMP_Text>())
                {
                    Assert.AreEqual("+1", label.text);
                    Assert.IsFalse(label.raycastTarget);
                    Assert.IsFalse(label.transform.parent.GetComponent<Image>().raycastTarget);
                }
                var help = pond.transform.Find("Help").GetComponent<Button>();
                help.onClick.Invoke();
                Assert.IsFalse(terms.gameObject.activeSelf);
                help.onClick.Invoke();
                Assert.IsTrue(terms.gameObject.activeSelf);
                GameObject.Find("InspectMonsters").GetComponent<Button>().onClick.Invoke();
                Assert.IsFalse(terms.gameObject.activeSelf);
                CheckLayout();
                var panel = GameObject.Find("HeaderScore");
                Assert.IsNotNull(panel);
                Assert.AreEqual("ExplorationTitle", panel.transform.parent.name);
                var coins = GameObject.Find("InspectCoins").GetComponent<Button>();
                coins.onClick.Invoke();
                CheckLayout();
                coins.onClick.Invoke();
                Assert.IsFalse(panel.activeSelf);
                Assert.IsTrue(pond.transform.Find("Rule/Description").gameObject.activeSelf);
                Assert.IsEmpty(scores.Context.Scores);
            }
        }
    }
}
