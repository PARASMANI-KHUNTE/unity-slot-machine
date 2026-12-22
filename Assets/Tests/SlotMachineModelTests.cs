using NUnit.Framework;
using SlotMachine.Core;

namespace SlotMachine.Tests
{
    /// <summary>
    /// Unit tests for the pure game rules (no Unity scene required).
    /// </summary>
    public class SlotMachineModelTests
    {
        private static SymbolDefinition[] MakeSymbols() => new[]
        {
            new SymbolDefinition("cherry", "Cherry", null, 5),
            new SymbolDefinition("bar", "Bar", null, 10),
            new SymbolDefinition("bell", "Bell", null, 20),
            new SymbolDefinition("seven", "Seven", null, 50, isBonus: true)
        };

        [Test]
        public void ThreeMatchingSymbols_Wins_AndPaysBetTimesMultiplier()
        {
            var model = new SlotMachineModel(MakeSymbols(), reelCount: 3, seed: 42);
            var result = new SpinResult(3) { ReelStops = new[] { 2, 2, 2 } };

            model.Evaluate(result, bet: 20);

            Assert.IsTrue(result.IsWin);
            Assert.IsFalse(result.IsBonus);
            Assert.AreEqual(result.Payout, 20 * 20);
            Assert.AreEqual("Bell", result.MatchedSymbol.DisplayName);
        }

        [Test]
        public void ThreeBonusSymbols_MarksBonusAndPaysBonusMultiplier()
        {
            var model = new SlotMachineModel(MakeSymbols(), reelCount: 3, seed: 1);
            var result = new SpinResult(3) { ReelStops = new[] { 3, 3, 3 } };

            model.Evaluate(result, bet: 10);

            Assert.IsTrue(result.IsWin);
            Assert.IsTrue(result.IsBonus);
            Assert.AreEqual(500, result.Payout);
        }

        [Test]
        public void MixedSymbols_DoesNotWin_AndPaysZero()
        {
            var model = new SlotMachineModel(MakeSymbols(), reelCount: 3, seed: 7);
            var result = new SpinResult(3) { ReelStops = new[] { 0, 0, 1 } };

            model.Evaluate(result, bet: 50);

            Assert.IsFalse(result.IsWin);
            Assert.IsFalse(result.IsBonus);
            Assert.IsNull(result.MatchedSymbol);
            Assert.AreEqual(0, result.Payout);
        }

        [Test]
        public void Spin_AlwaysProducesValidReelIndices()
        {
            var symbols = MakeSymbols();
            var model = new SlotMachineModel(symbols, reelCount: 3, seed: 12345);

            for (int i = 0; i < 200; i++)
            {
                var result = model.Spin(10);
                Assert.AreEqual(3, result.ReelStops.Length);
                foreach (int stop in result.ReelStops)
                {
                    Assert.GreaterOrEqual(stop, 0);
                    Assert.Less(stop, symbols.Length);
                }
            }
        }

        [Test]
        public void Spin_IsNotConstant_HasRandomVariation()
        {
            var model = new SlotMachineModel(MakeSymbols(), reelCount: 3, seed: 99);
            var seen = new System.Collections.Generic.HashSet<string>();

            for (int i = 0; i < 100; i++)
            {
                var r = model.Spin(10);
                seen.Add(string.Join(",", r.ReelStops));
            }

            Assert.Greater(seen.Count, 10, "RNG should produce varied outcomes.");
        }
    }
}
