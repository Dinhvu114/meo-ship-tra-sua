using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MeoShip.Core;
using MeoShip.Online;
using MeoShip.World;

namespace MeoShip.UI
{
    /// <summary>
    /// The leaderboard screen: the first ten players, the player's own row with its rank (also when it is below the
    /// first ten), and a small window to change the nickname. Built with UIFactory the first time it is opened.
    /// It only draws what LeaderboardService.Client knows; all network work happens there.
    /// </summary>
    public class LeaderboardPanel : MonoBehaviour
    {
        // Same colors as UIManager.
        private static readonly Color Cream = new Color(1f, 0.96f, 0.88f, 1f);
        private static readonly Color Brown = new Color(0.36f, 0.23f, 0.15f, 1f);
        private static readonly Color BrownLight = new Color(0.55f, 0.40f, 0.30f, 1f);
        private static readonly Color Pink = new Color(0.96f, 0.58f, 0.67f, 1f);
        private static readonly Color Teal = new Color(0.42f, 0.76f, 0.73f, 1f);
        private static readonly Color Dim = new Color(0.20f, 0.12f, 0.08f, 0.55f);
        private static readonly Color[] Medals =
        {
            new Color(1f, 0.80f, 0.36f), new Color(0.83f, 0.86f, 0.89f), new Color(0.90f, 0.67f, 0.48f), // gold, silver, bronze
        };

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f), Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Left = new Vector2(0f, 0.5f), Right = new Vector2(1f, 0.5f);

        private static readonly Vector2 CardSize = new Vector2(900f, 1620f);
        private const float RowWidth = 820f, RowHeight = 92f, RowStep = 98f, FirstRowY = -250f;

        /// <summary>One line of the list: rank (on a medal for the first three), nickname, score.</summary>
        private sealed class RowView
        {
            public GameObject Root, Highlight;
            public Image Medal;
            public Text Rank, Name, Score;
        }

        private RectTransform card;
        private Text status, message;
        private readonly List<RowView> rows = new List<RowView>();
        private RowView mine;
        private GameObject nameWindow;
        private InputField nameInput;
        private Text nameHint;

        // ---- What the other screens use ----

        /// <summary>Opens the screen (builds it on the game's canvas the first time) and loads the list.</summary>
        public static void Open()
        {
            var panel = FindAnyObjectByType<LeaderboardPanel>(FindObjectsInactive.Include);
            if (panel == null)
            {
                Transform canvas = FindAnyObjectByType<UIManager>().GetComponentInChildren<Canvas>().transform;
                panel = UIFactory.CreatePanel(canvas, "LeaderboardPanel", Dim).gameObject.AddComponent<LeaderboardPanel>();
            }
            panel.gameObject.SetActive(true);
            LeaderboardService.Refresh();
        }

        /// <summary>Round trophy button for the main menu, in the style of the sound button.</summary>
        public static Button CreateOpenButton(Transform parent)
        {
            Button button = UIFactory.CreatePillButton(parent, "LeaderboardButton", "", new Vector2(150f, 150f), Cream, 70, Open);
            Image trophy = UIFactory.CreateImage(button.transform.Find("Face"), "Icon", Color.white, Vector2.zero);
            trophy.sprite = GameArt.Get("ui_trophy");
            UIFactory.Place(trophy.rectTransform, Center, Vector2.zero, new Vector2(96f, 96f));
            return button;
        }

        /// <summary>"Rank #12" for the Game Over card. Fills itself in when the server has answered.</summary>
        public static Text CreateRankLine(Transform parent)
        {
            Text line = UIFactory.CreateText(parent, "RankLine", "", 44, BrownLight);
            line.gameObject.AddComponent<LeaderboardRankLine>();
            return line;
        }

        // ---- Life cycle ----

        private void Awake() => Build();

        private void OnEnable()
        {
            LeaderboardService.Changed += Redraw;
            GameEvents.GameStateChanged += OnGameStateChanged;
            nameWindow.SetActive(false);
            FitCard();
            Redraw();
        }

        private void OnDisable()
        {
            LeaderboardService.Changed -= Redraw;
            GameEvents.GameStateChanged -= OnGameStateChanged;
        }

        /// <summary>Never stays open over a run.</summary>
        private void OnGameStateChanged(GameState state)
        {
            if (state == GameState.Playing) Close();
        }

        private void Close() => gameObject.SetActive(false);

        // ---- Building ----

        private void Build()
        {
            Image face = UIFactory.CreatePill(transform, "Card", Cream, CardSize, 80f, 18f);
            card = (RectTransform)face.transform.parent;

            Text title = UIFactory.CreateText(card, "Title", "Leaderboard", 88, Brown);
            UIFactory.Place(title.rectTransform, Top, new Vector2(55f, -45f), new Vector2(640f, 120f));
            Image trophy = UIFactory.CreateImage(card, "Trophy", Color.white, Vector2.zero);
            trophy.sprite = GameArt.Get("ui_trophy");
            UIFactory.Place(trophy.rectTransform, Top, new Vector2(-310f, -55f), new Vector2(104f, 104f));

            status = UIFactory.CreateText(card, "Status", "", 38, BrownLight);
            UIFactory.Place(status.rectTransform, Top, new Vector2(0f, -168f), new Vector2(RowWidth, 56f));

            for (int i = 0; i < Ranking.TopCount; i++)
                rows.Add(CreateRow("Row" + i, FirstRowY - i * RowStep, RowHeight, Color.white));

            message = UIFactory.CreateText(card, "Message", "", 50, BrownLight);
            UIFactory.Place(message.rectTransform, Top, new Vector2(0f, FirstRowY - 260f), new Vector2(RowWidth, 300f));

            // The player's own row, always visible under the list, with the button to change the nickname.
            mine = CreateRow("MyRow", FirstRowY - Ranking.TopCount * RowStep - 14f, 128f, new Color(1f, 0.90f, 0.92f));
            mine.Highlight.SetActive(true);
            mine.Name.rectTransform.sizeDelta = new Vector2(300f, RowHeight);
            Button edit = UIFactory.CreatePillButton(mine.Root.transform, "EditName", "Edit", new Vector2(140f, 80f), Teal, 40, OpenNameWindow);
            UIFactory.Place((RectTransform)edit.transform, Right, new Vector2(-232f, 5f), new Vector2(140f, 80f));

            Button back = UIFactory.CreatePillButton(card, "BackButton", "Back", new Vector2(460f, 130f), Teal, 60, Close);
            UIFactory.Place((RectTransform)back.transform, new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(460f, 130f));

            BuildNameWindow();
        }

        private RowView CreateRow(string name, float y, float height, Color highlight)
        {
            RectTransform root = UIFactory.CreateRect(card, name);
            UIFactory.Place(root, Top, new Vector2(0f, y), new Vector2(RowWidth, height));
            var row = new RowView { Root = root.gameObject };

            Image back = UIFactory.CreatePill(root, "Highlight", highlight, new Vector2(RowWidth, height), height * 0.5f, 0f);
            row.Highlight = back.transform.parent.gameObject;

            row.Medal = UIFactory.CreatePill(root, "Medal", Color.white, new Vector2(76f, 76f), 38f, 0f);
            UIFactory.Place((RectTransform)row.Medal.transform.parent, Left, new Vector2(22f, 0f), new Vector2(76f, 76f));

            row.Rank = UIFactory.CreateText(root, "Rank", "", 46, Brown);
            UIFactory.Place(row.Rank.rectTransform, Left, new Vector2(5f, 2f), new Vector2(110f, RowHeight));
            row.Name = UIFactory.CreateText(root, "Name", "", 48, Brown, TextAnchor.MiddleLeft);
            UIFactory.Place(row.Name.rectTransform, Left, new Vector2(128f, 2f), new Vector2(450f, RowHeight));
            row.Score = UIFactory.CreateText(root, "Score", "", 50, Brown, TextAnchor.MiddleRight);
            UIFactory.Place(row.Score.rectTransform, Right, new Vector2(-38f, 2f), new Vector2(200f, RowHeight));

            foreach (Text text in new[] { row.Rank, row.Name, row.Score })
            {
                text.supportRichText = false; // other players' names are plain text
                text.resizeTextForBestFit = true; // a wide name gets smaller instead of running into the score
                text.resizeTextMinSize = 24;
                text.resizeTextMaxSize = text.fontSize;
                text.verticalOverflow = VerticalWrapMode.Truncate;
            }
            return row;
        }

        /// <summary>The window sits in the upper half: the keyboard covers the lower half of the phone.</summary>
        private void BuildNameWindow()
        {
            Image shade = UIFactory.CreatePanel(transform, "NameWindow", Dim);
            nameWindow = shade.gameObject;
            nameWindow.SetActive(false);

            var size = new Vector2(820f, 600f);
            Image face = UIFactory.CreatePill(shade.transform, "NameCard", Cream, size, 70f, 16f);
            Transform window = face.transform.parent;
            UIFactory.Place((RectTransform)window, Center, new Vector2(0f, 380f), size);

            Text title = UIFactory.CreateText(window, "Title", "Your nickname", 68, Brown);
            UIFactory.Place(title.rectTransform, Top, new Vector2(0f, -40f), new Vector2(740f, 100f));

            Image box = UIFactory.CreatePill(window, "NameInput", Color.white, new Vector2(680f, 124f), 50f, 0f);
            box.raycastTarget = true;
            RectTransform field = (RectTransform)box.transform.parent;
            UIFactory.Place(field, Top, new Vector2(0f, -156f), new Vector2(680f, 124f));
            Text typed = UIFactory.CreateText(field, "Text", "", 60, Brown);
            typed.supportRichText = false;
            typed.rectTransform.anchorMin = Vector2.zero;
            typed.rectTransform.anchorMax = Vector2.one;
            typed.rectTransform.offsetMin = new Vector2(40f, 0f);
            typed.rectTransform.offsetMax = new Vector2(-40f, 0f);
            nameInput = field.gameObject.AddComponent<InputField>();
            nameInput.targetGraphic = box;
            nameInput.textComponent = typed;
            // A little more than allowed: Vietnamese typing (Telex) needs an extra key for the accent. Clean() cuts the rest.
            nameInput.characterLimit = Nickname.MaxLength + 4;
            nameInput.onSubmit.AddListener(_ => SaveName());

            nameHint = UIFactory.CreateText(window, "Hint", "", 36, BrownLight);
            UIFactory.Place(nameHint.rectTransform, Top, new Vector2(0f, -300f), new Vector2(740f, 110f));

            Button cancel = UIFactory.CreatePillButton(window, "CancelName", "Cancel", new Vector2(320f, 124f), Teal, 54, () => nameWindow.SetActive(false));
            UIFactory.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0f), new Vector2(-180f, 50f), new Vector2(320f, 124f));
            Button ok = UIFactory.CreatePillButton(window, "SaveName", "Save", new Vector2(320f, 124f), Pink, 54, SaveName);
            UIFactory.Place((RectTransform)ok.transform, new Vector2(0.5f, 0f), new Vector2(180f, 50f), new Vector2(320f, 124f));
        }

        /// <summary>Shrinks the card on short or narrow screens so nothing is cut off.</summary>
        private void FitCard()
        {
            Rect screen = ((RectTransform)transform).rect;
            if (screen.width <= 0f || screen.height <= 0f) return;
            float scale = Mathf.Min(1f, screen.width / (CardSize.x + 40f), screen.height / (CardSize.y + 80f));
            card.localScale = new Vector3(scale, scale, 1f);
        }

        // ---- Nickname window ----

        private void OpenNameWindow()
        {
            nameInput.text = LeaderboardService.Client.Name;
            nameHint.text = "Up to " + Nickname.MaxLength + " letters and digits.\nPlease do not use your real name.";
            nameHint.color = BrownLight;
            nameWindow.SetActive(true);
        }

        private void SaveName()
        {
            if (LeaderboardService.Rename(nameInput.text)) nameWindow.SetActive(false);
            else
            {
                nameHint.text = "Type at least one letter or digit.";
                nameHint.color = Pink;
            }
        }

        // ---- Drawing ----

        private void Redraw()
        {
            LeaderboardClient client = LeaderboardService.Client;
            List<LeaderboardLine> top = client.Top;
            for (int i = 0; i < rows.Count; i++)
            {
                rows[i].Root.SetActive(i < top.Count);
                if (i >= top.Count) continue;
                Fill(rows[i], top[i]);
                rows[i].Highlight.SetActive(top[i].isMe);
            }

            LeaderboardLine me = client.Me ?? new LeaderboardLine { name = client.Name, isMe = true };
            Fill(mine, me);
            if (me.score == 0) mine.Score.text = "";

            status.text = StatusText(client);
            message.text = top.Count > 0 || client.Status == LeaderboardStatus.Loading ? ""
                : client.Status == LeaderboardStatus.Offline ? "No connection.\nYour best score is saved\nand will be sent later."
                : "Nobody is here yet.\nPlay a run to be the first!";
        }

        private static void Fill(RowView row, LeaderboardLine line)
        {
            bool medal = line.rank >= 1 && line.rank <= Medals.Length;
            row.Medal.transform.parent.gameObject.SetActive(medal);
            if (medal) row.Medal.color = Medals[line.rank - 1];
            row.Rank.text = line.rank > 0 ? line.rank.ToString() : "-";
            row.Name.text = line.name;
            row.Name.color = row.Score.color = line.isMe ? Pink : Brown;
            row.Score.text = line.score.ToString();
        }

        private static string StatusText(LeaderboardClient client)
        {
            if (client.Status == LeaderboardStatus.Loading) return "Loading...";
            if (client.Status == LeaderboardStatus.Offline)
                return client.HasUnsent ? "Offline. Your score will be sent later." : client.HasList ? "Offline. List from " + Ago(client.LoadedAt) : "Offline";
            if (LeaderboardService.IsSample) return "Sample list (test build)";
            return client.HasList ? "Updated " + Ago(client.LoadedAt) : "";
        }

        private static string Ago(DateTime utc)
        {
            double minutes = (DateTime.UtcNow - utc).TotalMinutes;
            if (minutes < 1) return "just now";
            if (minutes < 60) return (int)minutes + " min ago";
            if (minutes < 60 * 24) return (int)(minutes / 60) + " h ago";
            return (int)(minutes / 60 / 24) + " days ago";
        }
    }

    /// <summary>Keeps the "Rank #12" text up to date. Empty while the rank is not known (offline, or still loading).</summary>
    public class LeaderboardRankLine : MonoBehaviour
    {
        private void OnEnable()
        {
            LeaderboardService.Changed += Redraw;
            Redraw();
        }

        private void OnDisable() => LeaderboardService.Changed -= Redraw;

        private void Redraw()
        {
            LeaderboardLine me = LeaderboardService.Client.Me;
            bool known = LeaderboardService.Client.Status == LeaderboardStatus.Online && me != null && me.rank > 0;
            GetComponent<Text>().text = known ? "Rank #" + me.rank : "";
        }
    }
}
