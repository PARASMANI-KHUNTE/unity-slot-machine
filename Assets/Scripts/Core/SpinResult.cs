using System;
using UnityEngine;

namespace SlotMachine.Core
{
    /// <summary>
    /// Result of a single spin: the symbol index chosen per reel and
    /// whether the spin is a win.
    /// </summary>
    [Serializable]
    public class SpinResult
    {
        public int[] ReelStops;          // symbol index per reel
        public bool IsWin;
        public bool IsBonus;
        public int Payout;
        public SymbolDefinition MatchedSymbol; // non-null when IsWin

        public SpinResult(int reelCount)
        {
            ReelStops = new int[reelCount];
        }
    }
}
