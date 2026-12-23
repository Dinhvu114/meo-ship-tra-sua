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
        private static int HeartCount => Upgrades.MaxHearts; // 3 + Extra Heart levels
        private const int CardCount = 3;

        // Hearts of the HUD, canvas units inside the safe area.
        private static readonly Vector2 HeartsPosition = new Vector2(33f, -58f); // left edge and middle of the row
        private const float HeartSize = 75f, HeartStep = 73f, HeartsToScore = 20f;

        // Size of an upgrade card and its place on the PhoneStage, in points.
        private const float CardWidth = 116f, CardHeight = 225f, CardStep = 126.5f, CardTop = 327.5f, CardTurn = 1.6f;
        private const int MaxPearls = 3;
        private const float PearlStep = 15f;

        // ---- Panels ----
        private GameObject menuPanel;
        private GameObject hudPanel;
        private GameObject gameOverPanel;
        private GameObject upgradePanel;

        // ---- Menu widgets ----
        private Text menuBestText;
        private Image muteIcon;
        private RectTransform menuCat;     // bobs up and down on the menu
        private Vector2 menuCatHome;

        // ---- HUD widgets ----
        private RectTransform heartRow;    // shakes and blinks when hit, shrinks when it does not fit next to the score
        private CanvasGroup heartGroup;
        private Image[] hearts;
        private Text scoreText;
        private Text bobaText;

        // ---- Upgrade card widgets ----
        private sealed class CardView
        {
            public Button Button;
            public CanvasGroup Group;
            public Image Window, Icon, NewTag;
            public Image[] Pearls;
            public Text Name, Desc;
        }

        private CardView[] cards;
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
        /// Main menu (approved design "Phố Việt"): the tea shop with the name of the game on its sign, the cat at the
        /// counter, PLAY, the best score on a paper tag, and two small buttons on top (leaderboard, sound).
        /// </summary>
        private void BuildMenu(Transform canvas)
        {
            RectTransform root = UIFactory.CreateRect(canvas, "MenuPanel");
            menuPanel = root.gameObject;

            // The street behind the shop, standing on the bottom edge of the screen, with a thin haze over it.
            Image street = UIFactory.CreatePanel(root, "Street", Color.white);
            street.sprite = GameArt.Get("bg_street");
            street.rectTransform.pivot = new Vector2(0.5f, 0f);
            var fit = street.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = street.sprite != null ? street.sprite.rect.width / street.sprite.rect.height : 0.5f;
            UIFactory.CreatePanel(root, "Haze", new Color(0.66f, 0.86f, 0.84f, 0.4f)); // also blocks clicks to anything behind the menu

            Transform shop = PhoneStage.Create(root, "Shop", 50f, 712f, true).transform;
            PhoneStage.Picture(shop, "Ground", "menu_ground", -1000f, 724f, 2390f, 120f); // for screens wider than a phone
            PhoneStage.Picture(shop, "Front", "menu_shop", 0f, 0f, 390f, 844f);
            PhoneStage.Picture(shop, "Sign", "menu_sign", 30f, 64f, 332f, 224f);
            menuCat = PhoneStage.Picture(shop, "Cat", "menu_cat", 94f, 310.8f, 215.6f, 274.4f, 3f).rectTransform;
            menuCatHome = menuCat.anchoredPosition;

            Button play = UIFactory.CreatePillButton(shop, "PlayButton", "PLAY", Vector2.zero, UIFactory.Pink, 105, OnPlayClicked);
            PhoneStage.Put((RectTransform)play.transform, 86f, 572f, 218f, 64f);

            Image tag = PhoneStage.Picture(shop, "BestTag", "menu_tag", 124f, 660f, 152f, 44f, 1.5f);
            menuBestText = UIFactory.CreateTitle(tag.transform, "BestText", "Best 0", 53, UIFactory.Ink);
            PhoneStage.PutText(menuBestText, 85f, 27.6f, 92f);
            ShrinkToFit(menuBestText, 30);

            // 44 points: the smallest size that is easy to tap. High enough to stay clear of the sign, low enough for the notch.
            Button board = LeaderboardPanel.CreateOpenButton(shop);
            PhoneStage.Put((RectTransform)board.transform, 20f, 58f, 44f, 44f);
            Button mute = UIFactory.CreatePillButton(shop, "MuteButton", "", Vector2.zero, UIFactory.Cream, 70, OnMuteClicked);
            PhoneStage.Put((RectTransform)mute.transform, 326f, 58f, 44f, 44f);
            muteIcon = UIFactory.CreateImage(mute.transform.Find("Face"), "Icon", Color.white, Vector2.zero);
            UIFactory.Place(muteIcon.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80f, 80f));
        }

        /// <summary>
        /// In-game HUD (approved design) inside the safe area, without boxes so the picture stays free:
        /// hearts (top-left), the score (top-center), a cup and the number of cups (top-right).
        /// </summary>
        private void BuildHud(Transform canvas)
        {
            RectTransform hudRoot = UIFactory.CreateRect(canvas, "HUD");
            hudPanel = hudRoot.gameObject;

            RectTransform safe = UIFactory.CreateRect(hudRoot, "SafeArea");
            safe.gameObject.AddComponent<SafeAreaFitter>();
            Vector2 top = new Vector2(0.5f, 1f), topRight = new Vector2(1f, 1f), center = new Vector2(0.5f, 0.5f);

            heartRow = UIFactory.CreateRect(safe, "Hearts");
            UIFactory.Place(heartRow, new Vector2(0f, 1f), HeartsPosition, new Vector2(HeartsWidth(3), HeartSize));
            heartRow.pivot = new Vector2(0f, 0.5f);
            heartGroup = heartRow.gameObject.AddComponent<CanvasGroup>();
            hearts = new Image[HeartCount];
            for (int i = 0; i < HeartCount; i++)
            {
                hearts[i] = UIFactory.CreateImage(heartRow, "Heart" + i, Color.white, Vector2.zero);
                UIFactory.Place(hearts[i].rectTransform, new Vector2(0f, 0.5f), new Vector2(i * HeartStep, 0f), new Vector2(HeartSize, HeartSize));
            }

            scoreText = UIFactory.CreateTitle(safe, "ScoreText", "0", 115, Color.white, 8.8f);
            UIFactory.Place(scoreText.rectTransform, top, new Vector2(0f, -50f), new Vector2(400f, 160f));
            scoreText.rectTransform.pivot = center; // grows from its middle when a cup is picked

            Image cup = UIFactory.CreateImage(safe, "Cup", Color.white, Vector2.zero);
            cup.sprite = GameArt.Get("boba");
            UIFactory.Place(cup.rectTransform, topRight, new Vector2(-172f, -59f), new Vector2(58f, 103f));
            cup.rectTransform.pivot = center;
            cup.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 6f);
            bobaText = UIFactory.CreateTitle(safe, "BobaText", "0", 75, Color.white, 7.5f, TextAnchor.MiddleLeft);
            UIFactory.Place(bobaText.rectTransform, topRight, new Vector2(-15f, -7f), new Vector2(110f, 105f));
            ShrinkToFit(bobaText, 40);
        }

        /// <summary>Width of the hearts row for a number of hearts.</summary>
        private static float HeartsWidth(int count) => (count - 1) * HeartStep + HeartSize;

        /// <summary>One line of text that gets smaller instead of running out of its box (4270 → 42700).</summary>
        private static void ShrinkToFit(Text text, int smallest)
        {
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = smallest;
            text.resizeTextMaxSize = text.fontSize;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
        }

        /// <summary>
        /// Game over (approved design): the light box of the shop hangs from two ropes over the dimmed game. The dizzy
        /// cat sits on it, next to its spilled cup. In the box: the score, a stamp for a new best, the best score, the
        /// rank, RETRY and MENU.
        /// </summary>
        private void BuildGameOver(Transform canvas)
        {
            Image overlay = UIFactory.CreatePanel(canvas, "GameOverPanel", UIFactory.DimOverlay);
            gameOverPanel = overlay.gameObject;
            Transform stage = PhoneStage.Create(overlay.transform, "Stage", 40f, 690f, false).transform;

            foreach (float x in new[] { 75f, 309f })
            {
                Image rope = PhoneStage.Picture(stage, "Rope", "over_rope", x, -240f, 6f, 505f); // starts above every screen
                rope.type = Image.Type.Tiled;
                rope.pixelsPerUnitMultiplier = 1.6f; // one piece of rope is 10 points long
            }
            PhoneStage.Picture(stage, "Box", "over_box", 31f, 210f, 336f, 480f);
            PhoneStage.Picture(stage, "Cat", "over_cat", 76f, 46.3f, 206.8f, 263.2f);
            PhoneStage.Picture(stage, "Star0", "ui_star", 90.7f, 76.7f, 18.5f, 18.5f);
            PhoneStage.Picture(stage, "Star1", "ui_star", 232f, 67f, 22f, 22f);
            PhoneStage.Picture(stage, "Star2", "ui_star", 170f, 49f, 16.2f, 16.2f); // below the Dynamic Island

            Text title = UIFactory.CreateTitle(stage, "Title", "Game Over", 95, UIFactory.Cream, 6.3f);
            PhoneStage.PutText(title, 195f, 313f, 298f);
            goScoreText = UIFactory.CreateTitle(stage, "Score", "0", 221, UIFactory.Ink);
            PhoneStage.PutText(goScoreText, 195f, 414f, 280f);
            ShrinkToFit(goScoreText, 100);

            RectTransform best = UIFactory.CreateRect(stage, "BestRow");
            PhoneStage.Put(best, 60f, 428f, 270f, 34f);
            goBestText = UIFactory.CreateIconRow(best, GameArt.Get("ui_trophy"), 73f, "Best 0", 53, UIFactory.BrownLight);
            PhoneStage.PutText(LeaderboardPanel.CreateRankLine(stage), 195f, 477f, 270f); // "Rank #12", filled in by the online leaderboard

            goNewBest = PhoneStage.Picture(stage, "NewBest", "over_stamp", 273f, 326.5f, 104f, 40f, -12f).gameObject;

            Button retry = UIFactory.CreatePillButton(stage, "RetryButton", "Retry", Vector2.zero, UIFactory.Pink, 95, OnRetryClicked, GameArt.Get("ui_retry"));
            PhoneStage.Put((RectTransform)retry.transform, 68f, 496f, 254f, 68f);
            Button menu = UIFactory.CreatePillButton(stage, "MenuButton", "Menu", Vector2.zero, UIFactory.Butter, 65, OnMenuClicked);
            PhoneStage.Put((RectTransform)menu.transform, 108f, 588f, 174f, 48f);
        }

        /// <summary>
        /// Upgrade picker (approved design): "Pick an upgrade", "Tap a card", and 3 cards side by side. Each card: the
        /// icon in a colored window (CardArt), the name, one tapioca pearl per level, what it does, and a NEW sticker
        /// when the card has not been picked yet this run. Cards pop in one after another.
        /// It opens every Upgrades.PickEveryHeight climbed, pausing the game; picking a card resumes the same run.
        /// </summary>
        private void BuildUpgradePicker(Transform canvas)
        {
            Image overlay = UIFactory.CreatePanel(canvas, "UpgradePanel", UIFactory.DimOverlay);
            upgradePanel = overlay.gameObject;
            Transform stage = PhoneStage.Create(overlay.transform, "Stage", 225f, 565f, false).transform;

            Text title = UIFactory.CreateTitle(stage, "Title", "Pick an upgrade", 95, UIFactory.Cream, 6.3f);
            PhoneStage.PutText(title, 195f, 262f, 380f);
            Text hint = UIFactory.CreateText(stage, "Hint", "Tap a card", 38, UIFactory.Cream);
            PhoneStage.PutText(hint, 195f, 288f, 380f);

            cards = new CardView[CardCount];
            for (int i = 0; i < CardCount; i++) cards[i] = CreateCard(stage, i);
        }

        /// <summary>One card, empty. ShowUpgradeChoices fills it and puts it in its place. Points from its top-left corner.</summary>
        private CardView CreateCard(Transform stage, int index)
        {
            var view = new CardView();
            RectTransform root = UIFactory.CreateRect(stage, "Card" + index);
            view.Group = root.gameObject.AddComponent<CanvasGroup>();

            const float corner = 30f; // canvas units, the same as in the card_front picture
            Image shadow = UIFactory.AddSliced(root, "Shadow", "ui_fill", new Color(0.03f, 0.1f, 0.12f, 0.45f), corner);
            PhoneStage.Put(shadow.rectTransform, 2f, 6f, CardWidth, CardHeight);
            view.Window = UIFactory.AddSliced(root, "Window", "ui_fill", Color.white, corner);
            view.Window.raycastTarget = true;
            PhoneStage.Picture(root, "Front", "card_front", -2f, -1.5f, 120f, 228f);
            view.Icon = PhoneStage.Picture(root, "Icon", "card_Jetpack", 10.5f, 6.5f, 95f, 95f);

            view.Name = UIFactory.CreateTitle(root, "Name", "", 44, UIFactory.Ink);
            PhoneStage.PutText(view.Name, CardWidth * 0.5f, 131f, CardWidth);
            view.Pearls = new Image[MaxPearls];
            for (int d = 0; d < MaxPearls; d++) view.Pearls[d] = UIFactory.CreateImage(root, "Pearl" + d, Color.white, Vector2.zero);
            view.Desc = UIFactory.CreateText(root, "Desc", "", 32, UIFactory.BrownLight, TextAnchor.UpperCenter);
            PhoneStage.Put(view.Desc.rectTransform, 6f, 161f, CardWidth - 12f, 60f);
            view.NewTag = PhoneStage.Picture(root, "NewTag", "card_new", 73.4f, -20.6f, 47.2f, 47.2f, -10f);

            view.Button = root.gameObject.AddComponent<Button>();
            view.Button.targetGraphic = view.Window;
            view.Button.onClick.AddListener(() => OnCardPicked(index));
            return view;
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
                if (!used) continue;

                // The row is centered; the cards beside the middle hang a little lower and lean outward.
                float side = i - (shown - 1) * 0.5f;
                var root = (RectTransform)view.Button.transform;
                PhoneStage.Put(root, 195f + side * CardStep - CardWidth * 0.5f, CardTop + Mathf.Abs(side) * 4f, CardWidth, CardHeight);
                root.localRotation = Quaternion.Euler(0f, 0f, -side * CardTurn);

                UpgradeCard card = Upgrades.Get(cardChoices[i]);
                int owned = Upgrades.Level(card.Type);
                view.Window.color = CardArt.Tint(card.Type);
                view.Icon.sprite = CardArt.Icon(card.Type);
                view.Name.text = card.Title;
                view.Desc.text = card.Describe(owned + 1).Replace(" s ", "\u00A0s ").Replace(" s,", "\u00A0s,"); // never split "1.5 s"
                view.NewTag.gameObject.SetActive(owned == 0);
                ShowPearls(view, card.MaxLevel, owned);
            }

            if (popRoutine != null) StopCoroutine(popRoutine);
            popRoutine = StartCoroutine(PopCards(shown));
            return shown > 0;
        }

        /// <summary>One tapioca pearl per level: black = owned, pink with a ring = the level you are about to get, empty = later.</summary>
        private static void ShowPearls(CardView view, int count, int owned)
        {
            for (int d = 0; d < MaxPearls; d++)
            {
                bool used = d < count && count > 1; // no pearls on a card with a single level
                view.Pearls[d].gameObject.SetActive(used);
                if (!used) continue;
                view.Pearls[d].sprite = GameArt.Get(d < owned ? "card_pearl" : d == owned ? "card_pearl_next" : "card_pearl_empty");
                PhoneStage.Put(view.Pearls[d].rectTransform, CardWidth * 0.5f + (d - (count - 1) * 0.5f) * PearlStep - 8f, 141f, 16f, 16f);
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

        /// <summary>While Playing: every PickEveryHeight climbed, pause the game and open the picker.</summary>
        private void Update()
        {
            // Menu cat bobs gently (real time, so it also moves while paused).
            if (menuPanel.activeSelf)
                menuCat.anchoredPosition = menuCatHome + new Vector2(0f, Mathf.Sin(Time.unscaledTime * 3.5f) * 18f);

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
                    goBestText.text = "Best " + Mathf.Max(score, bestAtRunStart);
                    goNewBest.SetActive(newBest);
                    break;
            }
        }

        /// <summary>Updates hearts; they blink and shake when HP went down.</summary>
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
            hudPanel.SetActive(state == GameState.Playing);
            gameOverPanel.SetActive(state == GameState.GameOver);
            upgradePanel.SetActive(false);
        }

        /// <summary>Shows maxHp hearts (the rest are hidden); lost hearts are empty.</summary>
        private void SetHearts(int currentHp, int maxHp)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].gameObject.SetActive(i < maxHp);
                hearts[i].sprite = GameArt.Get(i < currentHp ? "ui_heart" : "ui_heart_empty");
            }
            heartRow.sizeDelta = new Vector2(HeartsWidth(Mathf.Clamp(maxHp, 1, hearts.Length)), HeartSize);
            FitHearts();
        }

        /// <summary>
        /// With 5 hearts on a narrow phone the row would run into the score: shrink it to the free space on the left.
        /// Checked every frame, because the score gets wider and the canvas does not know its real size right after a Retry.
        /// </summary>
        private void FitHearts()
        {
            float half = ((RectTransform)heartRow.parent).rect.width * 0.5f;
            float room = half - scoreText.preferredWidth * 0.5f - HeartsToScore - HeartsPosition.x;
            float scale = room > 0f ? Mathf.Min(1f, room / heartRow.sizeDelta.x) : 1f;
            if (!Mathf.Approximately(heartRow.localScale.x, scale)) heartRow.localScale = new Vector3(scale, scale, 1f);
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

        /// <summary>Damage feedback: the hearts blink and shake a little (unscaled time).</summary>
        private IEnumerator FlashHp()
        {
            for (int i = 0; i < 4; i++)
            {
                heartGroup.alpha = 0.2f;
                heartRow.anchoredPosition = HeartsPosition + new Vector2(i % 2 == 0 ? 12f : -12f, 0f);
                yield return new WaitForSecondsRealtime(0.07f);
                heartGroup.alpha = 1f;
                heartRow.anchoredPosition = HeartsPosition; // fixed rest position, safe even if a previous flash was interrupted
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
