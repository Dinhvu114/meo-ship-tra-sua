using System;
using MeoShip.Core;
using MeoShip.Player;
using UnityEngine;

namespace MeoShip.World
{
    /// <summary>
    /// A boba cup. Bobs gently up and down above its platform (and follows it if the platform moves).
    /// HOW: a trigger CircleCollider2D; when the player's collider enters it we raise
    /// GameEvents.RaiseCollectiblePicked(value) and return the cup to the pool (or deactivate it).
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class Collectible : MonoBehaviour
    {
        [Tooltip("Bonus value sent with GameEvents.CollectiblePicked.")]
        public int value = 1;

        [Header("Bob animation")]
        [Tooltip("How far (units) the cup moves up and down.")]
        public float bobHeight = 0.15f;
        [Tooltip("Bob speed (radians/second).")]
        public float bobSpeed = 3f;

        /// <summary>Set by the spawner: returns this cup to the object pool. If null we just deactivate.</summary>
        public Action<Collectible> ReleaseToPool;

        /// <summary>Platform this cup sits on (null = stays where it is).</summary>
        public Transform Anchor { get; private set; }

        Vector3 basePosition;   // center of the bob when not anchored
        Vector3 anchorOffset;   // offset from the anchor when anchored
        float bobPhase;         // random start so cups don't bob in sync
        bool picked;

        /// <summary>Make the collider a trigger (we only detect, we don't block).</summary>
        void Awake()
        {
            GetComponent<CircleCollider2D>().isTrigger = true;
        }

        /// <summary>
        /// Called by the spawner after taking the cup from the pool.
        /// anchor = platform to follow (can be null), offset = position relative to it (e.g. 0.8 up).
        /// </summary>
        public void Init(Transform anchor, Vector3 offset)
        {
            Anchor = anchor;
            anchorOffset = offset;
            basePosition = (anchor != null ? anchor.position : Vector3.zero) + offset;
            transform.position = basePosition;
            bobPhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            picked = false;
        }

        /// <summary>Stop following the platform (used when the platform is recycled or breaks).</summary>
        public void Detach()
        {
            if (Anchor != null) basePosition = Anchor.position + anchorOffset;
            Anchor = null;
        }

        /// <summary>Follow the anchor (if still active) and add a sine-wave bob on y.</summary>
        void Update()
        {
            if (Anchor != null)
            {
                if (Anchor.gameObject.activeInHierarchy) basePosition = Anchor.position + anchorOffset;
                else Detach();
            }

            float bob = Mathf.Sin(Time.time * bobSpeed + bobPhase) * bobHeight;
            transform.position = basePosition + Vector3.up * bob;
        }

        /// <summary>Player touched the cup: raise the event once, then remove the cup.</summary>
        void OnTriggerEnter2D(Collider2D other)
        {
            if (picked) return;
            if (other.GetComponentInParent<PlayerController>() == null) return;

            picked = true;
            GameEvents.RaiseCollectiblePicked(value);

            if (ReleaseToPool != null) ReleaseToPool(this);
            else gameObject.SetActive(false);
        }
    }
}
