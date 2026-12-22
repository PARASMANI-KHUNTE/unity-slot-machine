using System.Collections.Generic;

namespace SlotMachine.Core
{
    /// <summary>
    /// Pure game-logic (no Unity scene dependencies) that decides a spin
    /// outcome and evaluates wins/payouts. This keeps rules testable and
    /// separate from presentation/animation.
    /// </summary>
    public class SlotMachineModel
    {
        public IReadOnlyList<SymbolDefinition> Symbols => _symbols;
        public int ReelCount { get; }

        private readonly List<SymbolDefinition> _symbols;
        private readonly SlotRng _rng;

        public SlotMachineModel(IEnumerable<SymbolDefinition> symbols, int reelCount = 3, int? seed = null)
        {
            _symbols = new List<SymbolDefinition>(symbols);
            ReelCount = reelCount;
            _rng = seed.HasValue ? new SlotRng(seed.Value) : new SlotRng();

            if (_symbols.Count == 0)
                throw new System.ArgumentException("At least one symbol is required.", nameof(symbols));
            if (ReelCount < 2)
                throw new System.ArgumentException("ReelCount must be at least 2.", nameof(reelCount));
        }

        /// <summary>
        /// Rolls a random stop for each reel using the RNG, then evaluates
        /// the result. Each reel is independent (fair/unpredictable).
        /// </summary>
        public SpinResult Spin(int bet)
        {
            var result = new SpinResult(ReelCount);
            for (int i = 0; i < ReelCount; i++)
            {
                result.ReelStops[i] = _rng.Next(_symbols.Count);
            }
            Evaluate(result, bet);
            return result;
        }

        /// <summary>
        /// Win rule: all reels show the same symbol.
        /// Bonus: if the matched symbol is flagged as bonus, mark it (and
        /// award its payout) so a bonus round can be layered on top.
        /// </summary>
        public void Evaluate(SpinResult result, int bet)
        {
            int first = result.ReelStops[0];
            bool allMatch = true;
            for (int i = 1; i < result.ReelStops.Length; i++)
            {
                if (result.ReelStops[i] != first) { allMatch = false; break; }
            }

            result.IsWin = allMatch;
            result.IsBonus = allMatch && _symbols[first].IsBonus;
            result.MatchedSymbol = allMatch ? _symbols[first] : null;
            result.Payout = allMatch ? bet * _symbols[first].PayoutMultiplier : 0;
        }

        public SymbolDefinition GetSymbol(int index) => _symbols[index];
    }
}
