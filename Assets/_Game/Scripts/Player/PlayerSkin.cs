using MeoShip.Core;
using MeoShip.World;
using UnityEngine;

namespace MeoShip.Player
{
    /// <summary>
    /// Picks the cat's pose each frame (art from GameArt): jetpack while flying, hurt for a moment after
    /// losing a heart, arms up while going up, otherwise the normal pose. Added by PlayerController.
    /// </summary>
    public class PlayerSkin : MonoBehaviour
    {
        private const float HurtTime = 0.8f;

        private PlayerController controller;
        private SpriteRenderer sr;
        private Sprite idle, jump, hurt, jet;
        private int lastHp = -1;
        private float hurtUntil;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            sr = GetComponentInChildren<SpriteRenderer>();
            idle = GameArt.Get("cat_idle");
            jump = GameArt.Get("cat_jump");
            hurt = GameArt.Get("cat_hurt");
            jet = GameArt.Get("cat_jet");
            if (idle == null) enabled = false; // no art: keep the placeholder
        }

        private void OnEnable() => GameEvents.PlayerHealthChanged += OnHealthChanged;
        private void OnDisable() => GameEvents.PlayerHealthChanged -= OnHealthChanged;

        private void OnHealthChanged(int current, int max)
        {
            if (lastHp >= 0 && current < lastHp) hurtUntil = Time.time + HurtTime;
            lastHp = current;
        }

        private void LateUpdate()
        {
            Sprite pose = idle;
            if (controller != null && controller.IsFlying) pose = jet;
            else if (Time.time < hurtUntil) pose = hurt;
            else if (controller != null && controller.Body.linearVelocity.y > 1f) pose = jump;
            if (pose != null && sr.sprite != pose) sr.sprite = pose;
        }
    }
}
