using Kartografowie.Assets.Scripts.Scoring.Events;
using Kartografowie.General;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public class ScoreUpdater : MonoBehaviour
    {
        public OnScoreUpdatedEventSO onScoreUpdatedEvent;
        public Seasons season;
        public List<Edicts> edictsHandled;
        public List<TextMeshProUGUI> edictPointsTexts;

        private void OnDisable()
        {
            if (onScoreUpdatedEvent != null)
                onScoreUpdatedEvent.OnScoreUpdated -= HandleScoreUpdatedEvent;
        }

        private void OnEnable()
        {
            onScoreUpdatedEvent.OnScoreUpdated += HandleScoreUpdatedEvent;
            if(edictPointsTexts.Count != edictsHandled.Count)
            {
                Debug.LogError("The number of edict points texts does not match the number of edicts handled.");
                return;
            }
            if (edictsHandled.Count == 0)
            {
                Debug.LogWarning("No edicts handled, no points to display.");
                return;
            }
            SetupInitialValues();
        }

        private void SetupInitialValues()
        {
            var context = FindAnyObjectByType<Core.ScoreManager>()?.Context;
            foreach (var edict in edictsHandled)
            {
                int initialPoints = context?.GetScore(season, edict) ?? 0;
                int edictIndex = edictsHandled.IndexOf(edict);
                if (edictIndex >= 0 && edictIndex < edictPointsTexts.Count)
                {
                    edictPointsTexts[edictIndex].text = EdictScorePointText(edict, initialPoints);
                }
            }
        }

        private void HandleScoreUpdatedEvent(Seasons seasons, Edicts edicts, int points)
        {
            if (seasons == season && edictsHandled.Contains(edicts))
            {
                int edictIndex = edictsHandled.IndexOf(edicts);
                if (edictIndex >= 0 && edictIndex < edictPointsTexts.Count)
                {
                    edictPointsTexts[edictIndex].text = EdictScorePointText(edicts, points);
                }
            }
        }

        private string EdictScorePointText(Edicts edict, int points)
        {
            return $"{edict.EdictName()}: {points}";
        }
    }
}
