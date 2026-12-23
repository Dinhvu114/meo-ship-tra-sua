using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using MeoShip.Core;
using MeoShip.Audio;
using MeoShip.World;

namespace MeoShip.UI
{
    /// <summary>
    /// Builds the whole UI in code at Awake (Canvas, EventSystem, Menu / HUD / Game Over panels)
    /// and shows the right panel when GameEvents.GameStateChanged fires.
    /// No prefabs needed: everything is created with UIFactory.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        // ---- Cozy pastel palette ----
        private static readonly Color Cream = new Color(1f, 0.96f, 0.88f, 1f);
        private static readonly Color CreamSoft = new Color(1f, 0.96f, 0.88f, 0.92f);
        private static readonly Color Brown = new Color(0.36f, 0.23f, 0.15f, 1f);
        private static readonly Color BrownLight = new Color(0.55f, 0.40f, 0.30f, 1f);
        private static readonly Color Pink = new Color(0.96f, 0.58f, 0.67f, 1f);
        private static readonly Color Teal = new Color(0.42f, 0.76f, 0.73f, 1f);
        private static readonly Color HeartFull = new Color(0.92f, 0.33f, 0.42f, 1f);
        private static readonly Color HeartEmpty = new Color(0.82f, 0.75f, 0.68f, 1f);
        private static readonly Color HeartLost = new Color(0.62f, 0.6f, 0.6f, 0.4f);  // tint on the heart art
        private static readonly Color DimOverlay = new Color(0.20f, 0.12f, 0.08f, 0.55f);

        private static int HeartCount => Upgrades.MaxHearts; // 3 + Extra Heart levels
        private const int CardCount = 3;
        private static readonly Vector2 HpBoxPosition = new Vector2(30f, -30f);
        private const float HeartSize = 84f, HeartGap = 92f, HudPillHeight = 124f;

        // ---- Panels ----
        private GameObject menuPanel;
        private GameObject hudPanel;
        private GameObject gameOverPanel;
        private GameObject upgradePanel;

        // ---- Menu widgets ----
        private Text menuBestText;
        private Image muteIcon;
        private RectTransform menuCat;     // bobs up and down on the menu

        // ---- HUD widgets ----
        private Image hpBox;               // fill of the hearts pill (flashes red when hit)
        private RectTransform hpRoot;      // the whole hearts pill (shakes when hit, resized to the heart count)
        private Image[] hearts;
        private Text scoreText;
        private Text bobaText;

        // ---- Upgrade card widgets ----
        private sealed class CardView
        {
            public Button Button;
            public CanvasGroup Group;
            public Image Shadow, Badge, Icon, NewTag;
            public Image[] Dots, DotRings;
            public Text Name, Desc;
        }

        private static readonly Vector2 CardSize = new Vector2(336f, 650f);
        private const float CardSpacing = 366f;
        private const float CardY = -55f;
        private const float BadgeSize = 248f;
        private const int MaxDots = 3;
        private const float DotSize = 27f;
        private const float DotGap = 42f;
        private static readonly Color CardShadow = new Color(0.24f, 0.14f, 0.08f, 0.35f);
        private static readonly Color DotOff = new Color(0.89f, 0.83f, 0.75f, 1f);
        private static readonly Color DotRing = new Color(0.96f, 0.58f, 0.67f, 0.35f);

        private CardView[] cards;
        private RectTransform cardRow;   // parent of the cards, scaled down to fit narrow screens
        private Coroutine popRoutine;
        private MeoShip.Player.PlayerController player;
        private float nextPickHeight = Upgrades.PickEveryHeight;
        private bool pickerOpen;
        private UpgradeType[] cardChoices = new UpgradeType[0];

        // ---- Game Over widgets ----
        private Text goScoreText;
        private Text goBestText;
        private GameObject goNewBest;

        // ---- References & runtime state ----
        private ScoreManager scoreManager;
        private AudioManager audioManager;
        private int bestAtRunStart;   // best score before this run, to detect "New best!"
        private int lastScore;
        private int lastHp = -1;      // -1 = no health event received yet
        private Coroutine flashRoutine;
        private Coroutine punchRoutine;

        private void Awake()
        {
            scoreManager = FindAnyObjectByType<ScoreManager>();

            EnsureEventSystem();
            Transform canvas = CreateCanvas().transform;

            BuildHud(canvas);       // HUD first so the full-screen panels draw on top of it
            BuildMenu(canvas);
            BuildGameOver(canvas);
            BuildUpgradePicker(canvas);

            ShowPanelFor(GameState.Menu);
        }

        private void Start()
        {
            audioManager = FindAnyObjectByType<AudioManager>();
            RefreshMuteLabel();
            RefreshMenuBest();
        }

        private void OnEnable()
        {
            GameEvents.GameStateChanged += OnGameStateChanged;
            GameEvents.PlayerHealthChanged += OnHealthChanged;
            GameEvents.ScoreChanged += OnScoreChanged;
            GameEvents.CollectiblePicked += OnCollectiblePicked;
        }

        private void OnDisable()
        {
            GameEvents.GameStateChanged -= OnGameStateChanged;
            GameEvents.PlayerHealthChanged -= OnHealthChanged;
            GameEvents.ScoreChanged -= OnScoreChanged;
            GameEvents.CollectiblePicked -= OnCollectiblePicked;
        }

        // =====================================================================
        //  Setup: Canvas + EventSystem
        // =====================================================================

        /// <summary>Creates an EventSystem using the new Input System UI module (only if the scene has none).</summary>
        private static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;

            var go = new GameObject("EventSystem", typeof(EventSystem));
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions(); // default point/click/navigate actions
        }

        /// <summary>Screen-space overlay canvas that scales from a 1080x1920 portrait reference.</summary>
        private Canvas CreateCanvas()
        {
            var go = new GameObject("UI Canvas", typeof(RectTransform));
            go.transform.SetParent(transform, false);

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        // =====================================================================
        //  Panels
        // =====================================================================

        /// <summary>
        /// Main menu (approved design): the street background, a cream sign with the title, the bouncing cat,
        /// a big PLAY button, the best score with a trophy, and a round sound button in the top-right corner.
        /// </summary>
        private void BuildMenu(Transform canvas)
        {
            RectTransform root = UIFactory.CreateRect(canvas, "MenuPanel");
            menuPanel = root.gameObject;
            Vector2 center = new Vector2(0.5f, 0.5f);

            // Background picture, scaled to cover the screen (crops the sides on tall phones).
            Image bg = UIFactory.CreatePanel(root, "Background", Color.white);
            bg.sprite = GameArt.Get("bg_street");
            if (bg.sprite != null)
            {
                var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = bg.sprite.rect.width / bg.sprite.rect.height;
            }
            else bg.color = CreamSoft;
            bg.raycastTarget = true; // blocks clicks to anything behind the menu

            RectTransform safe = UIFactory.CreateRect(root, "SafeArea");
            safe.gameObject.AddComponent<SafeAreaFitter>();

            // Title sign
            Image sign = UIFactory.CreatePill(safe, "TitleSign", Cream, new Vector2(900f, 400f), 70f, 16f);
            UIFactory.Place((RectTransform)sign.transform.parent, center, new Vector2(0f, 620f), new Vector2(900f, 400f));
            Transform t = sign.transform.parent;
            Text title1 = UIFactory.CreateText(t, "Title1", "Mèo Ship", 128, Brown);
            UIFactory.Place(title1.rectTransform, center, new Vector2(0f, 80f), new Vector2(860f, 150f));
            Text title2 = UIFactory.CreateText(t, "Title2", "Trà Sữa", 128, Pink);
            UIFactory.Place(title2.rectTransform, center, new Vector2(0f, -45f), new Vector2(860f, 150f));
            Text subtitle = UIFactory.CreateText(t, "Subtitle", "Tap left / right to steer", 44, BrownLight);
            UIFactory.Place(subtitle.rectTransform, center, new Vector2(0f, -140f), new Vector2(860f, 60f));

            // The cat, arms up
            Image cat = UIFactory.CreateImage(safe, "Cat", Color.white, Vector2.zero);
            cat.sprite = GameArt.Get("cat_jump");
            cat.preserveAspect = true;
            cat.enabled = cat.sprite != null;
            UIFactory.Place(cat.rectTransform, center, new Vector2(0f, 120f), new Vector2(520f, 520f));
            menuCat = cat.rectTransform;

            Button play = UIFactory.CreatePillButton(safe, "PlayButton", "PLAY", new Vector2(640f, 200f), Pink, 100, OnPlayClicked);
            UIFactory.Place((RectTransform)play.transform, center, new Vector2(0f, -330f), new Vector2(640f, 200f));

            // Best score chip: trophy + "Best 1234"
            Image best = UIFactory.CreatePill(safe, "BestChip", Cream, new Vector2(520f, 120f), 60f, 10f);
            UIFactory.Place((RectTransform)best.transform.parent, center, new Vector2(0f, -560f), new Vector2(520f, 120f));
            Image trophy = UIFactory.CreateImage(best.transform.parent, "Trophy", Color.white, Vector2.zero);
            trophy.sprite = GameArt.Get("ui_trophy");
            UIFactory.Place(trophy.rectTransform, new Vector2(0f, 0.5f), new Vector2(40f, 4f), new Vector2(84f, 84f));
            menuBestText = UIFactory.CreateText(best.transform.parent, "BestText", "Best 0", 56, Brown);
            UIFactory.Place(menuBestText.rectTransform, center, new Vector2(40f, 0f), new Vector2(400f, 100f));

            // Round sound button (top-right)
            Button mute = UIFactory.CreatePillButton(safe, "MuteButton", "", new Vector2(150f, 150f), Cream, 70, OnMuteClicked);
            UIFactory.Place((RectTransform)mute.transform, new Vector2(1f, 1f), new Vector2(-40f, -50f), new Vector2(150f, 150f));
            muteIcon = UIFactory.CreateImage(mute.transform.Find("Face"), "Icon", Color.white, Vector2.zero);
            UIFactory.Place(muteIcon.rectTransform, center, Vector2.zero, new Vector2(96f, 96f));

            // Round leaderboard button (top-left)
            Button board = LeaderboardPanel.CreateOpenButton(safe);
            UIFactory.Place((RectTransform)board.transform, new Vector2(0f, 1f), new Vector2(40f, -50f), new Vector2(150f, 150f));
        }

        /// <summary>
        /// In-game HUD (approved design) inside the safe area: a pill with hearts (top-left), the score in a pill
        /// (top-center) and the boba count with a cup icon (top-right).
        /// </summary>
        private void BuildHud(Transform canvas)
        {
            RectTransform hudRoot = UIFactory.CreateRect(canvas, "HUD");
            hudPanel = hudRoot.gameObject;

            RectTransform safe = UIFactory.CreateRect(hudRoot, "SafeArea");
            safe.gameObject.AddComponent<SafeAreaFitter>();

            Vector2 topLeft = new Vector2(0f, 1f);
            Vector2 topRight = new Vector2(1f, 1f);
            Vector2 top = new Vector2(0.5f, 1f);
            Vector2 center = new Vector2(0.5f, 0.5f);

            // --- Hearts pill ---
            hpBox = UIFactory.CreatePill(safe, "HpBox", Cream, Vector2.zero, HudPillHeight * 0.5f, 10f);
            hpRoot = (RectTransform)hpBox.transform.parent;
            UIFactory.Place(hpRoot, topLeft, HpBoxPosition, new Vector2(HeartsWidth(3), HudPillHeight));

            hearts = new Image[HeartCount];
            for (int i = 0; i < HeartCount; i++)
            {
                Image heart = UIFactory.CreateImage(hpRoot, "Heart" + i, Color.white, Vector2.zero);
                heart.sprite = GameArt.Get("ui_heart");
                if (heart.sprite == null) heart.color = HeartFull;
                UIFactory.Place(heart.rectTransform, new Vector2(0f, 0.5f), new Vector2(26f + i * HeartGap, 2f), new Vector2(HeartSize, HeartSize));
                hearts[i] = heart;
            }

            // --- Score pill (top-center) ---
            Image scoreBox = UIFactory.CreatePill(safe, "ScoreBox", Cream, Vector2.zero, 68f, 10f);
            UIFactory.Place((RectTransform)scoreBox.transform.parent, top, new Vector2(0f, -26f), new Vector2(300f, 136f));
            scoreText = UIFactory.CreateText(scoreBox.transform.parent, "ScoreText", "0", 84, Brown);
            UIFactory.Place(scoreText.rectTransform, center, new Vector2(0f, 2f), new Vector2(300f, 130f));

            // --- Boba pill (top-right): cup icon + count ---
            Image bobaBox = UIFactory.CreatePill(safe, "BobaBox", Cream, Vector2.zero, HudPillHeight * 0.5f, 10f);
            UIFactory.Place((RectTransform)bobaBox.transform.parent, topRight, new Vector2(-30f, -30f), new Vector2(230f, HudPillHeight));
            Image cup = UIFactory.CreateImage(bobaBox.transform.parent, "Cup", Color.white, Vector2.zero);
            cup.sprite = GameArt.Get("boba");
            cup.preserveAspect = true;
            UIFactory.Place(cup.rectTransform, new Vector2(0f, 0.5f), new Vector2(24f, 4f), new Vector2(70f, 92f));
            bobaText = UIFactory.CreateText(bobaBox.transform.parent, "BobaText", "0", 60, Brown);
            UIFactory.Place(bobaText.rectTransform, new Vector2(0f, 0.5f), new Vector2(100f, 2f), new Vector2(110f, 110f));
        }

        /// <summary>Width of the hearts pill for a number of hearts.</summary>
        private static float HeartsWidth(int count) => 52f + (count - 1) * HeartGap + HeartSize;

        /// <summary>
        /// Game over (approved design): dimmed game, a cream card with the hurt cat sitting on top, the score in big
        /// pink numbers, a "New best!" ribbon, the best score, and the Retry / Menu buttons.
        /// </summary>
        private void BuildGameOver(Transform canvas)
        {
            Image overlay = UIFactory.CreatePanel(canvas, "GameOverPanel", DimOverlay);
            gameOverPanel = overlay.gameObject;
            Vector2 center = new Vector2(0.5f, 0.5f);

            Image card = UIFactory.CreatePill(overlay.transform, "Card", Cream, Vector2.zero, 80f, 18f);
            RectTransform cardRoot = (RectTransform)card.transform.parent;
            UIFactory.Place(cardRoot, center, new Vector2(0f, -115f), new Vector2(860f, 1130f));
            Transform c = cardRoot;

            Image cat = UIFactory.CreateImage(overlay.transform, "Cat", Color.white, Vector2.zero);
            cat.sprite = GameArt.Get("cat_hurt");
            cat.preserveAspect = true;
            cat.enabled = cat.sprite != null;
            UIFactory.Place(cat.rectTransform, center, new Vector2(0f, 560f), new Vector2(420f, 420f));

            Text title = UIFactory.CreateText(c, "Title", "Game Over", 104, Brown);
            UIFactory.Place(title.rectTransform, center, new Vector2(0f, 365f), new Vector2(800f, 140f));

            goScoreText = UIFactory.CreateText(c, "Score", "0", 170, Pink);
            UIFactory.Place(goScoreText.rectTransform, center, new Vector2(0f, 205f), new Vector2(800f, 200f));
            goScoreText.gameObject.AddComponent<Shadow>().effectColor = new Color(0.29f, 0.18f, 0.13f, 0.25f);

            // "New best!" ribbon, slightly tilted
            Image ribbon = UIFactory.CreatePill(c, "NewBest", Pink, Vector2.zero, 48f, 8f);
            RectTransform ribbonRoot = (RectTransform)ribbon.transform.parent;
            UIFactory.Place(ribbonRoot, center, new Vector2(0f, 75f), new Vector2(360f, 96f));
            ribbonRoot.localRotation = Quaternion.Euler(0f, 0f, 4f);
            Text ribbonText = UIFactory.CreateText(ribbonRoot, "Label", "New best!", 52, Color.white);
            UIFactory.Place(ribbonText.rectTransform, center, new Vector2(0f, 2f), new Vector2(360f, 96f));
            goNewBest = ribbonRoot.gameObject;

            // Best score row: "Best" on the left, the value on the right
            Image row = UIFactory.CreatePill(c, "BestRow", Color.white, Vector2.zero, 50f, 0f);
            RectTransform rowRoot = (RectTransform)row.transform.parent;
            UIFactory.Place(rowRoot, center, new Vector2(0f, -60f), new Vector2(700f, 110f));
            Text bestLabel = UIFactory.CreateText(rowRoot, "Label", "Best", 52, BrownLight, TextAnchor.MiddleLeft);
            UIFactory.Place(bestLabel.rectTransform, new Vector2(0f, 0.5f), new Vector2(50f, 2f), new Vector2(300f, 100f));
            goBestText = UIFactory.CreateText(rowRoot, "Value", "0", 56, Brown, TextAnchor.MiddleRight);
            UIFactory.Place(goBestText.rectTransform, new Vector2(1f, 0.5f), new Vector2(-50f, 2f), new Vector2(300f, 100f));
            Text rank = LeaderboardPanel.CreateRankLine(rowRoot); // "Rank #12", filled in by the online leaderboard
            UIFactory.Place(rank.rectTransform, center, new Vector2(0f, 2f), new Vector2(260f, 100f));

            Button retry = UIFactory.CreatePillButton(c, "RetryButton", "Retry", new Vector2(640f, 170f), Pink, 80, OnRetryClicked, GameArt.Get("ui_retry"));
            UIFactory.Place((RectTransform)retry.transform, center, new Vector2(0f, -240f), new Vector2(640f, 170f));

            Button menu = UIFactory.CreatePillButton(c, "MenuButton", "Menu", new Vector2(460f, 130f), Teal, 60, OnMenuClicked);
            UIFactory.Place((RectTransform)menu.transform, center, new Vector2(0f, -410f), new Vector2(460f, 130f));
        }

        /// <summary>
        /// Upgrade picker (approved design "A"): "Pick an upgrade", "Tap a card", and 3 cards side by side.
        /// Each card: round colored badge with the icon (CardArt), name, level dots, what it does,
        /// and a NEW tag when the card has not been picked yet this run. Cards pop in one after another.
        /// It opens every Upgrades.PickEveryHeight climbed, pausing the game; picking a card resumes the same run.
        /// </summary>
        private void BuildUpgradePicker(Transform canvas)
        {
            Image overlay = UIFactory.CreatePanel(canvas, "UpgradePanel", DimOverlay);
            upgradePanel = overlay.gameObject;
            Vector2 center = new Vector2(0.5f, 0.5f);
            Vector2 top = new Vector2(0.5f, 1f);

            Text title = UIFactory.CreateText(overlay.transform, "Title", "Pick an upgrade", 92, Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Place(title.rectTransform, center, new Vector2(0f, 440f), new Vector2(1000f, 130f));
            Shadow titleShadow = title.gameObject.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(0f, 0f, 0f, 0.25f);
            titleShadow.effectDistance = new Vector2(0f, -6f);

            Text hint = UIFactory.CreateText(overlay.transform, "Hint", "Tap a card", 40, new Color(1f, 0.96f, 0.88f, 0.85f));
            UIFactory.Place(hint.rectTransform, center, new Vector2(0f, 360f), new Vector2(1000f, 60f));

            cardRow = UIFactory.CreateRect(overlay.transform, "CardRow");
            UIFactory.Place(cardRow, center, Vector2.zero, new Vector2(CardSpacing * (CardCount - 1) + CardSize.x, CardSize.y + 200f));

            cards = new CardView[CardCount];
            for (int i = 0; i < CardCount; i++)
            {
                int index = i; // captured by the click callback
                var view = new CardView();
                Vector2 pos = new Vector2((i - 1) * CardSpacing, CardY);

                // Drop shadow under the card (a sibling, so it draws behind the card).
                view.Shadow = UIFactory.CreateImage(cardRow, "Card" + i + "Shadow", CardShadow, Vector2.zero);
                view.Shadow.sprite = CardArt.Rounded;
                view.Shadow.type = Image.Type.Sliced;
                UIFactory.Place(view.Shadow.rectTransform, center, pos + new Vector2(0f, -16f), CardSize);

                Button card = UIFactory.CreateButton(cardRow, "Card" + i, "", CardSize, Cream, Brown, 40, () => OnCardPicked(index));
                UIFactory.Place((RectTransform)card.transform, center, pos, CardSize);
                Image face = card.GetComponent<Image>();
                face.sprite = CardArt.Rounded;
                face.type = Image.Type.Sliced;
                Destroy(card.GetComponentInChildren<Text>().gameObject); // the factory's centered label is not used
                view.Button = card;
                view.Group = card.gameObject.AddComponent<CanvasGroup>();
                Transform c = card.transform;

                view.Badge = UIFactory.CreateImage(c, "Badge", Color.white, Vector2.zero);
                view.Badge.sprite = CardArt.Circle;
                UIFactory.Place(view.Badge.rectTransform, top, new Vector2(0f, -40f), new Vector2(BadgeSize, BadgeSize));

                view.Icon = UIFactory.CreateImage(view.Badge.transform, "Icon", Color.white, Vector2.zero);
                view.Icon.preserveAspect = true;
                UIFactory.Place(view.Icon.rectTransform, center, Vector2.zero, new Vector2(BadgeSize * 0.82f, BadgeSize * 0.82f));

                view.Name = UIFactory.CreateText(c, "Name", "", 46, Brown, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIFactory.Place(view.Name.rectTransform, top, new Vector2(0f, -310f), new Vector2(CardSize.x - 30f, 110f));
                view.Name.lineSpacing = 0.9f;

                view.Dots = new Image[MaxDots];
                view.DotRings = new Image[MaxDots];
                for (int d = 0; d < MaxDots; d++)
                {
                    view.DotRings[d] = UIFactory.CreateImage(c, "DotRing" + d, DotRing, Vector2.zero);
                    view.DotRings[d].sprite = CardArt.Circle;
                    view.Dots[d] = UIFactory.CreateImage(c, "Dot" + d, DotOff, Vector2.zero);
                    view.Dots[d].sprite = CardArt.Circle;
                }

                view.Desc = UIFactory.CreateText(c, "Desc", "", 34, BrownLight, TextAnchor.UpperCenter);
                UIFactory.Place(view.Desc.rectTransform, top, new Vector2(0f, -470f), new Vector2(CardSize.x - 40f, 165f));
                view.Desc.lineSpacing = 0.95f;

                view.NewTag = UIFactory.CreateImage(c, "NewTag", Pink, Vector2.zero);
                view.NewTag.sprite = CardArt.Rounded;
                view.NewTag.type = Image.Type.Sliced;
                UIFactory.Place(view.NewTag.rectTransform, new Vector2(1f, 1f), new Vector2(18f, 24f), new Vector2(124f, 58f));
                Text newText = UIFactory.CreateText(view.NewTag.transform, "Label", "NEW", 32, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIFactory.Stretch(newText.rectTransform);

                cards[i] = view;
            }
        }

        /// <summary>Rolls up to 3 cards and fills the card views. Returns false when every card is maxed (no picker then).</summary>
        private bool ShowUpgradeChoices()
        {
            cardChoices = Upgrades.RollChoices(CardCount).ToArray();
            int shown = cardChoices.Length;
            for (int i = 0; i < CardCount; i++)
            {
                CardView view = cards[i];
                bool used = i < shown;
                view.Button.gameObject.SetActive(used);
                view.Shadow.gameObject.SetActive(used);
                if (!used) continue;

                // Center the row when fewer than 3 cards are left.
                Vector2 pos = new Vector2((i - (shown - 1) * 0.5f) * CardSpacing, CardY);
                ((RectTransform)view.Button.transform).anchoredPosition = pos;
                view.Shadow.rectTransform.anchoredPosition = pos + new Vector2(0f, -16f);

                UpgradeCard card = Upgrades.Get(cardChoices[i]);
                int owned = Upgrades.Level(card.Type);
                int next = owned + 1;

                view.Badge.color = CardArt.BadgeColor(card.Type);
                view.Icon.sprite = CardArt.Icon(card.Type);
                view.Name.text = card.Title;
                view.Desc.text = card.Describe(next);
                view.NewTag.gameObject.SetActive(owned == 0);
                LayoutDots(view, card.MaxLevel > 1 ? card.MaxLevel : 0, owned);
            }

            FitCardRow();
            if (popRoutine != null) StopCoroutine(popRoutine);
            popRoutine = StartCoroutine(PopCards(shown));
            return shown > 0;
        }

        /// <summary>One dot per level, centered: owned = pink, the level you are about to get = pink with a halo, rest = beige.</summary>
        private static void LayoutDots(CardView view, int count, int owned)
        {
            float startX = -(count - 1) * DotGap * 0.5f;
            Vector2 top = new Vector2(0.5f, 1f);
            for (int d = 0; d < MaxDots; d++)
            {
                bool used = d < count;
                view.Dots[d].gameObject.SetActive(used);
                view.DotRings[d].gameObject.SetActive(used && d == owned);
                if (!used) continue;

                Vector2 pos = new Vector2(startX + d * DotGap, -395f);
                UIFactory.Place(view.Dots[d].rectTransform, top, pos, new Vector2(DotSize, DotSize));
                UIFactory.Place(view.DotRings[d].rectTransform, top, pos + new Vector2(0f, 9f), new Vector2(DotSize + 18f, DotSize + 18f));
                view.Dots[d].color = d <= owned ? Pink : DotOff;
            }
        }

        /// <summary>Cards pop in one after another: scale 0.55 → 1 with a small overshoot, fading in (unscaled time).</summary>
        private IEnumerator PopCards(int shown)
        {
            const float duration = 0.38f, stagger = 0.08f;
            for (int i = 0; i < shown; i++)
            {
                cards[i].Button.transform.localScale = Vector3.one * 0.55f;
                cards[i].Group.alpha = 0f;
            }

            float t = 0f;
            float total = duration + stagger * (shown - 1);
            while (t < total)
            {
                t += Time.unscaledDeltaTime;
                for (int i = 0; i < shown; i++)
                {
                    float k = Mathf.Clamp01((t - i * stagger) / duration);
                    float s = Mathf.LerpUnclamped(0.55f, 1f, EaseOutBack(k));
                    cards[i].Button.transform.localScale = new Vector3(s, s, 1f);
                    cards[i].Group.alpha = k;
                    cards[i].Shadow.color = new Color(CardShadow.r, CardShadow.g, CardShadow.b, CardShadow.a * k);
                }
                yield return null;
            }
            popRoutine = null;
        }

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        /// <summary>
        /// Narrow phones (e.g. iPhone 13, 19.5:9) are less than 1080 canvas units wide, so the 3 cards would be cut
        /// at the edges. Scale the row down until it fits with a small margin.
        /// </summary>
        private void FitCardRow()
        {
            float canvasWidth = ((RectTransform)cardRow.parent).rect.width;
            float needed = CardSpacing * (CardCount - 1) + CardSize.x + 60f;
            float scale = canvasWidth > 0f ? Mathf.Min(1f, canvasWidth / needed) : 1f;
            cardRow.localScale = new Vector3(scale, scale, 1f);
        }

        /// <summary>While Playing: every PickEveryHeight climbed, pause the game and open the picker.</summary>
        private void Update()
        {
            // Menu cat bobs gently (real time, so it also moves while paused).
            if (menuCat != null && menuPanel.activeSelf)
                menuCat.anchoredPosition = new Vector2(0f, 120f + Mathf.Sin(Time.unscaledTime * 3.5f) * 18f);

            FitHearts();

            if (pickerOpen || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;
            if (player == null) player = FindAnyObjectByType<MeoShip.Player.PlayerController>();
            if (player == null || player.IsDead || player.HighestY < nextPickHeight) return; // no cards for a dead cat

            nextPickHeight += Upgrades.PickEveryHeight;
            if (!ShowUpgradeChoices()) return; // every card maxed: nothing to offer

            pickerOpen = true;
            Time.timeScale = 0f;
            upgradePanel.SetActive(true);
        }

        /// <summary>A card was tapped: apply it right away and resume the same run.</summary>
        private void OnCardPicked(int index)
        {
            if (!pickerOpen || index >= cardChoices.Length) return;
            Upgrades.Pick(cardChoices[index]);
            cardChoices = new UpgradeType[0];
            upgradePanel.SetActive(false);
            pickerOpen = false;
            Time.timeScale = 1f;
        }

        // =====================================================================
        //  Event handlers
        // =====================================================================

        private void OnGameStateChanged(GameState state)
        {
            ShowPanelFor(state);

            switch (state)
            {
                case GameState.Menu:
                    RefreshMenuBest();
                    break;

                case GameState.Playing:
                    // Remember the best BEFORE this run, so Game Over can tell if it was beaten.
                    bestAtRunStart = GetBestScore();
                    lastScore = 0;
                    scoreText.text = "0";
                    bobaText.text = "0";
                    SetHearts(3 + Upgrades.ExtraHearts, 3 + Upgrades.ExtraHearts);
                    break;

                case GameState.GameOver:
                    int score = scoreManager != null ? scoreManager.Score : lastScore;
                    bool newBest = score > bestAtRunStart;
                    goScoreText.text = score.ToString();
                    goBestText.text = Mathf.Max(score, bestAtRunStart).ToString();
                    goNewBest.SetActive(newBest);
                    break;
            }
        }

        /// <summary>Updates hearts; flashes the HP box when HP went down.</summary>
        private void OnHealthChanged(int currentHp, int maxHp)
        {
            bool damaged = lastHp >= 0 ? currentHp < lastHp : currentHp < maxHp;
            lastHp = currentHp;
            SetHearts(currentHp, maxHp);

            if (damaged)
            {
                if (flashRoutine != null) StopCoroutine(flashRoutine);
                flashRoutine = StartCoroutine(FlashHp());
            }
        }

        private void OnScoreChanged(int score)
        {
            lastScore = score;
            scoreText.text = score.ToString();
            if (scoreManager != null) bobaText.text = scoreManager.BobaCount.ToString();
        }

        /// <summary>Boba picked: punch the score text (scale up then back).</summary>
        private void OnCollectiblePicked(int value)
        {
            if (punchRoutine != null) StopCoroutine(punchRoutine);
            punchRoutine = StartCoroutine(Punch(scoreText.rectTransform));
        }

        // =====================================================================
        //  Buttons
        // =====================================================================

        private void OnPlayClicked()
        {
            if (GameManager.Instance != null) GameManager.Instance.StartGame();
        }

        private void OnRetryClicked()
        {
            if (GameManager.Instance != null) GameManager.Instance.Restart();
        }

        private void OnMenuClicked()
        {
            if (GameManager.Instance != null) GameManager.Instance.BackToMenu();
        }

        private void OnMuteClicked()
        {
            if (audioManager == null) audioManager = FindAnyObjectByType<AudioManager>();
            if (audioManager == null) return;
            audioManager.SetMuted(!audioManager.IsMuted);
            RefreshMuteLabel();
        }

        // =====================================================================
        //  Helpers
        // =====================================================================

        private void ShowPanelFor(GameState state)
        {
            menuPanel.SetActive(state == GameState.Menu);
            hudPanel.SetActive(state == GameState.Playing || state == GameState.GameOver); // HUD stays visible behind the Game Over card
            gameOverPanel.SetActive(state == GameState.GameOver);
            upgradePanel.SetActive(false);
        }

        /// <summary>Shows maxHp hearts (the rest are hidden); lost hearts turn grey and faded.</summary>
        private void SetHearts(int currentHp, int maxHp)
        {
            bool art = hearts.Length > 0 && hearts[0].sprite != null;
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].gameObject.SetActive(i < maxHp);
                bool full = i < currentHp;
                hearts[i].color = art ? (full ? Color.white : HeartLost) : (full ? HeartFull : HeartEmpty);
            }
            float width = HeartsWidth(Mathf.Clamp(maxHp, 1, hearts.Length));
            hpRoot.sizeDelta = new Vector2(width, HudPillHeight);
            FitHearts();
        }

        /// <summary>Checked every frame: right after a Retry the canvas does not know its real size yet.</summary>
        private void FitHearts()
        {
            // With 4–5 hearts on a narrow phone the pill would run into the score pill (300 wide, centered):
            // shrink it to fit the space left of the score.
            float half = ((RectTransform)hpRoot.parent).rect.width * 0.5f;
            float room = half - 150f - 20f - HpBoxPosition.x;
            float scale = room > 0f ? Mathf.Min(1f, room / hpRoot.sizeDelta.x) : 1f;
            if (!Mathf.Approximately(hpRoot.localScale.x, scale)) hpRoot.localScale = new Vector3(scale, scale, 1f);
        }

        private int GetBestScore()
        {
            return scoreManager != null ? scoreManager.BestScore : PlayerPrefs.GetInt("best_score", 0);
        }

        private void RefreshMenuBest()
        {
            if (menuBestText != null) menuBestText.text = "Best " + GetBestScore();
        }

        private void RefreshMuteLabel()
        {
            if (muteIcon == null) return;
            bool muted = audioManager != null ? audioManager.IsMuted : PlayerPrefs.GetInt("muted", 0) == 1;
            muteIcon.sprite = GameArt.Get(muted ? "ui_sound_off" : "ui_sound_on");
        }

        /// <summary>Damage feedback: the HP box blinks red/cream and shakes a little (unscaled time).</summary>
        private IEnumerator FlashHp()
        {
            RectTransform rt = hpRoot;
            Vector2 basePos = HpBoxPosition; // fixed rest position, safe even if a previous flash was interrupted
            Color flashColor = new Color(1f, 0.45f, 0.45f, 1f);

            for (int i = 0; i < 4; i++)
            {
                hpBox.color = flashColor;
                rt.anchoredPosition = basePos + new Vector2(i % 2 == 0 ? 12f : -12f, 0f);
                yield return new WaitForSecondsRealtime(0.07f);
                hpBox.color = Cream;
                rt.anchoredPosition = basePos;
                yield return new WaitForSecondsRealtime(0.07f);
            }
            flashRoutine = null;
        }

        /// <summary>Scale "punch": 1 → 1.35 → 1 over ~0.25 s, using a sine curve.</summary>
        private IEnumerator Punch(RectTransform target)
        {
            const float duration = 0.25f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float s = 1f + 0.35f * Mathf.Sin(Mathf.Clamp01(t / duration) * Mathf.PI);
                target.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            target.localScale = Vector3.one;
            punchRoutine = null;
        }
    }
}
