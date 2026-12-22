using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine.Core
{
    /// <summary>
    /// Defines a single slot symbol and its payout multiplier.
    /// Keeping this as a small data class makes it easy to extend with
    /// weights, bonus flags, or art references later.
    /// </summary>
    [System.Serializable]
    public class SymbolDefinition
    {
        public string Id;
        public string DisplayName;
        public Sprite Sprite;
        public int PayoutMultiplier; // payout = bet * multiplier when 3 match
        public bool IsBonus;

        public SymbolDefinition(string id, string displayName, Sprite sprite, int payoutMultiplier, bool isBonus = false)
        {
            Id = id;
            DisplayName = displayName;
            Sprite = sprite;
            PayoutMultiplier = payoutMultiplier;
            IsBonus = isBonus;
        }
    }
}
