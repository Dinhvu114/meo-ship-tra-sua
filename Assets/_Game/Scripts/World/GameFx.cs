using MeoShip.Core;
using MeoShip.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MeoShip.World
{
    /// <summary>
    /// Particle effects and screen shake, driven only by GameEvents (no gameplay code calls it):
    ///   bounce → white puffs under the cat and a short trail while it goes up;  boba picked → sparkles;
    ///   enemy stomped → yellow star burst + small shake;
    ///   heart lost → pink puffs + strong shake;  breakable platform → cardboard pieces fall;  jetpack → flame trail.
    /// Each effect is one ParticleSystem built in code; we call Emit with a position and velocity per particle,
    /// so there is no emission loop to manage. It adds itself on every scene load, so the scene file is unchanged.
    /// </summary>
    public class GameFx : MonoBehaviour
    {
        private static readonly Color Gold = new Color32(0xf4, 0xb9, 0x3a, 0xff), Pink = new Color32(0xe8, 0x55, 0x6f, 0xff);
        private static readonly Color Box = new Color32(0xdb, 0xa4, 0x68, 0xff), Tape = new Color32(0xf6, 0xe3, 0xb8, 0xff);
        private static readonly Color Flame = new Color32(0xff, 0x9a, 0x2e, 0xff), FlameCore = new Color32(0xff, 0xe5, 0x8a, 0xff);
        private const float FeetBelowCenter = 0.38f;   // the cat's paws, in world units
        private const float TrailSpeed = 7f;           // the cat leaves a trail while it goes up faster than this

        private ParticleSystem dust, sparkle, stars, hurt, cardboard, flame;
        private PlayerController player;
        private CameraFollow cameraFollow;
        private int lastHp = -1;
        private float trailTimer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Create();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Create();

        private static void Create()
        {
            if (FindAnyObjectByType<GameFx>() == null) new GameObject("GameFx").AddComponent<GameFx>();
        }

        private void Awake()
        {
            Texture2D dot = MakeDot(32), star = MakeStar(48);
            dust      = MakeSystem("Dust", dot, gravity: 0.2f, lifetime: 0.45f);
            sparkle   = MakeSystem("Sparkle", star, gravity: -0.1f, lifetime: 0.5f);
            stars     = MakeSystem("StompStars", star, gravity: 0.6f, lifetime: 0.55f);
            hurt      = MakeSystem("Hurt", dot, gravity: 0f, lifetime: 0.5f);
            cardboard = MakeSystem("Cardboard", dot, gravity: 2.5f, lifetime: 0.8f, square: true);
            flame     = MakeSystem("Flame", dot, gravity: 0f, lifetime: 0.3f);
        }

        private void OnEnable()
        {
            GameEvents.PlayerJumped += OnJumped;
            GameEvents.CollectiblePicked += OnBoba;
            GameEvents.EnemyStomped += OnStomp;
            GameEvents.PlayerHealthChanged += OnHealth;
            GameEvents.PlatformBroken += OnBroken;
        }

        private void OnDisable()
        {
            GameEvents.PlayerJumped -= OnJumped;
            GameEvents.CollectiblePicked -= OnBoba;
            GameEvents.EnemyStomped -= OnStomp;
            GameEvents.PlayerHealthChanged -= OnHealth;
            GameEvents.PlatformBroken -= OnBroken;
        }

        private PlayerController Player => player != null ? player : (player = FindAnyObjectByType<PlayerController>());

        private void Shake(float strength, float duration)
        {
            if (cameraFollow == null && Camera.main != null) cameraFollow = Camera.main.GetComponent<CameraFollow>();
            if (cameraFollow != null) cameraFollow.Shake(strength, duration);
        }

        // ------------------------------------------------------------------ event handlers

        /// <summary>Dust puffs to the left and right of the cat's feet.</summary>
        private void OnJumped()
        {
            if (Player == null) return;
            Vector3 feet = Player.transform.position + Vector3.down * FeetBelowCenter;
            for (int i = 0; i < 8; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Emit(dust, feet + new Vector3(side * Random.Range(0f, 0.25f), 0f, 0f),
                    new Vector2(side * Random.Range(1f, 2.4f), Random.Range(0.1f, 0.8f)),
                    Random.Range(0.2f, 0.34f), new Color(1f, 1f, 1f, 0.9f));
            }
        }

        /// <summary>Gold and pink sparkles around the cat when a boba cup is picked.</summary>
        private void OnBoba(int value)
        {
            if (Player == null) return;
            Vector3 at = Player.transform.position + Vector3.up * 0.3f;
            for (int i = 0; i < 10; i++)
            {
                Vector2 dir = Random.insideUnitCircle.normalized;
                Emit(sparkle, at, dir * Random.Range(1.5f, 3f), Random.Range(0.32f, 0.5f), i % 2 == 0 ? Gold : Pink, Random.Range(0f, 360f));
            }
        }

        /// <summary>Gold and white star burst on the stomped enemy and a small shake.</summary>
        private void OnStomp(Vector3 at)
        {
            for (int i = 0; i < 12; i++)
            {
                float a = i / 12f * Mathf.PI * 2f;
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Emit(stars, at, dir * Random.Range(2.5f, 4f), Random.Range(0.34f, 0.5f), i % 3 == 0 ? Color.white : Gold, Random.Range(0f, 360f));
            }
            Shake(0.12f, 0.15f);
        }

        /// <summary>Losing a heart: pink and white puffs and a strong shake. Gaining hearts (Extra Heart, restart) does nothing.</summary>
        private void OnHealth(int current, int max)
        {
            bool lost = lastHp >= 0 && current < lastHp;
            lastHp = current;
            if (!lost || Player == null) return;
            Vector3 at = Player.transform.position;
            for (int i = 0; i < 12; i++)
                Emit(hurt, at, Random.insideUnitCircle.normalized * Random.Range(2f, 3.5f), Random.Range(0.2f, 0.36f), i % 3 == 0 ? Color.white : Pink);
            Shake(0.35f, 0.3f);
        }

        /// <summary>Cardboard pieces spread along the broken platform and fall.</summary>
        private void OnBroken(Vector3 at, float width)
        {
            for (int i = 0; i < 12; i++)
            {
                Vector3 p = at + new Vector3(Random.Range(-0.5f, 0.5f) * width, 0f, 0f);
                Emit(cardboard, p, new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(0.5f, 2.5f)), Random.Range(0.14f, 0.24f),
                    i % 3 == 0 ? Tape : Box, Random.Range(0f, 360f));
            }
        }

        private void Update()
        {
            if (Player == null) return;
            if (Player.IsFlying) FlameTrail();
            else if (Player.Body != null && Player.Body.linearVelocity.y > TrailSpeed) JumpTrail();
        }

        /// <summary>Jetpack: flames under the delivery box while flying.</summary>
        private void FlameTrail()
        {
            var sr = Player.GetComponentInChildren<SpriteRenderer>();
            float backX = sr != null && sr.flipX ? 0.32f : -0.32f;   // the box is on the cat's back
            Vector3 at = Player.transform.position + new Vector3(backX, -0.45f, 0f);
            Vector3 sinceLastFrame = Player.Body.linearVelocity * Time.deltaTime; // spread over it, so the trail has no gaps
            for (int i = 0; i < 2; i++)
                Emit(flame, at - sinceLastFrame * Random.value, new Vector2(Random.Range(-0.4f, 0.4f), Random.Range(-4f, -2.5f)),
                    Random.Range(0.2f, 0.34f), i == 0 ? Flame : FlameCore);
        }

        /// <summary>A few white puffs behind the cat on the first half of a jump.</summary>
        private void JumpTrail()
        {
            trailTimer -= Time.deltaTime;
            if (trailTimer > 0f) return;
            trailTimer = 0.06f;
            Vector3 at = Player.transform.position + new Vector3(Random.Range(-0.08f, 0.08f), -FeetBelowCenter - 0.15f, 0f);
            Emit(dust, at, Vector2.zero, Random.Range(0.16f, 0.26f), new Color(1f, 1f, 1f, 0.75f));
        }

        // ------------------------------------------------------------------ helpers

        private static void Emit(ParticleSystem ps, Vector3 position, Vector2 velocity, float size, Color color, float rotation = 0f)
        {
            var p = new ParticleSystem.EmitParams
            {
                position = new Vector3(position.x, position.y, 0f),
                velocity = velocity,
                startSize = size,
                startColor = color,
                rotation = rotation,
            };
            ps.Emit(p, 1);
        }

        /// <summary>A ParticleSystem that only emits when we call Emit: fades out and shrinks over its lifetime.</summary>
        private ParticleSystem MakeSystem(string name, Texture2D texture, float gravity, float lifetime, bool square = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.SetActive(false); // configure before it can play
            var ps = go.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = lifetime;
            main.gravityModifier = gravity;
            main.maxParticles = 300;

            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.enabled = false;

            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var shrink = ps.sizeOverLifetime;
            shrink.enabled = true;
            shrink.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, square ? 0.7f : 0.3f));

            if (square)
            {
                var spin = ps.rotationOverLifetime;
                spin.enabled = true;
                spin.z = new ParticleSystem.MinMaxCurve(-6f, 6f);
            }

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default")) { mainTexture = square ? Texture2D.whiteTexture : texture };
            renderer.sortingOrder = 20; // above platforms, enemies and the cat

            go.SetActive(true);
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return ps;
        }

        /// <summary>White round dot with a clean edge, like the flat drawings.</summary>
        private static Texture2D MakeDot(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((1f - d) * r * 0.7f)));
                }
            tex.Apply();
            return tex;
        }

        /// <summary>White 4-point sparkle star (anti-aliased).</summary>
        private static Texture2D MakeStar(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            float c = size * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - c) / c, dy = Mathf.Abs(y + 0.5f - c) / c;
                    // Astroid-like star: |x|^0.5 + |y|^0.5 <= 1
                    float v = Mathf.Sqrt(dx) + Mathf.Sqrt(dy);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((1f - v) * size * 0.25f)));
                }
            tex.Apply();
            return tex;
        }
    }
}
