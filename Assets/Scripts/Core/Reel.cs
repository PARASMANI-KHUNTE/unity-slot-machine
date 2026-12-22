using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine.Core
{
    /// <summary>
    /// Visual controller for a single reel. Builds a vertical strip of symbol
    /// images and animates it to simulate spinning, then eases to the target.
    /// </summary>
    public class Reel : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField] private RectTransform window;      // visible mask/window
        [SerializeField] private RectTransform strip;       // moving container holding symbol images
        [SerializeField] private Image symbolTemplate;      // disabled template image to clone

        [Header("Spin Feel")]
        [SerializeField] private float symbolHeight = 160f;
        [SerializeField] private float spinSpeed = 2200f;    // pixels/sec during full spin
        [SerializeField] private float minSpinTime = 1.0f;
        [SerializeField] private float stopDuration = 0.35f; // ease-out duration

        private System.Collections.Generic.List<SymbolDefinition> _symbols = new System.Collections.Generic.List<SymbolDefinition>();
        private readonly System.Collections.Generic.List<Image> _cells = new System.Collections.Generic.List<Image>();
        private int _currentIndex;
        private bool _spinning;
        private Coroutine _spinRoutine;

        public bool IsSpinning => _spinning;
        public int CurrentIndex => _currentIndex;

        /// <summary>Allows runtime wiring (used by the bootstrapper).</summary>
        public void Configure(RectTransform windowRt, RectTransform stripRt, Image template, float height)
        {
            window = windowRt;
            strip = stripRt;
            symbolTemplate = template;
            symbolHeight = height;
        }

        /// <summary>Builds the strip from the symbol list and shows initialIndex.</summary>
        public void Initialize(System.Collections.Generic.IReadOnlyList<SymbolDefinition> symbols, int initialIndex)
        {
            _symbols = new System.Collections.Generic.List<SymbolDefinition>(symbols);
            _currentIndex = Mathf.Clamp(initialIndex, 0, Mathf.Max(0, _symbols.Count - 1));
            BuildStrip();
            if (_symbols.Count > 0) SetStripToIndex(_currentIndex);
        }

        private void BuildStrip()
        {
            foreach (var c in _cells)
            {
                if (c != null && c != symbolTemplate) Destroy(c.gameObject);
            }
            _cells.Clear();

            if (symbolTemplate == null || strip == null) return;
            symbolTemplate.gameObject.SetActive(false);

            // Build 3 copies so we can scroll and wrap seamlessly.
            int copies = 3;
            int total = Mathf.Max(1, _symbols.Count) * copies;
            for (int i = 0; i < total; i++)
            {
                var img = Instantiate(symbolTemplate, strip);
                img.gameObject.SetActive(true);
                img.name = $"Symbol_{i}";
                var sym = _symbols[i % _symbols.Count];
                img.sprite = sym.Sprite;
                img.preserveAspect = true;
                img.color = Color.white;
                var rt = img.rectTransform;
                rt.anchorMin = new Vector2(0.5f, 1f);
                rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.sizeDelta = new Vector2(symbolHeight * 0.9f, symbolHeight * 0.9f);
                rt.anchoredPosition = new Vector2(0f, -(i * symbolHeight + symbolHeight * 0.05f));
                _cells.Add(img);
            }

            strip.sizeDelta = new Vector2(strip.sizeDelta.x, total * symbolHeight);
        }

        private void SetStripToIndex(int symbolIndex)
        {
            if (strip == null || _symbols.Count == 0) return;
            int baseIndex = _symbols.Count + symbolIndex; // middle copy
            strip.anchoredPosition = new Vector2(strip.anchoredPosition.x, baseIndex * symbolHeight);
        }

        /// <summary>
        /// Spins the reel for at least minSpinTime then lands on targetIndex.
        /// extraDelay staggers reels so they stop one after another.
        /// </summary>
        public Coroutine SpinTo(int targetIndex, float extraDelay, System.Action onComplete)
        {
            if (_spinRoutine != null) StopCoroutine(_spinRoutine);
            _spinRoutine = StartCoroutine(SpinRoutine(targetIndex, extraDelay, onComplete));
            return _spinRoutine;
        }

        private System.Collections.IEnumerator SpinRoutine(int targetIndex, float extraDelay, System.Action onComplete)
        {
            _spinning = true;
            float elapsed = 0f;
            float totalTime = minSpinTime + extraDelay;

            float y = strip.anchoredPosition.y;
            float setHeight = _symbols.Count * symbolHeight;
            float maxY = (_symbols.Count * 2) * symbolHeight;

            while (elapsed < totalTime)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                y += spinSpeed * dt;
                if (y >= maxY) y -= setHeight;
                strip.anchoredPosition = new Vector2(strip.anchoredPosition.x, y);
                yield return null;
            }

            int targetBase = _symbols.Count + Mathf.Clamp(targetIndex, 0, _symbols.Count - 1);
            float targetY = targetBase * symbolHeight;
            while (targetY < y) targetY += setHeight; // always move forward
            targetY += setHeight; // extra distance for satisfying decel

            float startY = y;
            float t = 0f;
            while (t < stopDuration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / stopDuration);
                float eased = 1f - Mathf.Pow(1f - p, 3f); // easeOutCubic
                float newY = Mathf.Lerp(startY, targetY, eased);
                float wrapped = newY;
                float wrapLimit = maxY + setHeight;
                while (wrapped >= wrapLimit) wrapped -= setHeight;
                strip.anchoredPosition = new Vector2(strip.anchoredPosition.x, wrapped);
                yield return null;
            }

            SetStripToIndex(targetIndex);
            _currentIndex = targetIndex;
            _spinning = false;
            _spinRoutine = null;
            onComplete?.Invoke();
        }

        public void SetImmediate(int symbolIndex)
        {
            if (_spinRoutine != null) { StopCoroutine(_spinRoutine); _spinRoutine = null; }
            _spinning = false;
            _currentIndex = Mathf.Clamp(symbolIndex, 0, Mathf.Max(0, _symbols.Count - 1));
            if (_symbols.Count > 0) SetStripToIndex(_currentIndex);
        }
    }
}
