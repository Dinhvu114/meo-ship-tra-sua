using MeoShip.Player;
using UnityEngine;

namespace MeoShip.World
{
    /// <summary>
    /// Camera that follows the player upward only (never down), like Doodle Jump.
    /// HOW: in LateUpdate (after the player moved) we compute the wanted y = target.y + offsetY.
    /// If it is higher than the camera, we move toward it smoothly; x and z never change.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Tooltip("What to follow. If empty, the PlayerController in the scene is used.")]
        public Transform target;

        [Tooltip("How fast the camera catches up (higher = snappier).")]
        public float smooth = 6f;

        [Tooltip("Camera sits this far ABOVE the target, so the player stays a bit below the screen center.")]
        public float offsetY = 2f;

        private float baseX;          // x without shake
        private float shakeTime;      // seconds of shake left
        private float shakeDuration;
        private float shakeStrength;  // world units at the start of the shake

        /// <summary>
        /// Screen shake: the camera jitters sideways and fades back over <paramref name="duration"/> seconds.
        /// A stronger shake replaces a weaker one; a weaker one never cuts a stronger one short.
        /// </summary>
        public void Shake(float strength, float duration)
        {
            float current = shakeDuration > 0f ? shakeStrength * (shakeTime / shakeDuration) : 0f;
            if (strength < current) return;
            shakeStrength = strength;
            shakeDuration = shakeTime = duration;
        }

        /// <summary>Auto-find the player if no target was assigned.</summary>
        void Start()
        {
            baseX = transform.position.x;
            if (target == null)
            {
                PlayerController player = FindAnyObjectByType<PlayerController>();
                if (player != null) target = player.transform;
            }
        }

        void LateUpdate()
        {
            if (target == null) return;

            Vector3 pos = transform.position;
            float wantedY = target.position.y + offsetY;
            if (wantedY > pos.y)   // only move up
            {
                // Frame-rate independent smoothing: same feel at 30 or 144 FPS.
                float t = 1f - Mathf.Exp(-smooth * Time.deltaTime);
                pos.y = Mathf.Lerp(pos.y, wantedY, t);
            }

            // Shake only moves x (y would fight the follow), fading out linearly.
            pos.x = baseX;
            if (shakeTime > 0f)
            {
                shakeTime -= Time.unscaledDeltaTime;
                float k = Mathf.Max(0f, shakeTime / shakeDuration);
                pos.x += (Mathf.PerlinNoise(Time.unscaledTime * 40f, 0f) * 2f - 1f) * shakeStrength * k;
            }
            transform.position = pos;       // z never changes
        }
    }
}
