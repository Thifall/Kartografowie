#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.Cards;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator CaptureScoreLayouts()
        {
            int width = Screen.width, height = Screen.height;
            var mode = Screen.fullScreenMode;
            try
            {
                yield return Scenario(false, true, true);
                var card = Object.FindObjectsByType<EdictCard>().Single(c => c.Slot == General.Edicts.Edict_B);
                card.transform.Find("Help").GetComponent<Button>().onClick.Invoke();
                foreach (int w in new[] { 1024, 2560 })
                {
                    Screen.SetResolution(w, w == 1024 ? 768 : 1080, false);
                    for (int i = 0; i < 10; i++) yield return null;
                    yield return new WaitForEndOfFrame();
                    var shot = ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(Path.Combine(Application.dataPath, $"R01-{w}.png"), shot.EncodeToPNG());
                    Object.Destroy(shot);
                }
            }
            finally { Screen.SetResolution(width, height, mode); }
        }
    }
}
#endif
