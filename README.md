# Unity Slot Machine (Assignment)

A simple 3-reel slot machine built in **Unity (C#)** for the Unity Slot Game assignment. The project uses the provided art assets and implements RNG-driven spins, smooth reel animations, win detection, and a payout/balance HUD.

## Game Overview

- **Reels:** 3 vertical reels, each showing symbols from the provided asset pack (`slot-symbol1..4`).
- **Spin:** Press **SPIN** to roll. Each reel spins and stops in a staggered sequence (left → right) for a realistic slot feel.
- **Win condition:** **All 3 reels show the same symbol**.
- **Payouts:** Each symbol has a payout multiplier (e.g. Cherry/Bar/Bell/Seven = 5x/10x/20x/50x). Payout = `bet * multiplier` on a 3-of-a-kind match.
- **Bonus:** The highest-value symbol (Seven / last symbol) is flagged as a **BONUS** symbol; landing 3 of it pays its multiplier and displays a BONUS callout (easy hook for extending into a bonus round).
- **RNG:** Outcomes are decided by a dedicated `SlotRng` (C# `System.Random`, seeded per session) so every reel stop is independent and unpredictable.
- **HUD:** Balance, current bet, bet +/-, and a message/win banner.

## Project Structure

```
Assets/
  Art/                     # Provided assignment art assets (PNG/GIF)
  Resources/Art/           # Same art copied for runtime loading
  Scenes/
    Main.unity             # Base scene (camera). UI is built at runtime.
  Scripts/
    Core/
      SymbolDefinition.cs  # Symbol data (id, name, sprite, payout, bonus flag)
      SpinResult.cs        # Per-spin result model
      SlotRng.cs           # RNG wrapper (fair, centralized)
      SlotMachineModel.cs  # Pure game logic: roll + evaluate win/payout
      Reel.cs              # Reel visual: strip build + spin/stop animation
    UI/
      SlotMachineController.cs  # Orchestrates spin flow, HUD, buttons
    Bootstrap/
      RuntimeBootstrap.cs  # Builds the playable UI at runtime from code/assets
    Editor/
      BuildScript.cs       # Batchmode WebGL build entry point
  Prefabs/
  Animations/
  UI/
  Sounds/
Build/
  WebGL/                   # WebGL build output (generated)
ProjectSettings/
Packages/
```

## How It Works (Approach)

- **Separation of concerns (OOP):** Game rules live in pure C# classes (`SlotMachineModel`, `SlotRng`, `SymbolDefinition`, `SpinResult`) with no scene dependency, so the win/payout logic is small and testable. Presentation lives in `Reel` (animation) and `SlotMachineController` (UI/HUD/flow). `RuntimeBootstrap` composes the scene at runtime.
- **Animation:** Each `Reel` builds a vertical strip of symbol images (3 copies for seamless wrapping). On spin it scrolls the strip at a constant speed for a minimum duration, then eases out (cubic ease-out) to the exact target symbol and snaps into place. Reels stop with a staggered delay for a classic slot feel.
- **Randomness:** `SlotMachineModel.Spin()` rolls one random index per reel via `SlotRng.Next(symbolCount)` and then evaluates the win rule (all equal) and payout. The outcome is decided up front, then the reels animate to that result.

## Running the Project

### In Unity Editor
1. Install **Unity Hub** + **Unity 6000.7.1f1** (or a compatible 6000.x) with **WebGL Build Support**.
2. Open this folder as a Unity project (`F:\Codes\Slot Machine` / the repo root).
3. Open `Assets/Scenes/Main.unity` and press **Play**. The runtime bootstrap builds the UI and the game is playable.

### WebGL Build
- A WebGL build is generated into `Build/WebGL/`.
- To serve it locally (WebGL needs an HTTP server, not `file://`):
  ```powershell
  # from the repo root
  python -m http.server 8080 --directory "Build/WebGL"
  # then open http://localhost:8080
  ```
  (Any static server works, e.g. `npx serve Build/WebGL`.)

### Rebuilding WebGL (batchmode)
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "F:\Codes\Slot Machine" -executeMethod SlotMachine.Editor.BuildScript.BuildWebGL -logFile "build-webgl.log"
```

## Controls
- **SPIN** — spin the reels (costs current bet).
- **BET + / BET -** — adjust wager (clamped, min 10 / max 200).

## Notes / Assumptions
- Symbols and payouts are configured in code with sensible defaults and can be tuned in the Inspector when using a hand-authored scene.
- The runtime bootstrap uses built-in UI resources so the project runs without extra packages; TextMeshPro can be swapped in (package is listed in the manifest) for richer typography.
- The provided art is used for the background, frame/window, buttons, popup banner, and the 4 reel symbols.

## Bonus Features
- **BONUS symbol:** the top symbol (Seven) is flagged as bonus and awards a highlighted BONUS win.
- **Staggered reel stops + easing** for a more realistic, juicy spin feel.
- **Bet management & balance** with clear HUD/messaging.

## Audio Feedback
- **Spin riser:** rising chirp that plays when the spin starts, indicating the reel motion.
- **Win sound:** a chord-like “ding” played on a regular 3-of-a-kind win.
- **Bonus sound:** a brighter, rising-tone sound played when 3 Sevens land (bonus win).
- **Button click:** subtle click on SPIN / BET +/- presses for tactile feedback.
- All audio clips are generated at runtime via `AudioUtility` (sine-wave synthesis) so no external audio assets are required; inspector assignments override the generated clips if desired.

## UI/UX Polish
- **Win text flash:** the win message pulses between white and gold color during the win animation.
- **Win banner pulse:** the win banner fades in/out repeatedly for additional visual emphasis.
- **Text color themes:** win text uses gold (#FDD35F), bonus text uses amber (#FFD700), and normal HUD text is white.
- **Balance/bet HUD:** clearly displays current balance and bet amount, updates immediately on bet changes and after each spin.
- **Staggered reel stops:** reels 2 and 3 stop after reel 1, with 0.45s delay between each, creating a classic slot machine anticipation feel.
- **Cubic ease-out animation:** reels ease smoothly to a stop rather than snapping instantly, improving the game feel.

## Tech
- Engine: Unity 6000.7.1f1 (C#)
- Platform: WebGL
