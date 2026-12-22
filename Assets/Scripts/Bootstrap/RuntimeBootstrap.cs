using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Core;
using SlotMachine.UI;

namespace SlotMachine.Bootstrap
{
    /// <summary>
    /// Runtime bootstrapper that builds the full slot-machine UI from code so the
    /// project is playable even without a hand-authored scene. It loads the
    /// provided art from Resources/Art and wires the SlotMachineController.
    /// </summary>
    public class RuntimeBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
            if (FindAnyObjectByType<SlotMachineController>() != null) return;
            var go = new GameObject("SlotMachineBootstrap");
            DontDestroyOnLoad(go);
            go.AddComponent<RuntimeBootstrap>();
        }

        private void Start()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Sprite bg = LoadSprite("bg_gradient");
            Sprite frame = LoadSprite("slot-machine5");
            Sprite middle = LoadSprite("slot_machine_Middle_box");
            Sprite popup = LoadSprite("popup");
            Sprite btnRed = LoadSprite("slot_machine_buttons-04");
            Sprite btnBlue = LoadSprite("slot_machine_buttons-02");
            Sprite btnGreen = LoadSprite("slot_machine_buttons-03");
            Sprite yesNo = LoadSprite("Yes_No_Btn");

            Sprite[] symbols = new Sprite[]
            {
                LoadSprite("slot-symbol1"),
                LoadSprite("slot-symbol2"),
                LoadSprite("slot-symbol3"),
                LoadSprite("slot-symbol4")
            };

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
            }

            var bgImg = CreateImage("Background", canvasGo.transform, bg, Color.white);
            Stretch(bgImg.rectTransform);

            var title = CreateText("Title", canvasGo.transform, "SLOT MACHINE", 64, FontStyle.Bold, Color.white);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(800, 100));

            var frameImg = CreateImage("MachineFrame", canvasGo.transform, frame != null ? frame : middle, Color.white);
            Anchor(frameImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 120), new Vector2(900, 900));
            frameImg.preserveAspect = true;

            var windowImg = CreateImage("ReelWindow", canvasGo.transform, middle, Color.white);
            Anchor(windowImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(760, 320));
            windowImg.preserveAspect = true;

            var reelsRoot = new GameObject("ReelsRoot", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
            reelsRoot.transform.SetParent(canvasGo.transform, false);
            var reelsRootRt = reelsRoot.GetComponent<RectTransform>();
            Anchor(reelsRootRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(660, 240));
            reelsRoot.GetComponent<Image>().color = new Color(0, 0, 0, 0.15f);

            float[] xs = new float[] { -220f, 0f, 220f };
            Reel[] reelComponents = new Reel[3];
            for (int i = 0; i < 3; i++) reelComponents[i] = CreateReel($"Reel_{i + 1}", reelsRoot.transform, xs[i], 200f, 240f);

            var bannerGo = new GameObject("WinBanner", typeof(RectTransform), typeof(Image));
            bannerGo.transform.SetParent(canvasGo.transform, false);
            var bannerImg = bannerGo.GetComponent<Image>();
            bannerImg.sprite = popup;
            bannerImg.preserveAspect = true;
            var bannerRt = bannerGo.GetComponent<RectTransform>();
            Anchor(bannerRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 430), new Vector2(520, 160));
            var bannerText = CreateText("WinBannerText", bannerGo.transform, "JACKPOT!", 48, FontStyle.Bold, new Color(1f, 0.93f, 0.4f));
            Stretch(bannerText.rectTransform);
            bannerGo.SetActive(false);

            var hudBg = CreateImage("HudPanel", canvasGo.transform, yesNo, new Color(1, 1, 1, 0.9f));
            Anchor(hudBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 360), new Vector2(860, 140));
            hudBg.preserveAspect = true;

            var balanceText = CreateText("BalanceText", canvasGo.transform, "Balance: 1000", 36, FontStyle.Bold, Color.white);
            Anchor(balanceText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-200, 370), new Vector2(300, 60));
            var betText = CreateText("BetText", canvasGo.transform, "Bet: 20", 36, FontStyle.Bold, Color.white);
            Anchor(betText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(200, 370), new Vector2(300, 60));
            var winText = CreateText("WinText", canvasGo.transform, "Ready", 34, FontStyle.Bold, new Color(1f, 0.95f, 0.6f));
            Anchor(winText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 300), new Vector2(800, 60));
            var msgText = CreateText("MessageText", canvasGo.transform, "Good luck! Press SPIN.", 28, FontStyle.Normal, Color.white);
            Anchor(msgText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 250), new Vector2(900, 60));

            var spinBtn = CreateButton("SpinButton", canvasGo.transform, btnRed, "SPIN", new Vector2(0, 120), new Vector2(320, 140), 44);
            var betUpBtn = CreateButton("BetUpButton", canvasGo.transform, btnBlue, "BET +", new Vector2(260, 120), new Vector2(200, 110), 30);
            var betDownBtn = CreateButton("BetDownButton", canvasGo.transform, btnGreen, "BET -", new Vector2(-260, 120), new Vector2(200, 110), 30);

            var controllerGo = new GameObject("SlotMachineController");
            controllerGo.transform.SetParent(canvasGo.transform, false);
            var controller = controllerGo.AddComponent<SlotMachineController>();
            controller.Configure(reelComponents, symbols, spinBtn, betUpBtn, betDownBtn, balanceText, betText, winText, msgText, bannerGo);
            controller.Init();
        }

        private static Sprite LoadSprite(string name)
        {
            var sprite = Resources.Load<Sprite>($"Art/{name}");
            if (sprite != null) return sprite;
            var tex = Resources.Load<Texture2D>($"Art/{name}");
            if (tex != null)
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            Debug.LogWarning($"[SlotMachine] Could not load sprite '{name}' from Resources/Art.");
            return null;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.preserveAspect = true;
            return img;
        }

        private static Text CreateText(string name, Transform parent, string text, int size, FontStyle style, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return t;
        }

        private static Button CreateButton(string name, Transform parent, Sprite sprite, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = Color.white;
            img.preserveAspect = true;
            var rt = go.GetComponent<RectTransform>();
            Anchor(rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), pos, size);
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            var txt = CreateText("Label", go.transform, label, fontSize, FontStyle.Bold, Color.white);
            Stretch(txt.rectTransform);
            return btn;
        }

        private static Reel CreateReel(string name, Transform parent, float x, float width, float height)
        {
            var windowGo = new GameObject(name + "_Window", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
            windowGo.transform.SetParent(parent, false);
            var windowRt = windowGo.GetComponent<RectTransform>();
            Anchor(windowRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(width, height));
            windowGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.001f);

            var stripGo = new GameObject(name + "_Strip", typeof(RectTransform));
            stripGo.transform.SetParent(windowGo.transform, false);
            var stripRt = stripGo.GetComponent<RectTransform>();
            stripRt.anchorMin = new Vector2(0.5f, 1f);
            stripRt.anchorMax = new Vector2(0.5f, 1f);
            stripRt.pivot = new Vector2(0.5f, 1f);
            stripRt.anchoredPosition = Vector2.zero;
            stripRt.sizeDelta = new Vector2(width, height);

            var templateGo = new GameObject(name + "_Template", typeof(RectTransform), typeof(Image));
            templateGo.transform.SetParent(stripGo.transform, false);
            var templateImg = templateGo.GetComponent<Image>();
            templateImg.preserveAspect = true;
            templateGo.SetActive(false);

            var reel = windowGo.AddComponent<Reel>();
            reel.Configure(windowRt, stripRt, templateImg, height);
            return reel;
        }

        private static void Anchor(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
        {
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos; rt.sizeDelta = size;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f); rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }
    }
}
