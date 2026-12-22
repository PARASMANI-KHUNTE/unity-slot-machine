using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Core;

namespace SlotMachine.UI
{
    /// <summary>
    /// Main game controller. Wires UI, builds the symbol list from provided
    /// art, drives spins, updates HUD, and plays audio feedback.
    /// </summary>
    public class SlotMachineController : MonoBehaviour
    {
        [Header("Reels (left to right)")]
        [SerializeField] private Reel[] reels;

        [Header("Symbol Art (assign slot-symbol sprites in order)")]
        [SerializeField] private Sprite[] symbolSprites;
        [SerializeField] private string[] symbolNames;
        [SerializeField] private int[] symbolPayouts; // 3-match payout multiplier per symbol

        [Header("UI")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button betUpButton;
        [SerializeField] private Button betDownButton;
        [SerializeField] private Text balanceText;
        [SerializeField] private Text betText;
        [SerializeField] private Text winText;
        [SerializeField] private Text messageText;
        [SerializeField] private GameObject winBanner;
        // UI tint colors for feedback
        [Header("Feedback Colors")]
        [SerializeField] private Color winTextColor = new Color(1f, 0.93f, 0.2f); // gold
        [SerializeField] private Color bonusTextColor = new Color(1f, 0.84f, 0f); // amber
        [SerializeField] private Color normalTextColor = Color.white;

        [Header("Audio")]
        [SerializeField] private AudioClip spinRiserClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip bonusClip;
        [SerializeField] private AudioClip buttonClickClip;

        // Cached generated clips (fallback if inspector clips not assigned)
        private AudioClip _cachedSpinRiser;
        private AudioClip _cachedWin;
        private AudioClip _cachedBonus;
        private AudioClip _cachedClick;

        // Runtime AudioSource (added if not assigned)
        private AudioSource _audioSource;

        // Temporary color tweak coroutines
        private Coroutine _winTextPulse;
        private Coroutine _bannerPulse;

        // Config fields (serialized)
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int minBet = 10;
        [SerializeField] private int maxBet = 200;
        [SerializeField] private int betStep = 10;

        // References
        private SlotMachineModel _model;
        private readonly List<SymbolDefinition> _symbols = new List<SymbolDefinition>();
        private int _balance;
        private int _bet;
        private bool _spinning;

        public int Balance => _balance;
        public int Bet => _bet;
        public bool IsSpinning => _spinning;

        // --- AudioSource lazy init ---
        private AudioSource AudioSource
        {
            get
            {
                if (_audioSource != null) return _audioSource;
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.playOnAwake = false;
                _audioSource.spatialBlend = 0f; // 2D
                return _audioSource;
            }
        }

        // --- Audio helper ---
        private void PlayClip(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            var source = AudioSource;
            source.volume = volume;
            source.PlayOneShot(clip);
        }

        // --- UI feedback tweaks
        private IEnumerator FlashWinText()
        {
            if (winText == null) yield break;
            Color c = winText.color;
            float t = 0f;
            while (t < 0.75f)
            {
                t += Time.unscaledDeltaTime;
                // pulse between normal and win color
                c = Color.Lerp(normalTextColor, winTextColor, Mathf.PingPong(t * 2f, 1f));
                winText.color = c;
                yield return null;
            }
            winText.color = winTextColor;
        }

        private IEnumerator PulseWinBanner()
        {
            if (winBanner == null) yield break;
            Image img = winBanner.GetComponent<Image>();
            if (img == null) yield break;
            float t = 0f;
            Color orig = img.color;
            while (t < 1.5f)
            {
                t += Time.unscaledDeltaTime;
                float alpha = Mathf.PingPong(t * 1.5f, 1f);
                img.color = new Color(orig.r, orig.g, orig.b, alpha);
                yield return null;
            }
            img.color = orig;
        }

        public void Configure(Reel[] reelRefs, Sprite[] sprites, Button spin, Button betUp, Button betDown,
            Text balance, Text bet, Text win, Text message, GameObject banner)
        {
            reels = reelRefs;
            symbolSprites = sprites;
            spinButton = spin;
            betUpButton = betUp;
            betDownButton = betDown;
            balanceText = balance;
            betText = bet;
            winText = win;
            messageText = message;
            winBanner = banner;
        }

        private void Awake()
        {
            if (_model == null && reels != null && reels.Length > 0 && reels[0] != null)
            {
                Init();
            }
        }

        /// <summary>Build model/symbols and wire buttons. Safe to call after Configure().</summary>
        public void Init()
        {
            // Pre-generate fallback audio clips if inspector assignments are missing.
            _cachedSpinRiser = spinRiserClip ?? SlotMachine.Core.AudioUtility.CreateSpinRiser();
            _cachedWin = winClip ?? SlotMachine.Core.AudioUtility.CreateWinClip();
            _cachedBonus = bonusClip ?? SlotMachine.Core.AudioUtility.CreateBonusClip();
            _cachedClick = buttonClickClip ?? SlotMachine.Core.AudioUtility.CreateClickClip();

            _balance = startingBalance;
            _bet = Mathf.Clamp(minBet * 2, minBet, maxBet);
            BuildSymbols();
            _model = new SlotMachineModel(_symbols, reels != null ? reels.Length : 3);

            for (int i = 0; i < reels.Length; i++)
            {
                int startIndex = Random.Range(0, _symbols.Count);
                reels[i].Initialize(_symbols, startIndex);
            }

            if (spinButton != null) { spinButton.onClick.RemoveListener(OnSpinPressed); spinButton.onClick.AddListener(OnSpinPressed); }
            if (betUpButton != null) { betUpButton.onClick.RemoveListener(IncreaseBet); betUpButton.onClick.AddListener(IncreaseBet); }
            if (betDownButton != null) { betDownButton.onClick.RemoveListener(DecreaseBet); betDownButton.onClick.AddListener(DecreaseBet); }

            RefreshHud("Good luck! Press SPIN.");
            if (winBanner != null) winBanner.SetActive(false);
        }

        private void OnDestroy()
        {
            if (spinButton != null) spinButton.onClick.RemoveListener(OnSpinPressed);
            if (betUpButton != null) betUpButton.onClick.RemoveListener(IncreaseBet);
            if (betDownButton != null) betDownButton.onClick.RemoveListener(DecreaseBet);
            // Cleanup coroutines
            if (_winTextPulse != null) { StopCoroutine(_winTextPulse); _winTextPulse = null; }
            if (_bannerPulse != null) { StopCoroutine(_bannerPulse); _bannerPulse = null; }
        }

        private void BuildSymbols()
        {
            _symbols.Clear();
            int count = symbolSprites != null ? symbolSprites.Length : 0;
            int[] defaultPayouts = { 5, 10, 20, 50 };
            string[] defaultNames = { "Cherry", "Bar", "Bell", "Seven" };

            for (int i = 0; i < count; i++)
            {
                string name = (symbolNames != null && i < symbolNames.Length && !string.IsNullOrEmpty(symbolNames[i]))
                    ? symbolNames[i] : (i < defaultNames.Length ? defaultNames[i] : $"Symbol {i + 1}");
                int payout = (symbolPayouts != null && i < symbolPayouts.Length && symbolPayouts[i] > 0)
                    ? symbolPayouts[i] : (i < defaultPayouts.Length ? defaultPayouts[i] : (i + 1) * 5);
                bool bonus = name.ToLower().Contains("seven") || name.ToLower().Contains("bonus") || i == count - 1;
                _symbols.Add(new SymbolDefinition($"sym_{i}", name, symbolSprites[i], payout, bonus));
            }

            if (_symbols.Count == 0)
            {
                for (int i = 0; i < 4; i++)
                    _symbols.Add(new SymbolDefinition($"sym_{i}", defaultNames[i], null, defaultPayouts[i], i == 3));
            }
        }

        public void OnSpinPressed()
        {
            if (_spinning) return;
            if (_balance < _bet) { RefreshHud("Not enough balance. Lower your bet."); return; }
            // Button click sound
            PlayClip(_cachedClick, 0.6f);
            StartCoroutine(SpinFlow());
        }

        public void IncreaseBet()
        {
            if (_spinning) return;
            _bet = Mathf.Min(maxBet, _bet + betStep);
            RefreshHud($"Bet set to {_bet}.");
            PlayClip(_cachedClick, 0.5f);
        }

        public void DecreaseBet()
        {
            if (_spinning) return;
            _bet = Mathf.Max(minBet, _bet - betStep);
            RefreshHud($"Bet set to {_bet}.");
            PlayClip(_cachedClick, 0.5f);
        }

        private IEnumerator SpinFlow()
        {
            _spinning = true;
            _balance -= _bet;
            if (winBanner != null) winBanner.SetActive(false);
            RefreshHud("Spinning...");
            SetButtonsInteractable(false);

            // Play spin riser at spin start
            PlayClip(_cachedSpinRiser, 0.7f);

            // Decide outcome up front via RNG (fair & deterministic per spin).
            SpinResult result = _model.Spin(_bet);

            int reelsDone = 0;
            for (int i = 0; i < reels.Length; i++)
            {
                int target = result.ReelStops[i];
                float delay = i * 0.45f; // staggered stops for realism
                reels[i].SpinTo(target, delay, () => reelsDone++);
            }

            yield return new WaitUntil(() => reelsDone >= reels.Length);

            if (result.IsWin)
            {
                _balance += result.Payout;
                string bonusNote = result.IsBonus ? "  BONUS!" : string.Empty;
                RefreshHud($"WIN! {result.MatchedSymbol.DisplayName} x3  +{result.Payout}{bonusNote}");
                if (winBanner != null) winBanner.SetActive(true);

                // Play win/bonus sound
                if (result.IsBonus)
                {
                    PlayClip(_cachedBonus, 0.85f);
                    // Pulse banner and win text for bonus
                    _bannerPulse ??= StartCoroutine(PulseWinBanner());
                    _winTextPulse ??= StartCoroutine(FlashWinText());
                }
                else
                {
                    PlayClip(_cachedWin, 0.8f);
                    // Quick flash for regular win
                    _winTextPulse ??= StartCoroutine(FlashWinText());
                }
            }
            else
            {
                RefreshHud("No match. Try again!");
                // Small miss sound (quiet)
                PlayClip(_cachedClick, 0.3f);
            }

            SetButtonsInteractable(true);
            _spinning = false;
        }

        private void SetButtonsInteractable(bool value)
        {
            if (spinButton != null) spinButton.interactable = value;
            if (betUpButton != null) betUpButton.interactable = value;
            if (betDownButton != null) betDownButton.interactable = value;
        }

        private void RefreshHud(string message = null)
        {
            if (balanceText != null) balanceText.text = $"Balance: {_balance}";
            if (betText != null) betText.text = $"Bet: {_bet}";
            if (message != null)
            {
                if (messageText != null) messageText.text = message;
                if (winText != null) winText.text = message;
            }
            else if (winText != null && string.IsNullOrEmpty(winText.text))
            {
                winText.text = "Ready";
            }
        }

        // Exposed for UI buttons wired via Inspector UnityEvent.
        public void Spin() => OnSpinPressed();
    }
}
