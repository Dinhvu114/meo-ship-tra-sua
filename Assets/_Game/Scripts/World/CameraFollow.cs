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

        /// <summary>Auto-find the player if no target was assigned.</summary>
        void Start()
        {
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
            if (wantedY <= pos.y) return;   // only move up

            // Frame-rate independent smoothing: same feel at 30 or 144 FPS.
            float t = 1f - Mathf.Exp(-smooth * Time.deltaTime);
            pos.y = Mathf.Lerp(pos.y, wantedY, t);
            transform.position = pos;       // x and z stay unchanged
        }
    }
}
