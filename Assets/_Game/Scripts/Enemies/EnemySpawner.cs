using System.Collections.Generic;
using MeoShip.Core;
using MeoShip.World;
using UnityEngine;
using UnityEngine.Pool;

namespace MeoShip.Enemies
{
    /// <summary>
    /// WHAT: decides when and where enemies appear, and removes them when they fall off-screen.
    /// HOW: listens to GameEvents.PlatformSpawned; for each new platform it rolls a random chance
    /// (chance grows with height) to put a dog on it or a bird above it. Enemies come from ObjectPools.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        public PatrolEnemy patrolPrefab;
        public ChaserEnemy chaserPrefab;
        /// <summary>No enemies below this height.</summary>
        public float startHeight = 15f;

        [Header("Difficulty (chance grows from 0 at height 0 to max at maxDifficultyHeight)")]
        public float maxDifficultyHeight = 300f;
        [Range(0f, 1f)] public float maxPatrolChance = 0.30f;
        [Range(0f, 1f)] public float maxChaserChance = 0.15f;
        /// <summary>Minimum vertical distance between two spawned enemies.</summary>
        public float minVerticalSpacing = 4f;

        /// <summary>How high above the platform a bird spawns.</summary>
        [Header("Placement")]
        public float chaserHeightAbovePlatform = 1.5f;
        /// <summary>Distance from the screen sides for the bird's random x.</summary>
        public float chaserScreenMargin = 0.8f;
        /// <summary>Enemies lower than ScreenBounds.Bottom - this are despawned.</summary>
        public float despawnBelowScreen = 2f;

        private ObjectPool<PatrolEnemy> patrolPool;
        private ObjectPool<ChaserEnemy> chaserPool;
        private readonly List<EnemyBase> activeEnemies = new List<EnemyBase>();
        private float lastEnemyY = float.NegativeInfinity;

        /// <summary>Creates one pool per enemy type.</summary>
        private void Awake()
        {
            patrolPool = new ObjectPool<PatrolEnemy>(
                createFunc: () => CreateEnemy(patrolPrefab, e => patrolPool.Release((PatrolEnemy)e)),
                actionOnGet: OnGetEnemy,
                actionOnRelease: OnReleaseEnemy,
                actionOnDestroy: OnDestroyEnemy);

            chaserPool = new ObjectPool<ChaserEnemy>(
                createFunc: () => CreateEnemy(chaserPrefab, e => chaserPool.Release((ChaserEnemy)e)),
                actionOnGet: OnGetEnemy,
                actionOnRelease: OnReleaseEnemy,
                actionOnDestroy: OnDestroyEnemy);
        }

        private void OnEnable() => GameEvents.PlatformSpawned += HandlePlatformSpawned;
        private void OnDisable() => GameEvents.PlatformSpawned -= HandlePlatformSpawned;

        /// <summary>Every frame: remove enemies that fell below the camera (loop backwards because Despawn edits the list).</summary>
        private void Update()
        {
            float limit = ScreenBounds.Bottom - despawnBelowScreen;
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                EnemyBase enemy = activeEnemies[i];
                if (enemy == null) { activeEnemies.RemoveAt(i); continue; }
                if (enemy.transform.position.y < limit) enemy.Despawn();
            }
        }

        /// <summary>
        /// Spawn rules for a new platform:
        /// 1) only above startHeight, 2) at least minVerticalSpacing above the last enemy,
        /// 3) one random roll → dog (not on Breakable) OR bird OR nothing (max 1 enemy per platform).
        /// </summary>
        private void HandlePlatformSpawned(Transform platform, float width)
        {
            if (platform == null) return;
            float y = platform.position.y;
            if (y <= startHeight) return;
            if (y - lastEnemyY < minVerticalSpacing) return;

            // 0 at height 0 → 1 at maxDifficultyHeight.
            float difficulty = Mathf.InverseLerp(0f, maxDifficultyHeight, y);
            float patrolChance = Mathf.Lerp(0f, maxPatrolChance, difficulty);
            float chaserChance = Mathf.Lerp(0f, maxChaserChance, difficulty);

            Platform platformInfo = platform.GetComponent<Platform>();
            bool canHaveDog = platformInfo == null || platformInfo.Type != PlatformType.Breakable;

            // One roll in [0,1): the low part means "dog", the high part means "bird", the middle means nothing.
            float roll = Random.value;
            if (canHaveDog && patrolPrefab != null && roll < patrolChance)
            {
                SpawnPatrol(platform, width);
                lastEnemyY = y;
            }
            else if (chaserPrefab != null && roll >= 1f - chaserChance)
            {
                SpawnChaser(y);
                lastEnemyY = y;
            }
        }

        /// <summary>Takes a dog from the pool and puts it on the platform.</summary>
        private void SpawnPatrol(Transform platform, float width)
        {
            PatrolEnemy dog = patrolPool.Get();
            dog.Init(platform, width);
        }

        /// <summary>Takes a bird from the pool and places it at a random x, slightly above the platform.</summary>
        private void SpawnChaser(float platformY)
        {
            float halfWidth = Mathf.Max(0f, ScreenBounds.HalfWidth - chaserScreenMargin);
            Vector3 pos = new Vector3(Random.Range(-halfWidth, halfWidth), platformY + chaserHeightAbovePlatform, 0f);
            ChaserEnemy bird = chaserPool.Get();
            bird.Init(pos);
        }

        // ---------- Pool callbacks ----------

        /// <summary>Instantiates a new enemy and tells it how to return itself to its pool.</summary>
        private T CreateEnemy<T>(T prefab, System.Action<EnemyBase> release) where T : EnemyBase
        {
            T enemy = Instantiate(prefab, transform);
            enemy.Release = release;
            enemy.gameObject.SetActive(false);
            return enemy;
        }

        private void OnGetEnemy(EnemyBase enemy)
        {
            enemy.gameObject.SetActive(true); // OnEnable → ResetEnemy()
            activeEnemies.Add(enemy);
        }

        private void OnReleaseEnemy(EnemyBase enemy)
        {
            enemy.gameObject.SetActive(false);
            activeEnemies.Remove(enemy);
        }

        private void OnDestroyEnemy(EnemyBase enemy)
        {
            if (enemy != null) Destroy(enemy.gameObject);
        }
    }
}
