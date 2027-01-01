using System;
using System.Collections.Generic;

namespace Kartografowie.General
{
    // Version 1: xorshift32. Keep zero out of the state space.
    public sealed class SessionRandom
    {
        public const int Version = 1;
        public uint State { get; private set; }

        public SessionRandom(uint state)
        {
            if (state == 0) throw new ArgumentOutOfRangeException(nameof(state));
            State = state;
        }

        public int Range(int min, int max)
        {
            if (min < 0 || max <= min) throw new ArgumentOutOfRangeException(nameof(max));
            uint width = (uint)(max - min);
            uint limit = uint.MaxValue - uint.MaxValue % width;
            do
            {
                uint x = State;
                x ^= x << 13;
                x ^= x >> 17;
                State = x ^ (x << 5);
            } while (State > limit);
            return min + (int)((State - 1) % width);
        }

        public void Shuffle<T>(IList<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = Range(0, i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
        }
    }

    public sealed class SessionRolls
    {
        public uint Seed { get; }
        public SessionRandom Map { get; }
        public SessionRandom Edicts { get; }
        public SessionRandom Deck { get; }

        public SessionRolls(uint seed, uint? deckState = null)
        {
            Seed = seed;
            var source = new SessionRandom(seed);
            uint Split()
            {
                source.Range(0, 1);
                return source.State;
            }
            Map = new SessionRandom(Split());
            Edicts = new SessionRandom(Split());
            Deck = new SessionRandom(deckState ?? Split());
        }
    }
}
