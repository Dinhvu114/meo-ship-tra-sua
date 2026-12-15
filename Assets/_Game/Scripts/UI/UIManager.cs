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
        private Button[] cardButtons;
        private Text[] cardTitles;
        private Text[] cardTexts;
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

            Button reset = UIFactory.CreateButton(p, "ResetUpgradesButton", "Reset upgrades", new Vector2(460f, 100f), BrownLight, Color.white, 40, OnResetUpgradesClicked);
            UIFactory.Place((RectTransform)reset.transform, center, new Vector2(0f, -530f), new Vector2(460f, 100f));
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
        /// Upgrade picker shown at Game Over: "Pick an upgrade" + 3 card buttons stacked vertically.
        /// Picking a card saves it (Upgrades.Pick) and reveals the normal Game Over card.
        /// </summary>
        private void BuildUpgradePicker(Transform canvas)
        {
            Image overlay = UIFactory.CreatePanel(canvas, "UpgradePanel", DimOverlay);
            upgradePanel = overlay.gameObject;
            Vector2 center = new Vector2(0.5f, 0.5f);

            Text title = UIFactory.CreateText(overlay.transform, "Title", "Pick an upgrade", 96, Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Place(title.rectTransform, center, new Vector2(0f, 640f), new Vector2(1000f, 140f));

            cardButtons = new Button[CardCount];
            cardTitles = new Text[CardCount];
            cardTexts = new Text[CardCount];
            for (int i = 0; i < CardCount; i++)
            {
                int index = i; // captured by the click callback
                Button card = UIFactory.CreateButton(overlay.transform, "Card" + i, "", new Vector2(860f, 300f), Cream, Brown, 40, () => OnCardPicked(index));
                UIFactory.Place((RectTransform)card.transform, center, new Vector2(0f, 330f - i * 360f), new Vector2(860f, 300f));

                Text label = card.GetComponentInChildren<Text>();
                label.text = "";

                cardTitles[i] = UIFactory.CreateText(card.transform, "CardTitle", "", 68, Pink, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIFactory.Place(cardTitles[i].rectTransform, center, new Vector2(0f, 70f), new Vector2(800f, 100f));

                cardTexts[i] = UIFactory.CreateText(card.transform, "CardText", "", 44, Brown);
                UIFactory.Place(cardTexts[i].rectTransform, center, new Vector2(0f, -55f), new Vector2(780f, 140f));

                cardButtons[i] = card;
            }
        }

        /// <summary>Rolls up to 3 cards. Returns false when every card is maxed (then no picker is shown).</summary>
        private bool ShowUpgradeChoices()
        {
            cardChoices = Upgrades.RollChoices(CardCount).ToArray();
            for (int i = 0; i < CardCount; i++)
            {
                bool used = i < cardChoices.Length;
                cardButtons[i].gameObject.SetActive(used);
                if (!used) continue;

                UpgradeCard card = Upgrades.Get(cardChoices[i]);
                int next = Upgrades.Level(card.Type) + 1;
                cardTitles[i].text = card.MaxLevel > 1 ? $"{card.Title}  Lv {next}" : card.Title;
                cardTexts[i].text = card.Describe(next);
            }
            return cardChoices.Length > 0;
        }

        private void OnCardPicked(int index)
        {
            if (index >= cardChoices.Length) return;
            Upgrades.Pick(cardChoices[index]);
            cardChoices = new UpgradeType[0];
            upgradePanel.SetActive(false);
            gameOverPanel.SetActive(true);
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
                    if (ShowUpgradeChoices())
                    {
                        upgradePanel.SetActive(true);   // pick a card first...
                        gameOverPanel.SetActive(false); // ...then the score card appears
                    }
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

        private void OnResetUpgradesClicked()
        {
            Upgrades.ResetAll();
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
