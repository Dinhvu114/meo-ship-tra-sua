using System.Collections.Generic;
using MeoShip.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace MeoShip.World
{
    /// <summary>
    /// Endless level generator.
    /// HOW: platforms and boba cups come from ObjectPools (no Instantiate/Destroy while playing).
    /// Every frame we spawn new platforms above the screen until the highest one is above ScreenBounds.Top + spawnAhead,
    /// and recycle everything that fell below ScreenBounds.Bottom - recycleBelow.
    /// Difficulty grows with height: bigger gaps, narrower platforms, more Moving/Breakable platforms.
    /// </summary>
    public class PlatformSpawner : MonoBehaviour
    {
        [Header("Prefabs")]
        [Tooltip("Platform prefab (needs Platform + BoxCollider2D + SpriteRenderer, sprite 1 unit wide).")]
        public Platform platformPrefab;
        [Tooltip("Boba cup prefab (needs Collectible + CircleCollider2D).")]
        public Collectible collectiblePrefab;

        [Header("Vertical gap (grows with height)")]
        [Tooltip("Gap between platforms at height 0.")]
        public float minGap = 2.3f;
        [Tooltip("Gap between platforms at difficultyHeight and above. Must stay reachable (< ~3.33 with jump 14, gravity 3).")]
        public float maxGap = 3.0f;
        [Tooltip("Height at which the game reaches maximum difficulty.")]
        public float difficultyHeight = 300f;
        [Tooltip("Max vertical distance the player can surely jump. Used so the platform above a Breakable is reachable even if the Breakable is skipped.")]
        public float maxReachableGap = 3.0f;

        [Header("Platform width")]
        [Tooltip("Smallest random platform width (world units).")]
        public float minWidth = 1.4f;
        [Tooltip("Largest random platform width (world units).")]
        public float maxWidth = 2.0f;
        [Tooltip("Width multiplier at max difficulty (0.8 = platforms 20% narrower).")]
        [Range(0.3f, 1f)] public float widthScaleAtMaxHeight = 0.8f;

        [Header("Horizontal placement (forces the player to steer)")]
        [Tooltip("Minimum horizontal distance (center to center) from the previous platform.")]
        public float minHorizontalStep = 2.0f;
        [Tooltip("Maximum horizontal distance (center to center) from the previous platform.")]
        public float maxHorizontalStep = 5.5f;
        [Tooltip("Player jump velocity (must match PlayerController.jumpVelocity). Used to check horizontal reach.")]
        public float playerJumpVelocity = 14f;
        [Tooltip("Player gravity in units/s^2 = 9.81 * Rigidbody2D.gravityScale (3).")]
        public float playerGravity = 29.43f;
        [Tooltip("Player horizontal speed (must match PlayerController.moveSpeed).")]
        public float playerMoveSpeed = 7f;
        [Tooltip("Use only this fraction of the theoretical horizontal reach (safety margin).")]
        [Range(0.3f, 1f)] public float horizontalReachSafety = 0.85f;

        [Header("Onboarding")]
        [Tooltip("The first N platforms after the start use onboardingGap, so the player learns to steer.")]
        public int onboardingPlatforms = 3;
        [Tooltip("Vertical gap of the onboarding platforms.")]
        public float onboardingGap = 2.0f;

        [Header("Platform type chances (0 at height 0 → value at difficultyHeight)")]
        [Tooltip("Chance of a Moving platform at max difficulty.")]
        [Range(0f, 1f)] public float maxMovingChance = 0.35f;
        [Tooltip("Chance of a Breakable platform at max difficulty.")]
        [Range(0f, 1f)] public float maxBreakableChance = 0.25f;

        [Header("Start")]
        [Tooltip("Y of the wide starting platform under the player.")]
        public float startY = -3f;
        [Tooltip("Width of the starting platform. 0 = full screen width.")]
        public float startWidth = 0f;
        [Tooltip("How many platforms to spawn right after the starting one.")]
        public int initialPlatforms = 6;

        [Header("Spawning / recycling")]
        [Tooltip("Keep spawning until the highest platform is this far above the top of the screen.")]
        public float spawnAhead = 4f;
        [Tooltip("Recycle objects this far below the bottom of the screen.")]
        public float recycleBelow = 2f;
        [Tooltip("Extra margin from the screen edge for random x positions.")]
        public float sideMargin = 0.1f;

        [Header("Collectibles")]
        [Tooltip("Chance that a platform gets a boba cup.")]
        [Range(0f, 1f)] public float collectibleChance = 0.25f;
        [Tooltip("Height of the cup above the platform.")]
        public float collectibleOffsetY = 0.8f;

        ObjectPool<Platform> platformPool;
        ObjectPool<Collectible> collectiblePool;
        readonly List<Platform> activePlatforms = new List<Platform>();
        readonly List<Collectible> activeCollectibles = new List<Collectible>();

        float highestY;          // y of the highest platform spawned so far (any type)
        float lastSolidY;        // y of the highest NON-breakable platform (the player can always rely on it)
        bool lastWasBreakable;   // to avoid two Breakables in a row
        float lastX;             // x of the previous platform (any type)
        float lastSolidX;        // x of the last NON-breakable platform
        int spawnedCount;        // platforms spawned since the start platform (for onboarding)

        /// <summary>Create the pools. Objects are created lazily the first time Get() finds the pool empty.</summary>
        void Awake()
        {
            if (platformPool != null) return;   // already created (ResetSpawner may run before Awake)

            platformPool = new ObjectPool<Platform>(
                createFunc: CreatePlatform,
                actionOnGet: p => p.gameObject.SetActive(true),
                actionOnRelease: p => p.gameObject.SetActive(false),
                actionOnDestroy: p => { if (p != null) Destroy(p.gameObject); },
                collectionCheck: true, defaultCapacity: 20, maxSize: 100);

            collectiblePool = new ObjectPool<Collectible>(
                createFunc: CreateCollectible,
                actionOnGet: c => c.gameObject.SetActive(true),
                actionOnRelease: c => c.gameObject.SetActive(false),
                actionOnDestroy: c => { if (c != null) Destroy(c.gameObject); },
                collectionCheck: true, defaultCapacity: 10, maxSize: 50);
        }

        void Start() => ResetSpawner();

        /// <summary>Spawn ahead of the camera and recycle what fell behind it.</summary>
        void Update()
        {
            if (platformPrefab == null) return;

            // Safety cap so a bad setting can never freeze the game in an endless loop.
            int guard = 0;
            while (highestY < ScreenBounds.Top + spawnAhead && guard++ < 50)
                SpawnNext();

            RecycleBelowScreen();
        }

        /// <summary>
        /// Clears every platform/cup, then spawns the wide starting platform at startY and initialPlatforms above it.
        /// </summary>
        public void ResetSpawner()
        {
            if (platformPool == null) Awake();   // in case it is called before Awake (e.g. from another script)

            for (int i = activePlatforms.Count - 1; i >= 0; i--) ReleasePlatform(activePlatforms[i]);
            for (int i = activeCollectibles.Count - 1; i >= 0; i--) ReleaseCollectible(activeCollectibles[i]);

            if (platformPrefab == null)
            {
                Debug.LogWarning("PlatformSpawner: platformPrefab is not assigned.", this);
                return;
            }

            // Starting platform: wide, Normal, centered, no PlatformSpawned event (no enemy on it).
            float width = startWidth > 0f ? startWidth : ScreenBounds.HalfWidth * 2f;
            SpawnPlatform(new Vector2(0f, startY), PlatformType.Normal, width);
            highestY = startY;
            lastSolidY = startY;
            lastWasBreakable = false;
            lastX = 0f;
            lastSolidX = 0f;
            spawnedCount = 0;

            for (int i = 0; i < initialPlatforms; i++) SpawnNext();
        }

        /// <summary>0 at height 0, 1 at difficultyHeight (and above).</summary>
        float Difficulty => Mathf.Clamp01(highestY / Mathf.Max(1f, difficultyHeight));

        /// <summary>Spawns the next platform above the current highest one, using the difficulty to pick gap, width and type.</summary>
        void SpawnNext()
        {
            float d = Difficulty;
            bool onboarding = spawnedCount < onboardingPlatforms;
            float gap = onboarding ? onboardingGap : Random.Range(minGap, Mathf.Lerp(minGap, maxGap, d));
            gap = Mathf.Min(gap, maxReachableGap);

            // Pick a type. Never two Breakables in a row.
            PlatformType type = PlatformType.Normal;
            float roll = Random.value;
            float breakChance = Mathf.Lerp(0f, maxBreakableChance, d);
            float moveChance = Mathf.Lerp(0f, maxMovingChance, d);
            if (onboarding) { /* first platforms are always Normal */ }
            else if (!lastWasBreakable && roll < breakChance) type = PlatformType.Breakable;
            else if (roll < breakChance + moveChance) type = PlatformType.Moving;

            float y;
            if (type == PlatformType.Breakable)
            {
                // A Breakable sits a bit lower than a normal gap: it is a "bonus" step, not a required one.
                y = highestY + gap * Random.Range(0.45f, 0.6f);
            }
            else
            {
                y = highestY + gap;
                // The platform above a Breakable must be reachable from the last solid platform
                // (in case the player skips or misses the Breakable).
                if (lastWasBreakable) y = Mathf.Min(y, lastSolidY + maxReachableGap);
                y = Mathf.Max(y, highestY + 1f);     // never stack right on top of the previous one
            }

            // Width: random, slightly narrower when higher.
            float width = Random.Range(minWidth, maxWidth) * Mathf.Lerp(1f, widthScaleAtMaxHeight, d);

            // x: at least minHorizontalStep away from the platform below (so the player must steer),
            // but close enough to reach. A solid platform is measured from the last SOLID platform,
            // so it stays reachable even if the player skips a Breakable.
            float fromX = type == PlatformType.Breakable ? lastX : lastSolidX;
            float fromY = type == PlatformType.Breakable ? highestY : lastSolidY;
            float x = PickX(fromX, y - fromY, width);

            Platform p = SpawnPlatform(new Vector2(x, y), type, width);
            GameEvents.RaisePlatformSpawned(p.transform, p.Width);

            highestY = y;
            lastX = x;
            spawnedCount++;
            lastWasBreakable = type == PlatformType.Breakable;
            if (!lastWasBreakable) { lastSolidY = y; lastSolidX = x; }

            // Maybe put a boba cup on it (not on Breakables: it would float when the platform vanishes).
            if (collectiblePrefab != null && type != PlatformType.Breakable && Random.value < collectibleChance)
                SpawnCollectible(p);
        }

        /// <summary>
        /// Picks a random x for a platform of this width so that it is fully on screen and
        /// between minHorizontalStep and maxStep away from fromX (left or right, chosen at random).
        /// maxStep is also limited by how far the cat can fly sideways before landing dy higher.
        /// </summary>
        float PickX(float fromX, float dy, float width)
        {
            float range = Mathf.Max(0f, ScreenBounds.HalfWidth - width * 0.5f - sideMargin);
            float maxStep = Mathf.Min(maxHorizontalStep, HorizontalReach(dy));
            float minStep = Mathf.Min(minHorizontalStep, maxStep);

            // Allowed interval on each side of fromX, clipped to the screen.
            float rightMin = fromX + minStep, rightMax = Mathf.Min(fromX + maxStep, range);
            float leftMin = Mathf.Max(fromX - maxStep, -range), leftMax = fromX - minStep;
            bool canRight = rightMin <= rightMax;
            bool canLeft = leftMin <= leftMax;

            if (canRight && canLeft)
                return Random.value < 0.5f ? Random.Range(rightMin, rightMax) : Random.Range(leftMin, leftMax);
            if (canRight) return Random.Range(rightMin, rightMax);
            if (canLeft) return Random.Range(leftMin, leftMax);

            // Screen too narrow for the minimum step: go as far as possible toward the wider side.
            return fromX < 0f ? Mathf.Min(fromX + maxStep, range) : Mathf.Max(fromX - maxStep, -range);
        }

        /// <summary>
        /// How far sideways (units) the cat can travel while jumping from a bounce until it comes back
        /// DOWN to dy above the bounce point (it must land from above on a one-way platform).
        /// Physics: apex height H = v^2 / 2g, time up = v / g, time down from apex to dy = sqrt(2 (H - dy) / g).
        /// </summary>
        float HorizontalReach(float dy)
        {
            float g = Mathf.Max(0.01f, playerGravity);
            float apex = playerJumpVelocity * playerJumpVelocity / (2f * g);
            float timeUp = playerJumpVelocity / g;
            float timeDown = Mathf.Sqrt(2f * Mathf.Max(0f, apex - dy) / g);
            return playerMoveSpeed * (timeUp + timeDown) * horizontalReachSafety;
        }

        /// <summary>Takes a platform from the pool, places it and sets it up.</summary>
        Platform SpawnPlatform(Vector2 position, PlatformType type, float width)
        {
            Platform p = platformPool.Get();
            p.transform.SetPositionAndRotation(position, Quaternion.identity);
            p.Setup(type, width);
            activePlatforms.Add(p);
            return p;
        }

        /// <summary>Takes a cup from the pool and puts it collectibleOffsetY above the platform (following it).</summary>
        void SpawnCollectible(Platform platform)
        {
            Collectible c = collectiblePool.Get();
            c.Init(platform.transform, Vector3.up * collectibleOffsetY);
            activeCollectibles.Add(c);
        }

        /// <summary>Returns everything below ScreenBounds.Bottom - recycleBelow to the pools.</summary>
        void RecycleBelowScreen()
        {
            float limit = ScreenBounds.Bottom - recycleBelow;

            for (int i = activePlatforms.Count - 1; i >= 0; i--)
                if (activePlatforms[i].transform.position.y < limit) ReleasePlatform(activePlatforms[i]);

            for (int i = activeCollectibles.Count - 1; i >= 0; i--)
                if (activeCollectibles[i].transform.position.y < limit) ReleaseCollectible(activeCollectibles[i]);
        }

        /// <summary>
        /// Back to the pool. Safe to call twice (only releases if it is still in the active list).
        /// Cups sitting on this platform stop following it, so they don't jump when the platform is reused.
        /// </summary>
        void ReleasePlatform(Platform p)
        {
            if (p == null || !activePlatforms.Remove(p)) return;

            foreach (Collectible c in activeCollectibles)
                if (c.Anchor == p.transform) c.Detach();

            platformPool.Release(p);
        }

        /// <summary>Back to the pool. Safe to call twice.</summary>
        void ReleaseCollectible(Collectible c)
        {
            if (c == null || !activeCollectibles.Remove(c)) return;
            collectiblePool.Release(c);
        }

        Platform CreatePlatform()
        {
            Platform p = Instantiate(platformPrefab, transform);
            p.ReleaseToPool = ReleasePlatform;
            return p;
        }

        Collectible CreateCollectible()
        {
            Collectible c = Instantiate(collectiblePrefab, transform);
            c.ReleaseToPool = ReleaseCollectible;
            return c;
        }
    }
}
