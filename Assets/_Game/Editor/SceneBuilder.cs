using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using MeoShip.Player;
using MeoShip.World;
using MeoShip.Enemies;
using MeoShip.UI;
using MeoShip.Audio;

namespace MeoShip.EditorTools
{
    /// <summary>
    /// Lead's tool: generates placeholder sprites, prefabs and the Main scene from code,
    /// so the whole team never has to merge .unity / .prefab files by hand.
    /// Menu: MeoShip/Build Main Scene. Batch: -executeMethod MeoShip.EditorTools.SceneBuilder.BuildAll
    /// </summary>
    public static class SceneBuilder
    {
        const string Root = "Assets/_Game";
        const string ArtDir = Root + "/Art";
        const string PrefabDir = Root + "/Prefabs";
        const string ScenePath = Root + "/Scenes/Main.unity";

        [MenuItem("MeoShip/Build Main Scene")]
        public static void BuildAll()
        {
            ConfigurePlayerSettings();
            var sprites = CreateSprites();
            var prefabs = CreatePrefabs(sprites);
            CreateScene(sprites, prefabs);
            Debug.Log("[SceneBuilder] Done: " + ScenePath);
        }

        // ---------------------------------------------------------------- Player settings
        static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "CMC Game Team";
            PlayerSettings.productName = "Catship"; // name under the icon on the iPhone
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, "com.cmcgameteam.meoshiptrasua");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.defaultScreenWidth = 540;   // desktop test window, 9:16
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;      // keeps the smoke-test bot running when the window is not focused
        }

        // ---------------------------------------------------------------- Sprites
        struct Sprites { public Sprite cat, platform, boba, dog, bird; }

        static Sprites CreateSprites()
        {
            Directory.CreateDirectory(ArtDir);
            return new Sprites
            {
                cat = MakeSprite("cat", 64, 64, DrawCat),
                platform = MakeSprite("platform", 64, 16, DrawPlatform),
                boba = MakeSprite("boba", 32, 40, DrawBoba),
                dog = MakeSprite("dog", 64, 48, DrawDog),
                bird = MakeSprite("bird", 48, 40, DrawBird),
            };
        }

        delegate void Painter(Color32[] px, int w, int h);

        /// <summary>Paints a texture in code, saves it as PNG and imports it as a sprite (1 unit = texture width).</summary>
        static Sprite MakeSprite(string name, int w, int h, Painter paint)
        {
            string path = $"{ArtDir}/{name}.png";
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color32[w * h];
            paint(px, w, h);
            tex.SetPixels32(px);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = w;
            imp.filterMode = FilterMode.Bilinear;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void Fill(Color32[] px, int w, int h, System.Func<float, float, Color32?> f)
        {
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = f((x + 0.5f) / w, (y + 0.5f) / h);
                    px[y * w + x] = c ?? new Color32(0, 0, 0, 0);
                }
        }

        static bool InCircle(float x, float y, float cx, float cy, float r) => (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r;
        static bool InEllipse(float x, float y, float cx, float cy, float rx, float ry) =>
            ((x - cx) * (x - cx)) / (rx * rx) + ((y - cy) * (y - cy)) / (ry * ry) <= 1f;
        static bool InTri(float x, float y, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = (x - b.x) * (a.y - b.y) - (a.x - b.x) * (y - b.y);
            float d2 = (x - c.x) * (b.y - c.y) - (b.x - c.x) * (y - c.y);
            float d3 = (x - a.x) * (c.y - a.y) - (c.x - a.x) * (y - a.y);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        static readonly Color32 Orange = new Color32(245, 160, 70, 255), Dark = new Color32(70, 45, 35, 255),
            White = new Color32(255, 255, 255, 255), Pink = new Color32(250, 150, 170, 255);

        static void DrawCat(Color32[] px, int w, int h) => Fill(px, w, h, (x, y) =>
        {
            if (InCircle(x, y, 0.37f, 0.58f, 0.045f) || InCircle(x, y, 0.63f, 0.58f, 0.045f)) return Dark;   // eyes
            if (InCircle(x, y, 0.5f, 0.48f, 0.03f)) return Pink;                                                // nose
            if (InEllipse(x, y, 0.5f, 0.47f, 0.40f, 0.36f)) return Orange;                                      // head
            if (InTri(x, y, new Vector2(0.14f, 0.62f), new Vector2(0.24f, 0.97f), new Vector2(0.44f, 0.78f))) return Orange; // ears
            if (InTri(x, y, new Vector2(0.86f, 0.62f), new Vector2(0.76f, 0.97f), new Vector2(0.56f, 0.78f))) return Orange;
            return null;
        });

        static void DrawPlatform(Color32[] px, int w, int h) => Fill(px, w, h, (x, y) =>
        {
            // rounded bar, white so the Platform script can tint it per type
            float r = 0.5f * h / w;
            float cx = Mathf.Clamp(x, r, 1f - r);
            bool inside = InEllipse(x, y, cx, 0.5f, r, 0.5f);
            if (!inside) return null;
            return y > 0.6f ? White : new Color32(225, 225, 225, 255);
        });

        static void DrawBoba(Color32[] px, int w, int h) => Fill(px, w, h, (x, y) =>
        {
            if (x > 0.48f && x < 0.58f && y > 0.75f) return Pink;                                   // straw
            if (y > 0.72f && y < 0.8f && x > 0.12f && x < 0.88f) return White;                      // lid
            float half = Mathf.Lerp(0.30f, 0.38f, y / 0.72f);                                       // cup tapers down
            if (y < 0.72f && Mathf.Abs(x - 0.5f) < half)
            {
                if (y < 0.3f && ((int)(x * 8) + (int)(y * 10)) % 2 == 0) return Dark;               // pearls
                return new Color32(215, 175, 130, 255);                                             // milk tea
            }
            return null;
        });

        static void DrawDog(Color32[] px, int w, int h) => Fill(px, w, h, (x, y) =>
        {
            var brown = new Color32(150, 100, 60, 255);
            if (InCircle(x, y, 0.78f, 0.70f, 0.04f)) return Dark;                                    // eye
            if (InEllipse(x, y, 0.75f, 0.62f, 0.2f, 0.26f)) return brown;                            // head
            if (InEllipse(x, y, 0.62f, 0.86f, 0.06f, 0.12f)) return Dark;                            // ear
            if (InEllipse(x, y, 0.42f, 0.42f, 0.34f, 0.2f)) return brown;                            // body
            if ((Mathf.Abs(x - 0.2f) < 0.05f || Mathf.Abs(x - 0.6f) < 0.05f) && y < 0.3f) return Dark; // legs
            return null;
        });

        static void DrawBird(Color32[] px, int w, int h) => Fill(px, w, h, (x, y) =>
        {
            var blue = new Color32(90, 150, 220, 255);
            if (InCircle(x, y, 0.70f, 0.62f, 0.05f)) return Dark;                                    // eye
            if (InTri(x, y, new Vector2(0.84f, 0.6f), new Vector2(1f, 0.5f), new Vector2(0.84f, 0.42f))) return new Color32(250, 200, 60, 255); // beak
            if (InTri(x, y, new Vector2(0.3f, 0.55f), new Vector2(0.5f, 0.98f), new Vector2(0.6f, 0.55f))) return new Color32(60, 110, 190, 255); // wing
            if (InEllipse(x, y, 0.5f, 0.48f, 0.36f, 0.3f)) return blue;                              // body
            return null;
        });

        // ---------------------------------------------------------------- Prefabs
        struct Prefabs { public Platform platform; public Collectible boba; public PatrolEnemy dog; public ChaserEnemy bird; }

        static Prefabs CreatePrefabs(Sprites s)
        {
            Directory.CreateDirectory(PrefabDir);
            var p = new Prefabs();

            // Platform: sprite is 1 x 0.25 units; Platform.Setup scales x to the wanted width.
            var go = NewSpriteObject("Platform", s.platform, 0);
            var box = go.AddComponent<BoxCollider2D>();
            var eff = go.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true; eff.surfaceArc = 160f;
            box.usedByEffector = true;
            go.AddComponent<Platform>();
            p.platform = SavePrefab(go).GetComponent<Platform>();

            go = NewSpriteObject("Boba", s.boba, 2);
            go.transform.localScale = Vector3.one * 0.6f;
            var cc = go.AddComponent<CircleCollider2D>(); cc.isTrigger = true; cc.radius = 0.45f;
            go.AddComponent<Collectible>();
            p.boba = SavePrefab(go).GetComponent<Collectible>();

            go = NewEnemy("Dog", s.dog, 1.1f);
            go.AddComponent<PatrolEnemy>();
            p.dog = SavePrefab(go).GetComponent<PatrolEnemy>();

            go = NewEnemy("Bird", s.bird, 0.9f);
            go.AddComponent<ChaserEnemy>();
            p.bird = SavePrefab(go).GetComponent<ChaserEnemy>();
            return p;
        }

        static GameObject NewSpriteObject(string name, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite; sr.sortingOrder = order;
            return go;
        }

        static GameObject NewEnemy(string name, Sprite sprite, float scale)
        {
            var go = NewSpriteObject(name, sprite, 3);
            go.transform.localScale = Vector3.one * scale;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size *= 0.8f;   // a little forgiving for the player
            return go;
        }

        static GameObject SavePrefab(GameObject go)
        {
            string path = $"{PrefabDir}/{go.name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        // ---------------------------------------------------------------- Scene
        static void CreateScene(Sprites s, Prefabs p)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Player
            var player = NewSpriteObject("Player", s.cat, 5);
            player.transform.position = new Vector3(0f, -2f, 0f);
            player.transform.localScale = Vector3.one * 0.9f;
            var rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;
            player.AddComponent<PlayerController>();
            player.AddComponent<PlayerHealth>();

            // Camera
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 8f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.98f, 0.92f, 0.82f);   // cozy cream sky
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();
            var follow = camGo.AddComponent<CameraFollow>();
            follow.target = player.transform;

            // Spawners
            var ps = new GameObject("PlatformSpawner").AddComponent<PlatformSpawner>();
            ps.platformPrefab = p.platform;
            ps.collectiblePrefab = p.boba;

            var es = new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
            es.patrolPrefab = p.dog;
            es.chaserPrefab = p.bird;

            // Managers
            var managers = new GameObject("Managers");
            managers.AddComponent<GameManager>();
            managers.AddComponent<ScoreManager>();
            managers.AddComponent<AudioManager>();
            managers.AddComponent<UIManager>();
            new GameObject("AutoPilot (debug)").AddComponent<MeoShip.DebugTools.AutoPilot>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }
    }
}
