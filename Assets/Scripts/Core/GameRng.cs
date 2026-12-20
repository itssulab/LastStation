using Unity.Mathematics;

namespace LastStation
{
    /// <summary>
    /// Serializable, cross-platform deterministic RNG backed by Unity.Mathematics.Random.
    /// Stores its uint state directly inside GameState so saves preserve exact RNG progression
    /// and prevent reload savescumming while remaining reproducible per seed.
    /// </summary>
    public static class GameRng
    {
        public static void Init(GameState s, int seed)
        {
            if (s == null) return;
            uint idx = unchecked((uint)seed);
            if (idx == 0u) idx = 1u;
            var r = Random.CreateFromIndex(idx);
            s.rngState = r.state == 0u ? 1u : r.state;
        }

        private static Random Pull(GameState s)
        {
            if (s.rngState == 0u)
                Init(s, s.seed == 0 ? 1 : s.seed);
            return new Random(s.rngState);
        }

        public static int NextInt(GameState s, int maxExclusive)
        {
            if (maxExclusive <= 0) return 0;
            var r = Pull(s);
            int val = r.NextInt(0, maxExclusive);
            s.rngState = r.state == 0u ? 1u : r.state;
            return val;
        }

        public static int NextInt(GameState s, int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            var r = Pull(s);
            int val = r.NextInt(minInclusive, maxExclusive);
            s.rngState = r.state == 0u ? 1u : r.state;
            return val;
        }
    }
}
