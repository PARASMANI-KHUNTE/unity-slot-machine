using System;

namespace SlotMachine.Core
{
    /// <summary>
    /// Simple, explicit RNG wrapper. Centralizing randomness makes it easy
    /// to swap in a deterministic/seeded generator for testing or to enforce
    /// fairness rules in one place.
    /// </summary>
    public class SlotRng
    {
        private readonly Random _random;

        public SlotRng() : this(Environment.TickCount) { }

        public SlotRng(int seed)
        {
            _random = new Random(seed);
        }

        /// <summary>Returns an integer in [0, maxExclusive).</summary>
        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0) throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            return _random.Next(maxExclusive);
        }
    }
}
