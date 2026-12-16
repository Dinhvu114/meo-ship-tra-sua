using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using MeoShip.Core;
using MeoShip.Audio;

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
        private static readonly Color DimOverlay = new Color(0.20f, 0.12f, 0.08f, 0.55f);

        private static int HeartCount => Upgrades.MaxHearts; // 3 + Extra Heart levels
        private const int CardCount = 3;
        private static readonly Vector2 HpBoxPosition = new Vector2(30f, -30f);

        // ---- Panels ----
        private GameObject menuPanel;
        private GameObject hudPanel;
        private GameObject gameOverPanel;
        private GameObject upgradePanel;

        // ---- Menu widgets ----
        private Text menuBestText;
        private Text muteLabel;

        // ---- HUD widgets ----
        private Image hpBox;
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

        private static readonly Vector2 CardSize = new Vector2(336f, 600f);
        private const float CardSpacing = 366f;
        private const float CardY = -30f;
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
        private Text goNewBestText;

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

        /// <summary>Main menu: title, subtitle, Play button, best score, mute toggle.</summary>
        private void BuildMenu(Transform canvas)
        {
            Image bg = UIFactory.CreatePanel(canvas, "MenuPanel", CreamSoft);
            menuPanel = bg.gameObject;
            Transform p = bg.transform;
            Vector2 center = new Vector2(0.5f, 0.5f);

            Text title = UIFactory.CreateText(p, "Title", "Mèo Ship Trà Sữa", 110, Brown, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Place(title.rectTransform, center, new Vector2(0f, 480f), new Vector2(1000f, 300f));

            Text subtitle = UIFactory.CreateText(p, "Subtitle", "Tap left/right to steer", 52, BrownLight);
            UIFactory.Place(subtitle.rectTransform, center, new Vector2(0f, 280f), new Vector2(1000f, 80f));

            Button play = UIFactory.CreateButton(p, "PlayButton", "PLAY", new Vector2(560f, 180f), Pink, Color.white, 80, OnPlayClicked);
            UIFactory.Place((RectTransform)play.transform, center, new Vector2(0f, 20f), new Vector2(560f, 180f));

            menuBestText = UIFactory.CreateText(p, "BestText", "Best: 0", 56, Brown);
            UIFactory.Place(menuBestText.rectTransform, center, new Vector2(0f, -190f), new Vector2(900f, 80f));

            Button mute = UIFactory.CreateButton(p, "MuteButton", "Sound: ON", new Vector2(460f, 130f), Teal, Color.white, 52, OnMuteClicked);
            UIFactory.Place((RectTransform)mute.transform, center, new Vector2(0f, -380f), new Vector2(460f, 130f));
            muteLabel = mute.GetComponentInChildren<Text>();
        }

        /// <summary>
        /// In-game HUD inside a safe-area rect: HP hearts (top-left), score (top-right), boba count under the score.
        /// Every box has a cream background so it stays readable over the game.
        /// </summary>
        private void BuildHud(Transform canvas)
        {
            RectTransform hudRoot = UIFactory.CreateRect(canvas, "HUD");
            hudPanel = hudRoot.gameObject;

            RectTransform safe = UIFactory.CreateRect(hudRoot, "SafeArea");
            safe.gameObject.AddComponent<SafeAreaFitter>();

            Vector2 topLeft = new Vector2(0f, 1f);
            Vector2 topRight = new Vector2(1f, 1f);

            // --- HP box with 3 heart blocks ---
            hpBox = UIFactory.CreateImage(safe, "HpBox", CreamSoft, Vector2.zero);
            UIFactory.Place(hpBox.rectTransform, topLeft, HpBoxPosition, new Vector2(140f + HeartCount * 100f, 130f));

            Text hpLabel = UIFactory.CreateText(hpBox.transform, "HpLabel", "HP", 54, Brown, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Place(hpLabel.rectTransform, new Vector2(0f, 0.5f), new Vector2(15f, 0f), new Vector2(100f, 80f));

            hearts = new Image[HeartCount];
            for (int i = 0; i < HeartCount; i++)
            {
                Image heart = UIFactory.CreateImage(hpBox.transform, "Heart" + i, HeartFull, Vector2.zero);
                UIFactory.Place(heart.rectTransform, new Vector2(0f, 0.5f), new Vector2(125f + i * 100f, 0f), new Vector2(85f, 85f));
                Outline outline = heart.gameObject.AddComponent<Outline>();
                outline.effectColor = Brown;
                outline.effectDistance = new Vector2(4f, -4f);
                hearts[i] = heart;
            }

            // --- Score box (top-right) ---
            Image scoreBox = UIFactory.CreateImage(safe, "ScoreBox", CreamSoft, Vector2.zero);
            UIFactory.Place(scoreBox.rectTransform, topRight, new Vector2(-30f, -30f), new Vector2(440f, 130f));

            scoreText = UIFactory.CreateText(scoreBox.transform, "ScoreText", "0", 72, Brown, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Stretch(scoreText.rectTransform);

            // --- Boba box (under the score) ---
            Image bobaBox = UIFactory.CreateImage(safe, "BobaBox", CreamSoft, Vector2.zero);
            UIFactory.Place(bobaBox.rectTransform, topRight, new Vector2(-30f, -175f), new Vector2(320f, 90f));

            bobaText = UIFactory.CreateText(bobaBox.transform, "BobaText", "Boba x 0", 46, Brown);
            UIFactory.Stretch(bobaText.rectTransform);
        }

        /// <summary>Game over: dimmed background + cream card with score, best, "New best!", Retry and Menu.</summary>
        private void BuildGameOver(Transform canvas)
        {
            Image overlay = UIFactory.CreatePanel(canvas, "GameOverPanel", DimOverlay);
            gameOverPanel = overlay.gameObject;
            Vector2 center = new Vector2(0.5f, 0.5f);

            Image card = UIFactory.CreateImage(overlay.transform, "Card", Cream, Vector2.zero);
            card.raycastTarget = true;
            UIFactory.Place(card.rectTransform, center, Vector2.zero, new Vector2(860f, 1120f));
            Transform c = card.transform;

            Text title = UIFactory.CreateText(c, "Title", "Game Over", 110, Brown, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Place(title.rectTransform, center, new Vector2(0f, 400f), new Vector2(800f, 160f));

            goScoreText = UIFactory.CreateText(c, "Score", "Score: 0", 68, Brown, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Place(goScoreText.rectTransform, center, new Vector2(0f, 220f), new Vector2(800f, 100f));

            goBestText = UIFactory.CreateText(c, "Best", "Best: 0", 56, BrownLight);
            UIFactory.Place(goBestText.rectTransform, center, new Vector2(0f, 110f), new Vector2(800f, 90f));

            goNewBestText = UIFactory.CreateText(c, "NewBest", "New best!", 64, Pink, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Place(goNewBestText.rectTransform, center, new Vector2(0f, 0f), new Vector2(800f, 90f));

            Button retry = UIFactory.CreateButton(c, "RetryButton", "Retry", new Vector2(520f, 160f), Pink, Color.white, 70, OnRetryClicked);
            UIFactory.Place((RectTransform)retry.transform, center, new Vector2(0f, -200f), new Vector2(520f, 160f));

            Button menu = UIFactory.CreateButton(c, "MenuButton", "Menu", new Vector2(520f, 140f), Teal, Color.white, 62, OnMenuClicked);
            UIFactory.Place((RectTransform)menu.transform, center, new Vector2(0f, -390f), new Vector2(520f, 140f));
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
                UIFactory.Place(view.Desc.rectTransform, top, new Vector2(0f, -470f), new Vector2(CardSize.x - 40f, 150f));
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
            if (pickerOpen || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;
            if (player == null) player = FindAnyObjectByType<MeoShip.Player.PlayerController>();
            if (player == null || player.HighestY < nextPickHeight) return;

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
                    bobaText.text = "Boba x 0";
                    SetHearts(3 + Upgrades.ExtraHearts, 3 + Upgrades.ExtraHearts);
                    break;

                case GameState.GameOver:
                    int score = scoreManager != null ? scoreManager.Score : lastScore;
                    bool newBest = score > bestAtRunStart;
                    goScoreText.text = "Score: " + score;
                    goBestText.text = "Best: " + Mathf.Max(score, bestAtRunStart);
                    goNewBestText.gameObject.SetActive(newBest);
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
            if (scoreManager != null) bobaText.text = "Boba x " + scoreManager.BobaCount;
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

        /// <summary>Shows maxHp hearts (the rest are hidden) and fills the first currentHp of them.</summary>
        private void SetHearts(int currentHp, int maxHp)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].gameObject.SetActive(i < maxHp);
                hearts[i].color = i < currentHp ? HeartFull : HeartEmpty;
            }
            hpBox.rectTransform.sizeDelta = new Vector2(140f + Mathf.Min(maxHp, hearts.Length) * 100f, 130f);
        }

        private int GetBestScore()
        {
            return scoreManager != null ? scoreManager.BestScore : PlayerPrefs.GetInt("best_score", 0);
        }

        private void RefreshMenuBest()
        {
            if (menuBestText != null) menuBestText.text = "Best: " + GetBestScore();
        }

        private void RefreshMuteLabel()
        {
            if (muteLabel == null) return;
            bool muted = audioManager != null ? audioManager.IsMuted : PlayerPrefs.GetInt("muted", 0) == 1;
            muteLabel.text = muted ? "Sound: OFF" : "Sound: ON";
        }

        /// <summary>Damage feedback: the HP box blinks red/cream and shakes a little (unscaled time).</summary>
        private IEnumerator FlashHp()
        {
            RectTransform rt = hpBox.rectTransform;
            Vector2 basePos = HpBoxPosition; // fixed rest position, safe even if a previous flash was interrupted
            Color flashColor = new Color(1f, 0.45f, 0.45f, 1f);

            for (int i = 0; i < 4; i++)
            {
                hpBox.color = flashColor;
                rt.anchoredPosition = basePos + new Vector2(i % 2 == 0 ? 12f : -12f, 0f);
                yield return new WaitForSecondsRealtime(0.07f);
                hpBox.color = CreamSoft;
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
