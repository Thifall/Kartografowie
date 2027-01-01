using UnityEngine;

namespace Kartografowie.General
{
    public sealed class SeasonProgress
    {
        private static readonly int[] Limits = { 8, 8, 7, 6 };
        public Seasons Current { get; private set; }
        public int Elapsed { get; private set; }
        public static int LimitFor(Seasons season) => Limits[(int)season];
        public int Limit => LimitFor(Current);
        public bool Finished { get; private set; }
        public bool AtLimit => !Finished && Elapsed >= Limit;

        internal void Restore(SessionData data)
        {
            Current = System.Enum.Parse<Seasons>(data.season);
            Elapsed = data.elapsed;
            Finished = data.Finished;
        }

        public void Add(int cost)
        {
            if (cost < 0) throw new System.ArgumentOutOfRangeException(nameof(cost));
            if (!Finished) Elapsed += cost;
        }

        public bool Advance()
        {
            if (!AtLimit) return false;
            if (Current == Seasons.Winter) Finished = true;
            else
            {
                Current++;
                Elapsed = 0;
            }
            return true;
        }
    }

    public class SeasonManager : MonoBehaviour
    {
        public SeasonEndEventSO seasonEndEvent;
        public SeasonProgress Progress { get; } = new();

        public event System.Action Changed;

        public void ProgressSeason(int cardProgress)
        {
            Progress.Add(cardProgress);
            Changed?.Invoke();
        }

        internal bool IsSeasonOver() => Progress.AtLimit;

        internal void NextSeason()
        {
            var ending = Progress.Current;
            if (!Progress.Advance()) return;
            Changed?.Invoke();
            seasonEndEvent.RaiseEvent(ending, Progress.Finished);
        }
    }
}
