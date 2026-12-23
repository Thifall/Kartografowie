using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.Cards.UI;
using Kartografowie.General;
using Kartografowie.Shapes;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    // Mockup for the solo scene. The original card views still own their event bindings.
    public sealed class CartographerDesk : MonoBehaviour
    {
        const string Ink = "37271C", Cream = "FFF0D0", Paper = "F3DCB3", Gold = "DAB36B",
            Pine = "264933", Wood = "40291F", Red = "823C32";

        [SerializeField] DeskStyle style;
        [SerializeField] ExplorationView exploration;
        [SerializeField] TurnActionsView actions;
        DeckManager deck;
        ScoreManager scores;
        ShapePreview preview;
        GridManager grid;
        Camera cam;
        Material typeMaterial;

        void OnDestroy()
        {
            if (typeMaterial) Destroy(typeMaterial);
        }
        [SerializeField] RectTransform root, mapArea, content;
        [SerializeField] GameObject mapPreview, endPanel;
        [SerializeField] TextMeshProUGUI time, coins, rank, rating;
        [SerializeField] Image fill;
        [SerializeField] Button menu;
        [SerializeField] Animator coin;
        [SerializeField] Image[] frames, papers, tags;
        [SerializeField] TextMeshProUGUI[] titles, descriptions, markers, totals;
        [SerializeField] GameObject summary;
        [SerializeField] Button review, advance;
        [SerializeField] TextMeshProUGUI summaryTitle, summaryTotal, nextText;
        [SerializeField] TextMeshProUGUI[] rowNames, rowValues;
        bool ready;
        SeasonProgress Progress => deck.seasonManager.Progress;
        int season = -1, lastCoins = -1;
        Vector2 size;
        bool reviewing;
        readonly List<SpriteRenderer> ruins = new();

        internal static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        // Coordinates are fractions of the parent measured from the top left.
        internal static void Place(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = new Vector2(x, 1-y-h);
            r.anchorMax = new Vector2(x+w, 1-y);
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        internal static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, string color = null)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.gameObject.layer = parent.gameObject.layer;
            Place(r,x,y,w,h);
            if (color != null)
            {
                var image = r.gameObject.AddComponent<Image>();
                image.color = Tint(color);
                image.raycastTarget = false;
            }
            return r;
        }

        TextMeshProUGUI Label(Transform parent, string value, float x, float y, float w, float h,
            float max = 30, string color = Ink, bool alignLeft = false)
        {
            var t = Box(parent,"Label",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
            t.font = actions.Font;
            t.fontSharedMaterial = typeMaterial;
            t.color = Tint(color);
            t.alignment = alignLeft ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
            t.enableAutoSizing = true;
            t.fontSizeMin = 9;
            t.fontSizeMax = max;
            t.raycastTarget = false;
            t.text = value;
            return t;
        }

        Button Control(Transform parent, string title, float x,float y,float w,float h,
            UnityEngine.Events.UnityAction click, string color = Pine)
        {
            var r = Box(parent,title,x,y,w,h,color);
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = r.GetComponent<Image>();
            b.image.raycastTarget = true;
            if (click != null) b.onClick.AddListener(click);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            Label(r,title,.03f,.06f,.94f,.88f,32,Cream).fontStyle = FontStyles.Bold;
            return b;
        }

        IEnumerator Start()
        {
            deck = FindAnyObjectByType<DeckManager>();
            preview = FindAnyObjectByType<ShapePreview>();
            scores = FindAnyObjectByType<ScoreManager>();
            cam = Camera.main;
            preview.ManualConfirmation = true;
            while (scores.Context == null || !preview.Ready) yield return null;
            grid = FindAnyObjectByType<GridManager>();
            mapPreview.SetActive(false);
            menu.onClick.AddListener(ExitSession);
            actions.Bind(preview, Act);
            review.onClick.AddListener(()=>{ reviewing=true; summary.SetActive(false); });
            advance.onClick.AddListener(()=>{ reviewing=false; summary.SetActive(false); });
            ready = true;
            typeMaterial = new Material(actions.Font.material);
            typeMaterial.SetColor("_FaceColor",Color.white);

            foreach (var cell in grid.GetAvailableEmptySquares())
            {
                var sr = cell.GetComponent<SpriteRenderer>();
                sr.color = Tint("F4DEB8");
                if (cell.HasRuins) ruins.Add(sr);
            }
            RefreshSeason();
            ShowCard();
            if (deck.Tutorial != null) CreateTutorialOverlay();
        }

        void FitMap()
        {
            size = root.rect.size;
            var center = grid.GetSquareByPosition(new Vector2Int(5,5)).transform.position;
            var rect = mapArea.rect;
            var point = root.InverseTransformPoint(mapArea.TransformPoint(rect.center));
            float units = 11 * grid.GetSquareSize() / Mathf.Min(rect.width,rect.height);
            cam.orthographicSize = size.y * units * .5f;
            cam.transform.position = new Vector3(center.x-point.x*units, center.y-point.y*units, cam.transform.position.z);
        }

        int Total(int i) => scores.Context.Scores.Where(p=>(int)p.Key.Item1==i).Sum(p=>p.Value);

        void RefreshSeason()
        {
            season = (int)Progress.Current;
            for (int i=0;i<4;i++)
            {
                var slot = (Edicts)i;
                var rule = scores.Context.Cards[slot];
                bool active = scores.Context.ActiveEdicts(Progress.Current).Contains(slot);
                frames[i].color=active ? style.normal : style.inactiveFrame;
                papers[i].color=Tint(active?Cream:"E5CBA4");
                tags[i].color=Tint(active?Pine:"926D4A");
                titles[i].text=rule.GetName();
                descriptions[i].text=System.Text.RegularExpressions.Regex.Replace(rule.GetDescription(), @"\s+", " ");
                markers[i].gameObject.SetActive(active);
                var scored = scores.Context.Scores.ContainsKey(((Seasons)i,Edicts.Coins));
                totals[i].text=GameText.Season(i)+"     "+(scored?Total(i).ToString():"–");
            }
            totals[4].text=GameText.Format("game.total", scores.Context.TotalScore);
            fill.color = style.SeasonColor(season);
        }

        void ShowCard()
        {
            exploration.Refresh(deck, preview, true);
            endPanel.SetActive(Progress.Finished);
            if (!Progress.Finished) return;
            rank.text = scores.Result.Title;
            rating.text = GameText.Format("game.rating", scores.Result.Rating);
        }

        TutorialOverlay tutorial;
        bool leaving;
        int lastDrawFrame = -1;

        void CreateTutorialOverlay()
        {
            var panel = Box(root, "TutorialOverlay", .26f, .32f, .48f, .35f, Wood);
            var title = Label(panel, "", .05f, .06f, .9f, .2f, 38, Gold);
            var body = Label(panel, "", .06f, .28f, .88f, .38f, 27, Cream);
            var next = Control(panel, GameText.Get("actions.continue"), .24f, .72f, .52f, .21f, null);
            next.name = "ContinueButton";
            tutorial = new TutorialOverlay(deck, panel.gameObject, title, body, next, actions.Primary, ExitSession);
        }

        void ExitSession()
        {
            if (leaving) return;
            leaving = true;
            SceneManager.LoadScene("MainMenu");
        }

        void Update()
        {
            if (!ready || leaving) return;
            if (Input.GetKeyDown(KeyCode.Space)) PrimaryShortcut();
        }

        public void PrimaryShortcut()
        {
            if (ready && !leaving) Act();
        }

        void Act()
        {
            if (leaving) return;
            if (deck.Tutorial != null)
            {
                if (!deck.Allows(GameCommand.Draw)) return;
                deck.DrawCard();
                ShowCard();
                tutorial.Refresh();
                return;
            }
            if (reviewing) { reviewing=false; summary.SetActive(true); return; }
            if (summary.activeSelf) return;
            if (!actions.Primary.interactable) return;
            if (Progress.Finished) { leaving = true; SessionConfig.Launch(); return; }
            if (exploration.Selecting) { preview.ConfirmPending(); return; }
            if (exploration.Ambush) { exploration.DismissAmbush(); ShowCard(); return; }
            if (Progress.AtLimit)
            {
                int ended = season;
                if (!deck.EndSeason()) return;
                RefreshSeason();
                if (!Progress.Finished) SeasonSummary(ended);
                ShowCard();
                return;
            }
            if (!deck.Allows(GameCommand.Draw) || lastDrawFrame == Time.frameCount) return;
            lastDrawFrame = Time.frameCount;
            deck.DrawCard();
            ShowCard();
        }

        void SeasonSummary(int ended)
        {
            summary.SetActive(true);
            summaryTitle.text=GameText.Format("game.summary", GameText.Season(ended));
            var s = (Seasons)ended;
            int row = 0;
            foreach (var key in scores.Context.ActiveEdicts(s).Concat(new[]{Edicts.Coins,Edicts.Monsters}))
            {
                string name = key==Edicts.Coins?GameText.Get("scoring.coins"):key==Edicts.Monsters?GameText.Get("scoring.monsters"):scores.Context.Cards[key].GetName();
                rowNames[row].text=name;
                rowValues[row++].text=GameText.Format("game.points", scores.Context.GetScore(s,key));
            }
            summaryTotal.text=GameText.Format("game.sum", Total(ended));
            nextText.text=GameText.Format("actions.start_season", GameText.Season(season, true));
        }

        void LateUpdate()
        {
            if (!ready) return;
            if (size!=root.rect.size) FitMap();
            if (season!=(int)Progress.Current) RefreshSeason();
            exploration.Refresh(deck, preview);
            if (scores.Coins!=lastCoins)
            {
                if (lastCoins>=0) coin.SetTrigger(CardUI.SpinTrigger);
                coins.text = (lastCoins=scores.Coins).ToString();
            }
            var status = GameText.Season(season)+"    "+Progress.Elapsed+"/"+Progress.Limit;
            if (time.text!=status)
            {
                time.text=status;
                Place(fill.rectTransform,0,0,Mathf.Clamp01((float)Progress.Elapsed/Progress.Limit),1);
            }
            exploration.UpdateSelection();
            foreach (var tile in ruins)
                if (tile.GetComponent<GridCell>().CurrentCellType==CellType.Default)
                    tile.color = Tint(preview.RequiresRuins?"F6BA46":"F4DEB8");
            actions.Refresh(deck, preview, exploration, reviewing);
        }
    }
}
